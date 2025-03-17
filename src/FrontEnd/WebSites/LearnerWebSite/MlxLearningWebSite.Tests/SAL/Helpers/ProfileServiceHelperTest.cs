// <copyright file="ProfileServiceHelperTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using FluentAssertions;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.Helpers;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using Xunit;

    public class ProfileServiceHelperTest
    {
        public static IEnumerable<object[]> JTokenToString_ShouldWork_TestData()
        {
            yield return new object[] { null, string.Empty };
            yield return new object[] { JToken.Parse("null"), string.Empty };
            yield return new object[] { JToken.Parse("\"\""), string.Empty };
            yield return new object[] { JToken.Parse("'MockValue'"), "MockValue" };
        }

        public static IEnumerable<object[]> JTokenToListOfString_ShouldWork_TestData()
        {
            var updatedCustomPFValues = new JObject();
            yield return new object[] { null, new List<string>() };
            yield return new object[] { JToken.Parse("null"), new List<string>() };
            yield return new object[] { JToken.Parse("\"\""), new List<string>() };
            yield return new object[] { JToken.Parse("[]"), new List<string>() };
            yield return new object[]
            {
                JToken.Parse("[\"เชียงใหม่\",\"นนทบุรี\"]"),
                new List<string>() { "เชียงใหม่", "นนทบุรี" }
            };
        }

        public static IEnumerable<object[]> TrackProfileFieldValueChange_ShouldWork_TestData()
        {
            yield return new object[] { null, null, null };
            yield return new object[] { null, string.Empty, null };
            yield return new object[] { string.Empty, null, null };
            yield return new object[] { string.Empty, string.Empty, null };
            yield return new object[] { "existingValue", null, string.Empty };
            yield return new object[] { "existingValue", string.Empty, string.Empty };
            yield return new object[] { "existingValue", "existingValue", null };
            yield return new object[] { "existingValue", "newValue", "newValue" };
        }

        public static IEnumerable<object[]> TrackProfileFieldValuesChange_ShouldWork_TestData()
        {
            yield return new object[] { null, null, null };
            yield return new object[] { null, new List<string>(), null };
            yield return new object[] { new List<string>(), null, null };
            yield return new object[] { new List<string>(), new List<string>(), null };
            yield return new object[] { new List<string>() { "existingValue" }, null, JArray.FromObject(new List<string>()) };
            yield return new object[] { new List<string>() { "existingValue" }, new List<string>(), JArray.FromObject(new List<string>()) };
            yield return new object[]
            {
                new List<string>() { "existingValue1", "existingValue2" },
                new List<string>() { "existingValue1", "existingValue2" },
                null,
            };
            yield return new object[]
            {
                new List<string>() { "existingValue1", "existingValue2" },
                new List<string>() { "newValue" },
                JArray.FromObject(new List<string>() { "newValue" }),
            };
            yield return new object[]
            {
                new List<string>() { "existingValue1", "existingValue2" },
                new List<string>() { "existingValue2", "existingValue1" },
                JArray.FromObject(new List<string>() { "existingValue2", "existingValue1"}),
            };
            yield return new object[]
            {
                new List<string>() { "existingValue1" },
                new List<string>() { "newValue" },
                JArray.FromObject(new List<string>() { "newValue" }),
            };
        }

        [Theory]
        [MemberData(nameof(TrackProfileFieldValueChange_ShouldWork_TestData))]
        public void TrackProfileFieldValueChange_ShouldWork(string mockExistingValue, string mockNewValue, string expected)
        {
            var updatedCustomPFValues = new JObject();
            var mappingId = 1;
            ProfileServiceHelper.TrackProfileFieldValueChange(
                    updatedCustomPFValues,
                    mappingId,
                    mockExistingValue,
                    mockNewValue);
            updatedCustomPFValues.TryGetValue(mappingId.ToString(), out JToken actual);
            if (actual == null || actual.Type == JTokenType.Null)
            {
                Assert.Null(expected);
            }
            else
            {
                Assert.Equal(expected, actual.ToString());
            }
        }

        [Theory]
        [MemberData(nameof(TrackProfileFieldValuesChange_ShouldWork_TestData))]
        public void TrackProfileFieldValuesChange_ShouldWork(List<string> mockExistingValues, List<string> mockNewValues, JArray expected)
        {
            var updatedCustomPFValues = new JObject();
            var mappingId = 1;
            ProfileServiceHelper.TrackProfileFieldValuesChange(
                    updatedCustomPFValues,
                    mappingId,
                    mockExistingValues,
                    mockNewValues);
            updatedCustomPFValues.TryGetValue(mappingId.ToString(), out JToken actual);
            Assert.True(JToken.DeepEquals(expected, actual as JArray));
        }

        #region Test Functions 

        [Theory]
        [MemberData(nameof(JTokenToString_ShouldWork_TestData))]
        public void JTokenToString_ShouldWork(JToken token, string expected)
        {
            var actual = ProfileServiceHelper.JTokenToString(token);
            Assert.Equal(expected, actual);
        }

        [Theory]
        [MemberData(nameof(JTokenToListOfString_ShouldWork_TestData))]
        public void JTokenToListOfString_ShouldWork(JToken token, List<string> expected)
        {
            var actual = ProfileServiceHelper.JTokenToListOfString(token);
            expected.Should().Equal(actual);
        }

        [Fact]
        public void RemoveHiddenProfileFields_ShouldWorkForAdmin()
        {
            var mockPFUs = RemoveHiddenProfileFields_MockProfileFeildUnits();

            var actual = ProfileServiceHelper.RemoveHiddenProfileFields(mockPFUs, true);
            Assert.Equal(6, actual.Count);
        }

        #endregion

        private List<ProfileField> RemoveHiddenProfileFields_MockProfileFeildUnits()
        {
            var json = FileTestHelper.LoadFile(FilePath("RemoveHiddenProfileFields", "ProfileFieldUnits.json"));
            return JsonConvert.DeserializeObject<List<ProfileField>>(json);
        }

        private string FilePath(string functionName, string fileName)
        {
            return "TestData" + Path.DirectorySeparatorChar + "ProfileFields" + Path.DirectorySeparatorChar + functionName + Path.DirectorySeparatorChar + fileName;
        }
    }
}
