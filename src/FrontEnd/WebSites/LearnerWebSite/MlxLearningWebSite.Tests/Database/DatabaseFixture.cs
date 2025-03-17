// ***********************************************************************************
// <copyright file="DatabaseFixture.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Data.SqlClient;
    using System.Diagnostics;
    using System.IO;
    using System.Reflection;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.SqlServer.Dac;
    using Xunit;

    /// <summary>
    /// Common class that is responsible for test DB Creation and initial data setup.
    /// </summary>
    public class DatabaseFixture : IDisposable
    {
        /// <summary>
        /// Name of the new database to be created.
        /// </summary>
        public static string DatabaseName = Guid.NewGuid().ToString();

        /// <summary>
        /// EF Connection string for the database.
        /// </summary>
        public static string EFConnectionString = string.Format("metadata=res://*/Mlx.csdl|res://*/Mlx.ssdl|res://*/Mlx.msl;provider=System.Data.SqlClient;provider connection string='Data Source=(localdb)\\unittestdb;Initial Catalog={0};Integrated Security=False;Connection Timeout=30;App=EntityFramework'", DatabaseName);

        /// <summary>
        /// Admin User Created while setting up the test database. Can be used by all the tests.
        /// </summary>
        public MLXUser AdminUser;

        /// <summary>
        ///  User entity created while setting up the test database. 
        /// </summary>
        public MLXUser User;

        private const string LocalDbMaster = @"Data Source=(LocalDB)\unittestdb;Initial Catalog=master;Integrated Security=True";

        // [TODO]:: Fix this.Currently we have copied the dacpac file in the Test project because of these reasons: 
        // 1. SqlLocalDB does not support Full text search feature, the dacpac needs to be created with FullTextSearch disabled flag.
        // 2. Including the MlXDatabase project in the test project was resulting to failures. 
        private const string DBDacpacPath = "../../../MlxDatabase.dacpac";

        public DatabaseFixture()
        {
            SetupLocalDb();
            CreateDatabase();
            Deploy();
            AdminUser = DbTestsHelper.CreateUser("adminUser", 127);
            User = DbTestsHelper.CreateUser("Otheruser", 1);
        }

        public void Dispose()
        {
        }

        public void CreateDatabase()
        {
            var isDetached = DetachDatabase();
            if (!isDetached)
            {
                return;
            }

            var fileName = CleanupDatabase();

            using (SqlConnection connection = new SqlConnection(LocalDbMaster)) // lgtm [cs/insecure-sql-connection] This is used for running db test cases locally
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = string.Format("CREATE DATABASE {0} ON (NAME = N'{0}', FILENAME = '{1}.mdf')", DatabaseName, fileName);
                cmd.ExecuteNonQuery();
            }
        }

        private string CleanupDatabase()
        {
            var fileName = DatabaseFilePath();
            try
            {
                if (File.Exists(fileName + ".mdf"))
                {
                    File.Delete(fileName + ".mdf");
                }

                if (File.Exists(fileName + "_log.ldf"))
                {
                    File.Delete(fileName + "_log.ldf");
                }
            }
            catch
            {
                Console.WriteLine("Could not delete the files.");
            }

            return fileName;
        }

        private bool DetachDatabase()
        {
            using (var connection = new SqlConnection(LocalDbMaster)) // lgtm [cs/insecure-sql-connection] This is used for running db test cases locally
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = string.Format("exec sp_detach_db '{0}'", DatabaseName);
                try
                {
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    Console.WriteLine("Could not detach");
                    return false;
                }
            }
        }

        private string DatabaseFilePath()
        {
            return Path.Combine(
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), DatabaseName);
        }

        private void Deploy()
        {
            var dbPackage = DacPackage.Load(DBDacpacPath);
            var dacServices = new DacServices(LocalDbMaster);
            var dbDeployOptions = new DacDeployOptions { CreateNewDatabase = true };
            dbDeployOptions.SqlCommandVariableValues.Add("AdminEmailAddress", "PlaceHolderEmail");
            dbDeployOptions.SqlCommandVariableValues.Add("MlxSqlServicePassword", "PlaceHolderPassword@123");
            dacServices.Deploy(dbPackage, DatabaseName, options: dbDeployOptions, upgradeExisting: true);
        }

        /// <summary>
        /// Method that creates a localsqldb instance if not present.
        /// </summary>
        private void SetupLocalDb()
        {
            var _processInfo =
            new ProcessStartInfo("cmd.exe", "/c " + "sqllocaldb.exe create unittestdb 15.0 -s")
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            };

            var _process = Process.Start(_processInfo);
            _process.WaitForExit();

            string _output = _process.StandardOutput.ReadToEnd();
            string _error = _process.StandardError.ReadToEnd();

            var _exitCode = _process.ExitCode;

            Console.WriteLine("output>>" + (string.IsNullOrEmpty(_output) ? "(none)" : _output));
            Console.WriteLine("error>>" + (string.IsNullOrEmpty(_error) ? "(none)" : _error));
            Console.WriteLine("ExitCode: " + _exitCode.ToString());
            _process.Close();
        }
    }

    /// <summary>
    /// This class has no code, and is never created. Its purpose is simply
    /// to be the place to apply [CollectionDefinition] and all the
    /// ICollectionFixture interfaces.
    /// </summary>
    [CollectionDefinition("DatabaseTests", DisableParallelization = true)]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
    }
}
