// ***********************************************************************
// <copyright file="ContentKnowledgeBase.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SeAL
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using Microsoft.Azure.Search;
    using Microsoft.Azure.Search.Models;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.CKBModels;
    using Microsoft.Learning.Mlx.SeAL.Models;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class containing operations specific to the content knowledge base or search index
    /// </summary>
    public class ContentKnowledgeBase
    {
        /// <summary>
        /// Name of the search index that is used as a content knowledge base
        /// </summary>
        private const string IndexName = "mct-ckb-searchindex";

        /// <summary>
        /// Name of the suggestor that defines the fields used for auto completing and suggesting results
        /// </summary>
        private const string SuggesterName = "mct-ckb-searchindex-suggester";

        /// <summary>
        /// Name of the search index that is used as a content knowledge base
        /// </summary>
        private const string IndexKeyName = "CourseItemId";

        /// <summary>
        /// Name of the SQL DB data source object
        /// </summary>
        private const string SqlDbDataSourceName = "mct-ckb-sql-db-ds";

        /// <summary>
        /// Name of the Table or View to sync data into the index from
        /// </summary>
        private const string SqlDbDataSourceTableViewName = "MSLCatalog.CKBSearchIndex";

        /// <summary>
        /// Name of the column in SQL data source view to use for change detection
        /// </summary>
        private const string SqlDbHighWaterMarkColumnName = "RowVersion";

        /// <summary>
        /// Name of the indexer that syncs data into the index from the SQL database
        /// </summary>
        private const string SqlDbIndexerName = "mct-ckb-sql-db-indexer";

        /// <summary>
        /// Name of the skillset used while indexing data from the SQL database
        /// </summary>
        private const string SqlDbIndexerSkillsetName = "mct-ckb-sql-db-skillset";

        /// <summary>
        /// Name of the token filter used for creating NGram prefix tokens
        /// </summary>
        private const string NGramTokenFilterName = "NGramTokenFilter";

        /// <summary>
        /// Skeleton ODATA filter query for role based access control in search results
        /// </summary>
        private const string RBACSecurityFilter = "not search.in(CourseId,'{0}',',')";

        /// <summary>
        /// Regex instance for finding and replace whitespaces
        /// </summary>
        private static readonly Regex WhitespaceRegex = new Regex(@"\s+");

        /// <summary>
        /// Set of special characters that require escaping to be interpreted as a character instead of an operator
        /// </summary>
        private static readonly HashSet<char> LuceneSyntaxEscapeStrings = new HashSet<char> { '-', '+', '!', '(', ')', '{', '}', '[', ']', '^', '\"', '~', '*', '?', ':', '\\', '/' };

        /// <summary>
        /// List of fields to get highlighted text in search results from
        /// </summary>
        private static readonly List<string> SearchHighlightFields = new List<string>
        {
            nameof(CKBSearchIndex.Title),
            nameof(CKBSearchIndex.FileType),
            nameof(CKBSearchIndex.Tags),
            nameof(CKBSearchIndex.CourseName),
            nameof(CKBSearchIndex.CourseDescription),
            nameof(CKBSearchIndex.CategoryName)
        };

        /// <summary>
        /// List of fields to translate for localized search
        /// </summary>
        private static readonly List<string> LanguageTranslationFields = new List<string>
        {
            nameof(CKBSearchIndex.Title),
            nameof(CKBSearchIndex.CourseName),
            nameof(CKBSearchIndex.CourseDescription),
            nameof(CKBSearchIndex.CategoryName)
        };

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Search index client for calling and consuming search index specific APIs
        /// </summary>
        private SearchIndexClient searchIndexClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentKnowledgeBase"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        public ContentKnowledgeBase(ILogger logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Creates or updates a search index for representing the content knowledge base
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "VSTHRD110:Observe result of async calls", Justification = "Intentional use of Task.Run")]
        public void CreateOrUpdateIndex()
        {
            if (string.IsNullOrWhiteSpace(Commons.ConfigHelper.SearchServiceName))
            {
                return;
            }

            Task.Run(() =>
            {
                try
                {
                    SearchService.GetInstance().CreateOrUpdateSynonymMap(
                        SearchConstants.SynonymMapsName,
                        File.ReadAllText(SearchConstants.SynonymMapsPath));

                    List<Skill> sqlDbIndexerSkills = new List<Skill>();
                    sqlDbIndexerSkills.AddRange(this.GetLanguageTranslationSkills(TextTranslationSkillLanguage.Hi));
                    sqlDbIndexerSkills.AddRange(this.GetLanguageTranslationSkills(TextTranslationSkillLanguage.Ar));

                    SearchService.GetInstance().CreateOrUpdateSkillset(
                        SqlDbIndexerSkillsetName,
                        "AI enrichment pipeline for data coming from the SQL database",
                        sqlDbIndexerSkills);
                    
                    SearchService.GetInstance().CreateOrUpdateIndex<CKBSearchIndex>(
                        IndexName,
                        new List<Suggester>
                        {
                            new Suggester()
                            {
                                Name = SuggesterName,
                                SourceFields = new string[] { nameof(CKBSearchIndex.Title), nameof(CKBSearchIndex.CourseName) }
                            }
                        },
                        new List<Analyzer>
                        {                            
                            new CustomAnalyzer
                            {
                                Name = SearchConstants.NGramAnalyzerName,
                                Tokenizer = TokenizerName.Whitespace,
                                TokenFilters = new List<TokenFilterName> { NGramTokenFilterName }
                            },
                            new CustomAnalyzer
                            {
                                Name = SearchConstants.PhoneticAnalyzerName,
                                Tokenizer = TokenizerName.Standard,
                                TokenFilters = new List<TokenFilterName> { TokenFilterName.Phonetic }
                            }
                        },
                        new List<TokenFilter>
                        {
                            new EdgeNGramTokenFilterV2(NGramTokenFilterName, 3, 100, EdgeNGramTokenFilterSide.Front)
                        });

                    this.InitializeSearchIndexClient();

                    SearchService.GetInstance().CreateOrUpdateAzureSqlDataSource(SqlDbDataSourceName, SqlDbDataSourceTableViewName, SqlDbHighWaterMarkColumnName);

                    SearchService.GetInstance().CreateOrUpdateIndexer(
                        new Indexer(
                            name: SqlDbIndexerName,
                            dataSourceName: SqlDbDataSourceName,
                            targetIndexName: IndexName,
                            skillsetName: SqlDbIndexerSkillsetName,
                            schedule: new IndexingSchedule(TimeSpan.FromHours(1)),
                            fieldMappings: new List<FieldMapping>
                            {
                                // Default field mappings
                                new FieldMapping(nameof(CKBSearchIndex.Tags), FieldMappingFunction.JsonArrayToStringCollection()),

                                // NGram Analyzer field mappings
                                new FieldMapping(nameof(CKBSearchIndex.Title), nameof(CKBSearchIndex.TitleNGram)),
                                new FieldMapping(nameof(CKBSearchIndex.Tags), nameof(CKBSearchIndex.TagsNGram), FieldMappingFunction.JsonArrayToStringCollection()),
                                new FieldMapping(nameof(CKBSearchIndex.CourseName), nameof(CKBSearchIndex.CourseNameNGram)),
                                new FieldMapping(nameof(CKBSearchIndex.CourseDescription), nameof(CKBSearchIndex.CourseDescriptionNGram)),
                                new FieldMapping(nameof(CKBSearchIndex.CategoryName), nameof(CKBSearchIndex.CategoryNameNGram)),

                                // Phonetic Analyzer field mappings
                                new FieldMapping(nameof(CKBSearchIndex.Title), nameof(CKBSearchIndex.TitlePhonetic)),
                                new FieldMapping(nameof(CKBSearchIndex.FileType), nameof(CKBSearchIndex.FileTypePhonetic)),
                                new FieldMapping(nameof(CKBSearchIndex.Tags), nameof(CKBSearchIndex.TagsPhonetic), FieldMappingFunction.JsonArrayToStringCollection()),
                                new FieldMapping(nameof(CKBSearchIndex.CourseName), nameof(CKBSearchIndex.CourseNamePhonetic)),
                                new FieldMapping(nameof(CKBSearchIndex.CourseDescription), nameof(CKBSearchIndex.CourseDescriptionPhonetic)),
                                new FieldMapping(nameof(CKBSearchIndex.CategoryName), nameof(CKBSearchIndex.CategoryNamePhonetic))
                            },
                            outputFieldMappings: new List<FieldMapping>
                            {
                                // Hindi translation field mappings
                                new FieldMapping("/document/TitleHi", nameof(CKBSearchIndex.TitleHindi)),
                                new FieldMapping("/document/Tags/*/Hi", nameof(CKBSearchIndex.TagsHindi)),
                                new FieldMapping("/document/CourseNameHi", nameof(CKBSearchIndex.CourseNameHindi)),
                                new FieldMapping("/document/CourseDescriptionHi", nameof(CKBSearchIndex.CourseDescriptionHindi)),
                                new FieldMapping("/document/CategoryNameHi", nameof(CKBSearchIndex.CategoryNameHindi)),

                                // Arabic translation field mappings
                                new FieldMapping("/document/TitleAr", nameof(CKBSearchIndex.TitleArabic)),
                                new FieldMapping("/document/Tags/*/Ar", nameof(CKBSearchIndex.TagsArabic)),
                                new FieldMapping("/document/CourseNameAr", nameof(CKBSearchIndex.CourseNameArabic)),
                                new FieldMapping("/document/CourseDescriptionAr", nameof(CKBSearchIndex.CourseDescriptionArabic)),
                                new FieldMapping("/document/CategoryNameAr", nameof(CKBSearchIndex.CategoryNameArabic))
                            }));
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CKBIndexCreateUpdate));
                }
            });
        }

        /// <summary>
        /// Sync content data into the search index from the SQL database
        /// </summary>
        public void SyncSearchIndexFromSqlDb()
        {
            if (string.IsNullOrWhiteSpace(Commons.ConfigHelper.SearchServiceName))
            {
                return;
            }

            _ = Task.Run(() =>
            {
                try
                {
                    SearchService.GetInstance().RunIndexer(SqlDbIndexerName);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CKBIndexSync));
                }
            });
        }

        /// <summary>
        /// Searches for documents across the index that are relevant to the provided search term
        /// </summary>
        /// <param name="searchTerms">The provided search term</param>
        /// <param name="accessFilter">Filter string containing all accessible course identifiers</param>
        /// <param name="registeredCourseIds">Set of course ids registered by the user</param>
        /// <returns>A search results model object containing search results for specified query along with relevant metadata</returns>
        public CKBSearchResults SearchDocumentsFromCKBIndex(string searchTerms, string accessFilter, HashSet<int> registeredCourseIds)
        {
            if (this.searchIndexClient == null)
            {
                this.InitializeSearchIndexClient();
            }

            // Clean and escape special characters in the input search string
            searchTerms = this.EscapeSearchTerms(searchTerms.Trim());

            // Boost exact terms and add fuzzy search terms
            searchTerms = this.JoinSearchTerms(
                this.GroupSearchTerms(this.AndSearchTerms(searchTerms)),
                this.GroupSearchTerms(this.FuzzySearchTerms(searchTerms)));

            DocumentSearchResult<CKBSearchIndex> searchResults = this.searchIndexClient.Documents.Search<CKBSearchIndex>(
                    searchText: searchTerms,
                    searchParameters: new SearchParameters(
                                includeTotalResultCount: true,
                                filter: string.Format(RBACSecurityFilter, accessFilter),
                                highlightFields: SearchHighlightFields,
                                highlightPreTag: SearchConstants.HighlightPreTag,
                                highlightPostTag: SearchConstants.HighlightPostTag,
                                queryType: QueryType.Full));

            return new CKBSearchResults
            {
                TotalResultsCount = searchResults.Count.Value,
                Results = searchResults.Results.Select(x => new CKBSearchResult
                {
                    CourseItemId = x.Document.CourseItemId,
                    LessonId = x.Document.LessonId,
                    Title = x.Document.Title,
                    FileType = x.Document.FileType,
                    LessonThumbnailUrl = x.Document.LessonThumbnailUrl,
                    CourseId = x.Document.CourseId,
                    CourseName = x.Document.CourseName,
                    CourseDescription = x.Document.CourseDescription,
                    CourseThumbnailUrl = x.Document.CourseThumbnailUrl,
                    CategoryId = x.Document.CategoryId,
                    CategoryName = x.Document.CategoryName,
                    IsRegistered = registeredCourseIds.Contains(int.Parse(x.Document.CourseId)),
                    Score = x.Score,
                    Highlights = x.Highlights
                })
                .ToList()
            };
        }

        /// <summary>
        /// Suggests documents across the index that are relevant to the provided search term
        /// </summary>
        /// <param name="suggestTerm">The provided search term</param>
        /// <param name="accessFilter">Filter string containing all accessible course identifiers</param>
        /// <param name="registeredCourseIds">Set of course ids registered by the user</param>
        /// <returns>A list of suggestion result model objects</returns>
        public IList<CKBSuggestResult> SuggestDocumentsFromCKBIndex(string suggestTerm, string accessFilter, HashSet<int> registeredCourseIds)
        {
            if (this.searchIndexClient == null)
            {
                this.InitializeSearchIndexClient();
            }

            DocumentSuggestResult<CKBSearchIndex> suggestResults = this.searchIndexClient.Documents.Suggest<CKBSearchIndex>(
                    searchText: suggestTerm,
                    suggesterName: SuggesterName,
                    suggestParameters: new SuggestParameters(
                        filter: string.Format(RBACSecurityFilter, accessFilter),
                        useFuzzyMatching: true,
                        highlightPreTag: SearchConstants.HighlightPreTag,
                        highlightPostTag: SearchConstants.HighlightPostTag));

            return suggestResults.Results.Select(x => new CKBSuggestResult
            {
                CourseItemId = x.Document.CourseItemId,
                LessonId = x.Document.LessonId,
                Title = x.Document.Title,
                FileType = x.Document.FileType,
                LessonThumbnailUrl = x.Document.LessonThumbnailUrl,
                CourseId = x.Document.CourseId,
                CourseName = x.Document.CourseName,
                CourseDescription = x.Document.CourseDescription,
                CourseThumbnailUrl = x.Document.CourseThumbnailUrl,
                CategoryId = x.Document.CategoryId,
                CategoryName = x.Document.CategoryName,
                IsRegistered = registeredCourseIds.Contains(int.Parse(x.Document.CourseId)),
                Text = x.Text
            })
            .ToList();
        }

        /// <summary>
        /// Suggests an auto complete term from the documents across the index that are relevant to the provided search term
        /// </summary>
        /// <param name="autocompleteTerm">The provided search term</param>
        /// <param name="accessFilter">Filter string containing all accessible course identifiers</param>
        /// <returns>A list of auto complete model objects</returns>
        public IList<CKBAutocompleteResult> AutocompleteSearchTermFromCKBIndex(string autocompleteTerm, string accessFilter)
        {
            if (this.searchIndexClient == null)
            {
                this.InitializeSearchIndexClient();
            }

            AutocompleteResult autoCompleteResults = this.searchIndexClient.Documents.Autocomplete(
                        searchText: autocompleteTerm,
                        suggesterName: SuggesterName,
                        autocompleteParameters: new AutocompleteParameters(
                            filter: string.Format(RBACSecurityFilter, accessFilter),
                            useFuzzyMatching: true));

            return autoCompleteResults.Results.Select(x => new CKBAutocompleteResult
            {
                Text = x.Text,
                QueryPlusText = x.QueryPlusText
            })
            .ToList();
        }

        /// <summary>
        /// Deletes documents with specified list of keys from the content knowledge base index
        /// </summary>
        /// <param name="keyValues">The key values for the documents to delete</param>
        public void DeleteDocumentsFromCKBIndex(IEnumerable<string> keyValues)
        {
            if (string.IsNullOrWhiteSpace(Commons.ConfigHelper.SearchServiceName))
            {
                return;
            }

            _ = Task.Run(() =>
            {
                if (this.searchIndexClient == null)
                {
                    this.InitializeSearchIndexClient();
                }

                try
                {
                    this.searchIndexClient.Documents.Index(IndexBatch.Delete(IndexKeyName, keyValues));
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CKBIndexDocumentDelete));
                }
            });
        }

        /// <summary>
        /// Private method to initialize search index client, which is required across all search operations
        /// </summary>
        private void InitializeSearchIndexClient()
        {
            this.searchIndexClient = SearchService.GetInstance().GetSearchIndexClient(IndexName);
        }

        /// <summary>
        /// Escapes characters and operators that are special to Lucene syntax
        /// </summary>
        /// <param name="searchTerm">The search term to escape</param>
        /// <returns>Returns string with escaped terms</returns>
        private string EscapeSearchTerms(string searchTerm)
        {
            string escapedSearchTerm = string.Empty;
            for (int i = 0; i < searchTerm.Length; ++i)
            {
                if (LuceneSyntaxEscapeStrings.Contains(searchTerm[i])
                    || (i < searchTerm.Length - 1 && searchTerm[i] == '&' && searchTerm[i + 1] == '&')
                    || (i < searchTerm.Length - 1 && searchTerm[i] == '|' && searchTerm[i + 1] == '|'))
                {
                    escapedSearchTerm += @"\";
                }

                escapedSearchTerm += searchTerm[i];
            }

            return escapedSearchTerm;
        }

        /// <summary>
        /// Joins search terms by adding spaces between them
        /// </summary>
        /// <param name="searchTerms">The search strings to join</param>
        /// <returns>Returns search string with joined terms</returns>
        private string JoinSearchTerms(params string[] searchTerms)
        {
            return string.Join(" ", searchTerms);
        }

        /// <summary>
        /// Groups search terms by enclosing them together inside parentheses
        /// </summary>
        /// <param name="searchTerms">The search string containing terms to group</param>
        /// <returns>Returns search string with grouped terms</returns>
        private string GroupSearchTerms(string searchTerms)
        {
            return string.Concat("(", searchTerms, ")");
        }

        /// <summary>
        /// Modifies search string and mandates all search terms by prefixing them with and operators
        /// </summary>
        /// <param name="searchTerms">The search string containing whitespace separated terms</param>
        /// <returns>Returns search string with and terms</returns>
        private string AndSearchTerms(string searchTerms)
        {
            return string.Concat(SearchConstants.LucenePrefixAndOperator, WhitespaceRegex.Replace(searchTerms, string.Concat(" ", SearchConstants.LucenePrefixAndOperator)));
        }

        /// <summary>
        /// Appends the fuzzy operator to each search term with the provided edit distance
        /// </summary>
        /// <param name="searchTerms">The search string containing whitespace separated terms</param>
        /// <returns>Returns string with fuzzy operators appended</returns>
        private string FuzzySearchTerms(string searchTerms)
        {
            return string.Concat(WhitespaceRegex.Replace(searchTerms, string.Concat(SearchConstants.LuceneFuzzySearchOperator, " ")), SearchConstants.LuceneFuzzySearchOperator);
        }

        /// <summary>
        /// Creates a list of skills for all fields to be translated
        /// </summary>
        /// <param name="textTranslationSkillLanguage">The target language to translate the language translated fields into</param>
        /// <returns>A list of skills for each field for the specified language</returns>
        private List<Skill> GetLanguageTranslationSkills(TextTranslationSkillLanguage textTranslationSkillLanguage)
        {
            List<Skill> languageTranslationSkills = new List<Skill>();
            foreach (string field in LanguageTranslationFields)
            {
                languageTranslationSkills.Add(
                        new TextTranslationSkill(
                                new List<InputFieldMappingEntry>
                                {
                                    new InputFieldMappingEntry("text", string.Concat("/document/", field))
                                },
                                new List<OutputFieldMappingEntry>
                                {
                                    new OutputFieldMappingEntry("translatedText", string.Concat(field, textTranslationSkillLanguage)),
                                },
                                textTranslationSkillLanguage));
            }

            languageTranslationSkills.Add(
                new TextTranslationSkill(
                    new List<InputFieldMappingEntry>
                    {
                        new InputFieldMappingEntry("text", string.Concat("/document/", nameof(CKBSearchIndex.Tags), "/*"))
                    },
                    new List<OutputFieldMappingEntry>
                    {
                        new OutputFieldMappingEntry("translatedText", textTranslationSkillLanguage.ToString()),
                    },
                    textTranslationSkillLanguage,
                    context: string.Concat("/document/", nameof(CKBSearchIndex.Tags), "/*")));

            return languageTranslationSkills;
        }
    }
}