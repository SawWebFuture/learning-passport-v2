// <copyright file="ProfileServiceValidationHelperTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL.Helpers
{
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Newtonsoft.Json;

    using rm.Trie;

    using Xunit;

    public class ProfileServiceValidationHelperTest
    {
        public static IEnumerable<object[]> EditableProfileFieldCheck_ShouldWork_TestData()
        {
            yield return new object[] { true, true, null, null };
            yield return new object[] { true, false, null, null };
            yield return new object[] { false, true, null, null };
            yield return new object[] { false, false, null, null };
            yield return new object[] { false, false, null, string.Empty };
            yield return new object[] { false, false, string.Empty, null };
            yield return new object[] { false, false, "mockExistingValue", "mockExistingValue" };
        }

        public static IEnumerable<object[]> EditableProfileFieldCheck_ShouldFail_TestData()
        {
            yield return new object[] { null, "mockNewValue" };
            yield return new object[] { string.Empty, "mockNewValue" };
            yield return new object[] { "mockExistingValue", null };
            yield return new object[] { "mockExistingValue", string.Empty };
            yield return new object[] { "mockExistingValue", "mockNewValue" };
        }

        public static IEnumerable<object[]> EditableProfileFieldCheck_ListOfStrings_ShouldWork_TestData()
        {
            yield return new object[] { true, true, null, null };
            yield return new object[] { true, false, null, null };
            yield return new object[] { false, true, null, null };
            yield return new object[] { false, false, null, null };
            yield return new object[] { false, false, null, new List<string>() };
            yield return new object[] { false, false, new List<string>(), null };
            yield return new object[]
            {
                false,
                false,
                new List<string>() { "mockExistingValue1", "mockExistingValue2" },
                new List<string>() { "mockExistingValue1", "mockExistingValue2" },
            };
        }

        public static IEnumerable<object[]> EditableProfileFieldCheck_ListOfStrings_ShouldFail_TestData()
        {
            yield return new object[] { null, new List<string>() { "mockNewValue" } };
            yield return new object[] { new List<string>(), new List<string>() { "mockNewValue" } };
            yield return new object[] { new List<string>() { "mockExistingValue" }, null };
            yield return new object[] { new List<string>() { "mockExistingValue" }, new List<string>() };
            yield return new object[]
            {
                new List<string>() { "mockExistingValue1", "mockExistingValue2" },
                new List<string>() { "mockNewValue" },
            };
            yield return new object[]
            {
                new List<string>() { "mockExistingValue1", "mockExistingValue2" },
                new List<string>() { "mockExistingValue2", "mockExistingValue1" },
            };
            yield return new object[]
            {
                new List<string>() { "mockExistingValue" },
                new List<string>() { "mockNewValue" },
            };
        }

        public static IEnumerable<object[]> TextfieldValueValidation_ShouldWork_TestData()
        {
            yield return new object[] { null, null };
            yield return new object[] { "placeholderPwd@123", TextfieldValueValidation_MockTextfieldTypeWithoutValidationLogic() };
            yield return new object[] { "placeholderPwd@123", TextfieldValueValidation_MockTextfieldTypeWithoutValidationRegex() };
            yield return new object[] { "placeholderPwd@123", TextfieldValueValidation_MockTextfieldType() };
        }

        public static IEnumerable<object[]> TextfieldValueValidation_ShouldFail_TestData()
        {
            var tft = TextfieldValueValidation_MockTextfieldType();
            string regex = "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$";
            yield return new object[]
            {
                "Invalid",
                tft,
                null,
                string.Format(ErrorResource.ErrorCPFInvalidTextfieldValue, "Invalid", regex)
            };
            yield return new object[]
            {
                "Invalid",
                tft,
                "en-US",
                "Minimum eight characters, at least one uppercase letter, one lowercase letter, one number and one special character"
            };
            yield return new object[]
            {
                "Invalid",
                tft,
                "ja",
                "最小8文字、少なくとも1つの大文字、1つの小文字、1つの数字、および1つの特殊文字"
            };
            yield return new object[]
            {
                "Invalid",
                tft,
                "ar-SA",
                "ثمانية أحرف على الأقل ، حرف كبير واحد على الأقل ، حرف صغير واحد ، رقم واحد وحرف خاص واحد"
            };
            yield return new object[]
            {
                "Invalid",
                tft,
                "notSupportedLanguageCode",
                string.Format(ErrorResource.ErrorCPFInvalidTextfieldValue, "Invalid", regex)
            };
        }

        public static IEnumerable<object[]> ValidValueCheck_ShouldWork_TestData()
        {
            ITrieMap<Option> options = new TrieMap<Option>();
            options.Add("名古屋市", new Option { Value = "名古屋市" });

            yield return new object[] { options, null };
            yield return new object[] { options, string.Empty };
            yield return new object[] { options, "名古屋市" };
        }

        public static IEnumerable<object[]> ValidValuesCheck_ShouldWork_TestData()
        {
            ITrieMap<Option> options = new TrieMap<Option>();
            options.Add("名古屋市", new Option { Value = "名古屋市" });
            options.Add("豊橋市", new Option { Value = "豊橋市" });
            options.Add("岡崎市", new Option { Value = "岡崎市" });
            options.Add("一宮市", new Option { Value = "一宮市" });
            options.Add("瀬戸市", new Option { Value = "瀬戸市" });
            options.Add("半田市", new Option { Value = "半田市" });
            options.Add("春日井市", new Option { Value = "春日井市" });
            options.Add("豊川市", new Option { Value = "豊川市" });
            options.Add("津島市", new Option { Value = "津島市" });
            options.Add("碧南市", new Option { Value = "碧南市" });

            yield return new object[] { options, null };
            yield return new object[] { options, new List<string>() };
            yield return new object[] { options, new List<string>() { "豊川市", "岡崎市" } };
        }

        public static IEnumerable<object[]> ValidValuesCheck_ShouldFail_TestData()
        {
            ITrieMap<Option> options = new TrieMap<Option>();
            options.Add("名古屋市", new Option { Value = "名古屋市" });
            options.Add("豊橋市", new Option { Value = "豊橋市" });
            options.Add("岡崎市", new Option { Value = "岡崎市" });
            options.Add("一宮市", new Option { Value = "一宮市" });
            options.Add("瀬戸市", new Option { Value = "瀬戸市" });
            options.Add("半田市", new Option { Value = "半田市" });
            options.Add("春日井市", new Option { Value = "春日井市" });
            options.Add("豊川市", new Option { Value = "豊川市" });
            options.Add("津島市", new Option { Value = "津島市" });
            options.Add("碧南市", new Option { Value = "碧南市" });

            yield return new object[] { options, new List<string>() { "豊川市", null, "岡崎市" }, null };
            yield return new object[] { options, new List<string>() { "豊川市", string.Empty, "岡崎市" }, string.Empty };
            yield return new object[] { options, new List<string>() { "豊川市", "NotPresent", "岡崎市" }, "NotPresent" };
        }

        #region Test Functions

        [Fact]
        public void CustomProfileFieldTypeUpdateCheck_ShouldFailForUpdatingProfileFiledType()
        {
            var actualException = Assert.Throws<HttpException>(
                () => ProfileServiceValidationHelper.CustomProfileFieldTypeUpdateCheck(
                    ProfileFieldTypes.TextfieldType,
                    ProfileFieldTypes.DropdownType,
                    "MockProfileFieldName"));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFCanNotUpdateProfileFieldType, ProfileFieldTypes.TextfieldType, ProfileFieldTypes.DropdownType, "MockProfileFieldName"), actualException.Message);
        }

        [Fact]
        public void MandatoryProfileFieldCheck_ShouldFailForEmptyValue()
        {
            var actualException = Assert.Throws<HttpException>(
                () => ProfileServiceValidationHelper.MandatoryProfileFieldCheck(
                    true,
                    string.Empty,
                    "MockProfileFieldName"));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, "MockProfileFieldName"), actualException.Message);
        }

        [Fact]
        public void MandatoryProfileFieldCheck_ShouldFailForEmptyListValue()
        {
            var actualException = Assert.Throws<HttpException>(
                () => ProfileServiceValidationHelper.MandatoryProfileFieldCheck(
                    true,
                    new List<string>(),
                    "MockProfileFieldName"));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, "MockProfileFieldName"), actualException.Message);
        }

        [Theory]
        [MemberData(nameof(EditableProfileFieldCheck_ShouldWork_TestData))]
        public void EditableProfileFieldCheck_ShouldWork(bool isAdmin, bool isEditable, string mockExistingValue, string mockNewValue)
        {
            var actual = ProfileServiceValidationHelper.EditableProfileFieldCheck(
                    isAdmin,
                    isEditable,
                    mockExistingValue,
                    mockNewValue,
                    "MockProfileFieldName");
            Assert.True(actual);
        }

        [Theory]
        [MemberData(nameof(EditableProfileFieldCheck_ShouldFail_TestData))]
        public void EditableProfileFieldCheck_ShouldFail(string mockExistingValue, string mockNewValue)
        {
            var actualException = Assert.Throws<HttpException>(
                () => ProfileServiceValidationHelper.EditableProfileFieldCheck(
                    false,
                    false,
                    mockExistingValue,
                    mockNewValue,
                    "MockProfileFieldName"));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFNonEditableProfileFieldUpdated, "MockProfileFieldName"), actualException.Message);
        }

        [Theory]
        [MemberData(nameof(EditableProfileFieldCheck_ListOfStrings_ShouldWork_TestData))]
        public void EditableProfileFieldCheck_ListOfStrings_ShouldWork(bool isAdmin, bool isEditable, List<string> mockExistingValues, List<string> mockNewValues)
        {
            var actual = ProfileServiceValidationHelper.EditableProfileFieldCheck(
                    isAdmin,
                    isEditable,
                    mockExistingValues,
                    mockNewValues,
                    "MockProfileFieldName");
            Assert.True(actual);
        }

        [Theory]
        [MemberData(nameof(EditableProfileFieldCheck_ListOfStrings_ShouldFail_TestData))]
        public void EditableProfileFieldCheck_ListOfStrings_ShouldFail(List<string> mockExistingValues, List<string> mockNewValues)
        {
            var actualException = Assert.Throws<HttpException>(
                () => ProfileServiceValidationHelper.EditableProfileFieldCheck(
                    false,
                    false,
                    mockExistingValues,
                    mockNewValues,
                    "MockProfileFieldName"));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFNonEditableProfileFieldUpdated, "MockProfileFieldName"), actualException.Message);
        }

        [Fact]
        public void HiddenProfileFieldCheck_ShouldFail()
        {
            var actualException = Assert.Throws<HttpException>(
                () => ProfileServiceValidationHelper.HiddenProfileFieldCheck(
                    true,
                    false));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFHiddenProfileFieldUpdated, "MockProfileFieldName"), actualException.Message);
        }

        [Theory]
        [MemberData(nameof(TextfieldValueValidation_ShouldWork_TestData))]
        public void TextfieldValueValidation_ShouldWork(string value, TextfieldType tft)
        {
            var actual = ProfileServiceValidationHelper.TextfieldValueValidation(
                    value,
                    tft,
                    null);
            Assert.True(actual);
        }

        [Theory]
        [MemberData(nameof(TextfieldValueValidation_ShouldFail_TestData))]
        public void TextfieldValueValidation_ShouldFail(string value, TextfieldType tft, string languageCode, string errMsg)
        {
            var actualException = Assert.Throws<HttpException>(
                () => ProfileServiceValidationHelper.TextfieldValueValidation(
                    value,
                    tft,
                    languageCode));
            Assert.Equal(errMsg, actualException.Message);
        }

        [Theory]
        [MemberData(nameof(ValidValueCheck_ShouldWork_TestData))]
        public void ValidValueCheck_ShouldWork(ITrieMap<Option> options, string value)
        {
            var actual = ProfileServiceValidationHelper.ValidValueCheck(options, value);
            Assert.True(actual);
        }

        [Fact]
        public void ValidValueCheck_ShouldFail()
        {
            ITrieMap<Option> options = new TrieMap<Option>();
            options.Add("名古屋市", new Option { Value = "名古屋市" });

            var actualException = Assert.Throws<HttpException>(
                () => ProfileServiceValidationHelper.ValidValueCheck(options, "notPresent"));

            Assert.Equal(string.Format(ErrorResource.ErrorCPFInvalidSelectTypeValue, "notPresent"), actualException.Message);
        }

        [Theory]
        [MemberData(nameof(ValidValuesCheck_ShouldWork_TestData))]
        public void ValidValuesCheck_ShouldWork(ITrieMap<Option> options, List<string> values)
        {
            var actual = ProfileServiceValidationHelper.ValidValuesCheck(options, values);
            Assert.True(actual);
        }

        [Theory]
        [MemberData(nameof(ValidValuesCheck_ShouldFail_TestData))]
        public void ValidValuesCheck_ShouldFail(ITrieMap<Option> options, List<string> values, string expected)
        {
            var actualException = Assert.Throws<HttpException>(
                () => ProfileServiceValidationHelper.ValidValuesCheck(options, values));
            Assert.Equal(string.Format(ErrorResource.ErrorCPFInvalidSelectTypeValue, expected), actualException.Message);
        }

        [Theory]
        [InlineData(16)]
        [InlineData(10000)]
        public void ValidateMaximumCustomProfileFieldsCount_ShouldFail(int customPFCount)
        {
            var customPFs = new List<ProfileField>();
            for (int i = 0; i < customPFCount; i++)
            {
                customPFs.Add(new DropdownType());
            }

            var actualEx = Assert.Throws<HttpException>(() => ProfileServiceValidationHelper.ValidateMaximumCustomProfileFieldsCount(customPFs));

            Assert.Equal(string.Format(ErrorResource.ErrorCPFMaxCountLimitReached, Constants.MaxCustomProfilefieldCount), actualEx.Message);
            Assert.Equal(HttpStatusCode.BadRequest, actualEx.HttpStatus);
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        public void ValidateDependentFieldEditableProperty_ShouldFail(bool dependentEditable, bool topLevelEditable)
        {
            var dependentCPF = new DropdownType() { Editable = dependentEditable };
            var topLevelCPF = new DropdownType() { Editable = topLevelEditable };

            var actualEx = Assert.Throws<HttpException>(() => ProfileServiceValidationHelper.ValidateDependentFieldEditableProperty(dependentCPF, topLevelCPF));

            Assert.Equal(ErrorResource.ErrorCPFNestedFieldsAlwaysEditable, actualEx.Message);
            Assert.Equal(HttpStatusCode.BadRequest, actualEx.HttpStatus);
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        public void ValidateDependentFieldHiddenProperty_ShouldFail(bool dependentHidden, bool topLevelHidden)
        {
            var dependentCPF = new DropdownType() { Hidden = dependentHidden };
            var topLevelCPF = new DropdownType() { Hidden = topLevelHidden };

            var actualEx = Assert.Throws<HttpException>(() => ProfileServiceValidationHelper.ValidateDependentFieldHiddenProperty(dependentCPF, topLevelCPF));

            Assert.Equal(ErrorResource.ErrorCPFNestedFieldsAlwaysVisible, actualEx.Message);
            Assert.Equal(HttpStatusCode.BadRequest, actualEx.HttpStatus);
        }

        [Theory]
        [InlineData(true, false)]
        [InlineData(false, true)]
        public void ValidateDependentFieldMandatoryProperty_ShouldFail(bool dependentMandatory, bool topLevelMandatory)
        {
            var dependentCPF = new DropdownType() { MappingId = 2, Mandatory = dependentMandatory };
            var topLevelCPF = new DropdownType() { MappingId = 1, Mandatory = topLevelMandatory };

            var actualEx = Assert.Throws<HttpException>(() => ProfileServiceValidationHelper.ValidateDependentFieldMandatoryProperty(dependentCPF, topLevelCPF));

            Assert.Equal(string.Format(ErrorResource.ErrorCPFDependentFieldInheritMandatory, dependentCPF.MappingId), actualEx.Message);
            Assert.Equal(HttpStatusCode.BadRequest, actualEx.HttpStatus);
        }

        [Fact]
        public void ValidateAssociations_SelectType_ShouldFail()
        {
            var topLevelCPF = new DropdownType()
            {
                PossibleValues = new List<Option>
                {
                    new Option { Value = "India" }
                }
            };

            var missingAssociationOption = "India";

            var dependentCPF = new DropdownType()
            {
                PossibleValues = new List<Option>()
            };

            var actualEx = Assert.Throws<HttpException>(() => ProfileServiceValidationHelper.ValidateAssociations(dependentCPF, topLevelCPF));

            Assert.Equal(string.Format(ErrorResource.ErrorCPFAssociationValueCount, missingAssociationOption), actualEx.Message);
            Assert.Equal(HttpStatusCode.BadRequest, actualEx.HttpStatus);
        }

        [Fact]
        public void ValidateAssociations_TextfieldType_ShouldFail()
        {
            var topLevelCPF = new DropdownType()
            {
                PossibleValues = new List<Option>
                {
                    new Option { Value = "India" }
                }
            };

            var missingAssociationOption = "India";

            var dependentCPF = new TextfieldType()
            {
                ValidationLogic = new List<ValidationLogic>()
            };

            var actualEx = Assert.Throws<HttpException>(() => ProfileServiceValidationHelper.ValidateAssociations(dependentCPF, topLevelCPF));

            Assert.Equal(string.Format(ErrorResource.ErrorCPFAssociationValueCount, missingAssociationOption), actualEx.Message);
            Assert.Equal(HttpStatusCode.BadRequest, actualEx.HttpStatus);
        }

        [Fact]
        public void ValidateOrphanAssociations_TextfieldType_ShouldFail()
        {
            var topLevelCPF = new DropdownType()
            {
                PossibleValues = new List<Option>()
            };

            var dependentCPF = new TextfieldType()
            {
                ValidationLogic = new List<ValidationLogic>
                {
                    new ValidationLogic { AssociationValue = "India" }
                }
            };

            var orphanAssociationValue = "India";

            var actualEx = Assert.Throws<HttpException>(() => ProfileServiceValidationHelper.ValidateOrphanAssociations(dependentCPF, topLevelCPF));

            Assert.Equal(string.Format(ErrorResource.ErrorCPFStrayAssociationValue, orphanAssociationValue), actualEx.Message);
            Assert.Equal(HttpStatusCode.BadRequest, actualEx.HttpStatus);
        }

        [Fact]
        public void ValidateOrphanAssociations_SelectType_ShouldFail()
        {
            var topLevelCPF = new DropdownType()
            {
                PossibleValues = new List<Option>()
            };

            var dependentCPF = new MultiselectType()
            {
                PossibleValues = new List<Option>
                {
                    new Option { AssociationValue = "India" }
                }
            };

            var orphanAssociationValue = "India";

            var actualEx = Assert.Throws<HttpException>(() => ProfileServiceValidationHelper.ValidateOrphanAssociations(dependentCPF, topLevelCPF));

            Assert.Equal(string.Format(ErrorResource.ErrorCPFStrayAssociationValue, orphanAssociationValue), actualEx.Message);
            Assert.Equal(HttpStatusCode.BadRequest, actualEx.HttpStatus);
        }

        [Theory]
        [InlineData("USA")]
        [InlineData("Australia")]
        public void ValidateAssociationValues_ShouldFail(string topLevelCPFUserSelection)
        {
            ITrieMap<Option> possibleValues = new TrieMap<Option>();
            possibleValues.Add("assam", new Option { Value = "Assam", AssociationValue = "India" });
            possibleValues.Add("arunachal", new Option { Value = "Arunachal", AssociationValue = "India" });
            possibleValues.Add("tripura", new Option { Value = "Tripura", AssociationValue = "India" });

            var userSelectedValues = new List<string> { "Assam" };

            var actualEx = Assert.Throws<HttpException>(() => ProfileServiceValidationHelper.ValidateAssociationValues(possibleValues, userSelectedValues, topLevelCPFUserSelection));

            Assert.Equal(string.Format(ErrorResource.ErrorCPFInvalidSelectTypeValue, "Assam"), actualEx.Message);
            Assert.Equal(HttpStatusCode.BadRequest, actualEx.HttpStatus);
        }

        #endregion

        private static TextfieldType TextfieldValueValidation_MockTextfieldTypeWithoutValidationLogic()
        {
            var json = FileTestHelper.LoadFile(FilePath("TextfieldValueValidation", "TextfieldTypeCustomProfileFieldWithoutValidationLogic.json"));
            return JsonConvert.DeserializeObject<TextfieldType>(json);
        }

        private static TextfieldType TextfieldValueValidation_MockTextfieldTypeWithoutValidationRegex()
        {
            var json = FileTestHelper.LoadFile(FilePath("TextfieldValueValidation", "TextfieldTypeCustomProfileFieldWithoutValidationRegex.json"));
            return JsonConvert.DeserializeObject<TextfieldType>(json);
        }

        private static TextfieldType TextfieldValueValidation_MockTextfieldType()
        {
            var json = FileTestHelper.LoadFile(FilePath("TextfieldValueValidation", "TextfieldTypeCustomProfileField.json"));
            return JsonConvert.DeserializeObject<TextfieldType>(json);
        }

        private static string FilePath(string functionName, string fileName)
        {
            return "TestData" + Path.DirectorySeparatorChar + "ProfileFields" + Path.DirectorySeparatorChar + functionName + Path.DirectorySeparatorChar + fileName;
        }
    }
}
