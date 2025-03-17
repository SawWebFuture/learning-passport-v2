using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using shared.Models;

namespace shared.Services
{
    public class SqlService : ISqlService
    {
        private readonly ILogger _logger;

        private readonly string _connectionString;
        private readonly string _dbName;
        private readonly string _tableName;
        private readonly string _columnName;
        private readonly string _migrationColumnName;
        private readonly string _contentEndpointPlaceholder;

        public SqlService(ILogger<ISqlService> logger, IMigrationConfiguration configuration)
        {
            _logger = logger;
            _connectionString = configuration.AZURE_SQL_CONNECTION_STRING;
            _dbName = configuration.AZURE_SQL_SCHEMA_NAME;
            _tableName = configuration.AZURE_SQL_TABLE_NAME;
            _columnName = configuration.AZURE_SQL_COLUMN_NAME;
            _migrationColumnName = configuration.AZURE_SQL_MIGRATION_COLUMN_NAME;
            _contentEndpointPlaceholder = configuration.AZURE_SQL_CONTENT_PLACEHOLDER;
        }

        public void UpdateAssetUrl(BatchAsset asset)
        {
            var query = $"select * from [{_dbName}].[{_tableName}] where [{_dbName}].[{_tableName}].[{_columnName}] like '%{asset.SourceContainerName}%'";

            var dataTable = new DataTable();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.UpdateCommand = new SqlCommand(
                            $"UPDATE [{_dbName}].[{_tableName}] SET [{_dbName}].[{_tableName}].[{_migrationColumnName}] = @{_migrationColumnName} " +
                            $"WHERE [{_dbName}].[{_tableName}].[{_tableName}Id] = @{_tableName}Id", connection);

                        adapter.UpdateCommand.Parameters.Add($"@{_migrationColumnName}", SqlDbType.VarChar, 250, $"{_migrationColumnName}");

                        SqlParameter parameter = adapter.UpdateCommand.Parameters.Add(
                            $"@{_tableName}Id", SqlDbType.Int);

                        parameter.SourceColumn = $"{_tableName}Id";
                        parameter.SourceVersion = DataRowVersion.Original;

                        adapter.Fill(dataTable);
                        // validate data fetched
                        if (dataTable.Rows.Count > 1)
                        {
                            throw new Exception($"SQL Service: Found more than one match for this asset: {asset.SourceContainerName}");
                        }
                        else if (dataTable.Rows.Count == 0)
                        {
                            throw new Exception($"SQL Service: Asset {asset.SourceContainerName} could not be found in the db.");
                        }

                        // Update with new url
                        DataRow dataRow = dataTable.Rows[0];
                        dataRow[_migrationColumnName] = replaceBlobUrlWithPlaceholder($"{asset.Url}manifest.mpd"); // asset.url comming from cosmos
                        adapter.Update(dataTable);

                        _logger.LogInformation($"SQL Service: asset {asset.Id} updated successfully in SQL database with asset url {asset.Url}");

                    }
                }
            }
        }

        public List<Lesson> GetLessonVideos()
        {
            var query = $"select * from [{_dbName}].[{_tableName}] where [{_dbName}].[{_tableName}].[VideoAsset] IS NOT NULL";

            var dataTable = new DataTable();
            var lessons = new List<Lesson>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);

                        foreach (DataRow row in dataTable.Rows)
                        {
                            lessons.Add(new Lesson
                            {
                                LessonId = row.Field<int>("LessonId"),
                                //AuthorId = row.Field<string>("AuthorId"),
                                Title = row.Field<string>("Title"),
                                //Description = row.Field<string>("Description"),
                                Url = row.Field<string>("Url"),
                                DownloadUrl = row.Field<string>("DownloadUrl"),
                                ThumbnailUrl = row.Field<string>("ThumbnailUrl"),
                                VideoAsset = row.Field<string>("VideoAsset"),
                                //AlternativeMediaId = row.Field<string>("AlternativeMediaId"),
                                FileExtension = row.Field<string>("FileExtension")
                            });
                        }
                    }
                }
            }


            return lessons;
        }

        public List<string> GetLessonsAssetsIds()
        {
            var lessons = GetLessonVideos();
            var lessonsIds = lessons.Select(item =>
            {
                if (item.DownloadUrl != null)
                {
                    Match match = Regex.Match(item.DownloadUrl, @"\/asset-(.*?)\/");

                    if (match.Success)
                    {
                        string id = match.Groups[1].Value;
                        return id;
                    }
                }

                return "";
            });

            var filteredLessonsIds = lessonsIds.Where(item => item != "").ToList();

            return filteredLessonsIds;
        }
        
        private string? replaceBlobUrlWithPlaceholder(string? url)
        {
            if (string.IsNullOrWhiteSpace(_contentEndpointPlaceholder) || string.IsNullOrWhiteSpace(url))
            {
                return url;
            }

            Uri uri = new Uri(url);
            string pathAndQuery = uri.PathAndQuery;

            return $"{_contentEndpointPlaceholder}{pathAndQuery}";     
        }
    }
}
