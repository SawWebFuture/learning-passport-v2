//-------------------------------------------------------------------------------------
// <copyright file="MockData.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace UnitTestMockData
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using Newtonsoft.Json;
    using UnitTestMockData.Entities;

    /// <summary>
    /// Mock data class
    /// </summary>
    public class MockData
    {
        /// <summary>
        /// The test mock data{CC2D43FA-BBC4-448A-9D0B-7B57ADF2655C}
        /// </summary>
        private static TestModel testMockData;

        /// <summary>
        /// The test mock data list
        /// </summary>
        private static List<TestModel> testMockDataList;       

        /// <summary>
        /// Gets the mock data.
        /// </summary>
        /// <returns>Returns the mock data</returns>
        public static TestModel GetMockData()
        {
            if (testMockDataList == null)
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                string resourceName = "UnitTestMockData.TestCasesJsonFormat.json";

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        string result = reader.ReadToEnd();
                        testMockDataList = JsonConvert.DeserializeObject<List<TestModel>>(result, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                    }
                }
            }

            return testMockDataList.FirstOrDefault();
        }

        /// <summary>
        /// Gets the mock data from a specified path.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns>Returns the mock data</returns>
        public static TestModel GetMockData(string path)
        {
            if (testMockData == null)
            {
                using (StreamReader file = File.OpenText(path))
                {
                    JsonSerializer serializer = new JsonSerializer();
                    testMockData = (TestModel)serializer.Deserialize(file, typeof(TestModel));
                }
            }

            return testMockData;
        }
    }
}
