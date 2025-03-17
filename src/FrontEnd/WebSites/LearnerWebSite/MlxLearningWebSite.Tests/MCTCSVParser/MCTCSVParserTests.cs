// ***********************************************************************
// <copyright file="MCTCSVParserTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MlxLearningWebSite.Tests.MCTCSVParser
{
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd.Models;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Moq;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Xunit;

    public class MCTCSVParserTests
    {
        private readonly DataAccessFactory dataAccessFactory;

        private MecCsvParser mecparser;

        public MCTCSVParserTests()
        {
            dataAccessFactory = null;
        }

        [Fact]
        public void ParseQuestionsCSV_MultipleChoiceSuccess()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Multiple choice", "What is the capital?", "Delhi", "Mumbai", "Hyd", "Blr", "1;2;3");
            List<string> testChoices = new List<string>() { "Delhi", "Mumbai", "Hyd", "Blr"};
            QuestionsCSVData questionCSVData = PopulateTestQuestionCSVData("1", "Multiple choice", "What is the capital?", testChoices, "1;2;3", null);
           
            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            List<QuestionsCSVData> result = mecparser.ParseCsv();
            Assert.Single(result);
            Assert.IsType<List<QuestionsCSVData>>(result);
            CompareEntites(questionCSVData, result[0]);
        }

        #region Fill blanks question tests
        [Fact]
        public void ParseQuestionsCSV_FillBlanksSuccess_DefaultMatchCriterion()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Fill blanks", "| is the capital of India and | is a continent", string.Empty, string.Empty, string.Empty, string.Empty, "New Delhi|Asia;Europe;South Africa");
            FillBlankQuestionCorrectAnswers fillBlankQuestionCorrectAnswers = PopulateTestFillBlankQuestionCorrectAnswers();
            AdditionalInfo additionalInfo = PopulateTestAdditionalInfo();
            additionalInfo.FillBlankInfo.ForEach(x => x.MatchCriterion = (int)Microsoft.Learning.Mlx.Models.Enums.MatchCriterion.Contains);
            List<string> testChoices = new List<string>() { string.Empty, string.Empty, string.Empty, string.Empty };
            QuestionsCSVData questionCSVData = PopulateTestQuestionCSVData("1", "Fill blanks", "| is the capital of India and | is a continent", testChoices, JsonConvert.SerializeObject(fillBlankQuestionCorrectAnswers), JsonConvert.SerializeObject(additionalInfo));
            
            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            List<QuestionsCSVData> result = mecparser.ParseCsv();
            Assert.Single(result);
            Assert.IsType<List<QuestionsCSVData>>(result);
            CompareEntites(questionCSVData, result[0]);
            Assert.Equal(questionCSVData.AdditionalInfo, result[0].AdditionalInfo);
        }

        [Fact]
        public void ParseQuestionsCSV_FillBlankSuccess_CustomMatchCriterion()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Fill blanks", "| is the capital of India and | is a continent", string.Empty, string.Empty, string.Empty, string.Empty, "New Delhi|Asia;Europe;South Africa", string.Empty, "Exact match|Contains");
            FillBlankQuestionCorrectAnswers fillBlankQuestionCorrectAnswers = new FillBlankQuestionCorrectAnswers();
            fillBlankQuestionCorrectAnswers = PopulateTestFillBlankQuestionCorrectAnswers();
            AdditionalInfo additionalInfo = PopulateTestAdditionalInfo();
            List<string> testChoices = new List<string>() { string.Empty, string.Empty, string.Empty, string.Empty };
            QuestionsCSVData questionCSVData = PopulateTestQuestionCSVData("1", "Fill blanks", "| is the capital of India and | is a continent", testChoices, JsonConvert.SerializeObject(fillBlankQuestionCorrectAnswers), JsonConvert.SerializeObject(additionalInfo));

            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            List<QuestionsCSVData> result = mecparser.ParseCsv();
            Assert.Single(result);
            Assert.IsType<List<QuestionsCSVData>>(result);
            CompareEntites(questionCSVData, result[0]);
            Assert.Equal(questionCSVData.AdditionalInfo, result[0].AdditionalInfo);
        }

        [Theory]
        [InlineData("The capital of India is")]
        [InlineData("is the capital of India")]
        public void ParseQuestionsCSV_FillBlankQuestion_InvalidWithoutBlank(string questionText)
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Fill blanks", questionText, string.Empty, string.Empty, string.Empty, string.Empty, "New Delhi|Asia;Europe;South Africa", string.Empty, "Exact match|Contains");

            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorBlankAbsentQuestion, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_FillBlankQuestion_InvalidWithChoice()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Fill blanks", "| is the capital of India and | is a continent", "Delhi", string.Empty, string.Empty, string.Empty, "New Delhi|Asia;Europe;South Africa", string.Empty, "Exact match|Contains");

            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorInvalidNumberOfChoices, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_FillBlankQuestion_InvalidWithMultipleCorrectAnswersExactMatch()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Fill blanks", "| is the capital of India and | is a continent", string.Empty, string.Empty, string.Empty, string.Empty, "New Delhi;Delhi|Asia;Europe;South Africa", string.Empty, "Exact match|Contains");

            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorMultipleAnswersNotSupportedExactMatch, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_FillBlankQuestion_BlankMatchCriterionMismatch()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Fill blanks", "| is the capital of India and | is a continent", string.Empty, string.Empty, string.Empty, string.Empty, "New Delhi|Asia;Europe;South Africa", string.Empty, "Exact match|Contains|Exact match");

            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorBlankCountMatchCriterionCountMismatchQuestion, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_FillBlankQuestion_InvalidMatchCriterion()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Fill blanks", "| is the capital of India and | is a continent", string.Empty, string.Empty, string.Empty, string.Empty, "New Delhi|Asia;Europe;South Africa", string.Empty, "Exact match|Hello");

            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorInvalidMatchCriterion, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_FillBlankQuestion_BlankCountAnswerMismatch()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Fill blanks", "| is the capital of India and | is a continent", string.Empty, string.Empty, string.Empty, string.Empty, "New Delhi|Asia;Europe;South Africa|Hi;Hello", string.Empty, "Exact match|Contains");

            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorBlankCountAnswerCountMismatchQuestion, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_FillBlankQuestion_ValidAnswerExplanation()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "True false", "Equator passes through India", string.Empty, string.Empty, string.Empty, string.Empty, "false", "Answer Explanation");

            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorTrueFalseAnswerExplanationNotSupported, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        #endregion

        #region TrueFalse question tests

        [Fact]
        public void ParseQuestionsCSV_TrueFalseSuccess_DefaultChoices()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "True false", "Equator passes through India", string.Empty, string.Empty, string.Empty, string.Empty, "false");
            TrueFalseQuestionCorrectAnswers trueFalseQuestionCorrectAnswers = new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = Microsoft.Learning.Mlx.Models.Enums.TrueFalse.False.ToString() };
            List<string> testChoices = new List<string>() { string.Empty, string.Empty, string.Empty, string.Empty };
            QuestionsCSVData questionCSVData = PopulateTestQuestionCSVData("1", "True false", "Equator passes through India", testChoices, JsonConvert.SerializeObject(trueFalseQuestionCorrectAnswers), null);

            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            List<QuestionsCSVData> result = mecparser.ParseCsv();
            Assert.Single(result);
            Assert.IsType<List<QuestionsCSVData>>(result);
            CompareEntites(questionCSVData, result[0]);
            Assert.Equal(questionCSVData.AdditionalInfo, result[0].AdditionalInfo);
        }

        [Fact]
        public void ParseQuestionsCSV_TrueFalseSuccess_CustomChoices()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "True false", "Equator passes through India", "सही", "ग़लत", string.Empty, string.Empty, "ग़लत");
            TrueFalseQuestionCorrectAnswers trueFalseQuestionCorrectAnswers = new TrueFalseQuestionCorrectAnswers() { CorrectAnswers = "ग़लत" };
            List<string> testChoices = new List<string>() { "सही", "ग़लत", string.Empty, string.Empty };
            QuestionsCSVData questionCSVData = PopulateTestQuestionCSVData("1", "True false", "Equator passes through India", testChoices, JsonConvert.SerializeObject(trueFalseQuestionCorrectAnswers), null);

            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            List<QuestionsCSVData> result = mecparser.ParseCsv();
            Assert.Single(result);
            Assert.IsType<List<QuestionsCSVData>>(result);
            CompareEntites(questionCSVData, result[0]);
            Assert.Equal(questionCSVData.AdditionalInfo, result[0].AdditionalInfo);
        }

        [Fact]
        public void ParseQuestionsCSV_TrueFalseQuestion_AnswerExplanationNotSupported()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "True false", "Equator passes through India", string.Empty, string.Empty, string.Empty, string.Empty, "false", "Answer Explanation");

            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorTrueFalseAnswerExplanationNotSupported, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        #endregion

        [Theory]
        [InlineData("Serial Number")]
        [InlineData("Question Type")]
        [InlineData("Question Text")]
        [InlineData("Choice 1")]
        [InlineData("Choice 2")]
        [InlineData("Choice 3")]
        [InlineData("Choice 4")]
        [InlineData("Correct Answer")]
        public void ParseQuestionsCSV_MandatoryHeaderMissing(string missingHeader)
        {
            DataTable table = PopulateTableColumns(missingHeader);
            table.Rows.Add("1", "Single choice", "What is the capital?", "Delhi", "Mumbai", "Hyd");
            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorMandatoryQuestionHeadersMissing, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_InvalidHeader()
        {
            DataTable table = PopulateTableColumns(null, true);
            table.Rows.Add("1", "Single choice", "What is the capital?", "Delhi", "Mumbai", "Hyd", "Blr", "1");
            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorInvalidQuestionHeader, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_MandatoryValueMissing()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Single choice", " ", "Delhi", "Mumbai", "Hyd", "Blr", "1");
            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorMandatoryQuestionValueMissing, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_InvalidQuestionType()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Test choice", "What is the capital?", "Delhi", "Mumbai", "Hyd", "Blr", "1");
            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorQuestionTypeNotSupported, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_InvalidSingleQuestionAnswer_InvalidOptionNumber()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Single choice", "What is the capital?", "Delhi", "Mumbai", "Hyd", "Blr", "6");
            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorInvalidQuestionAnswerValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_InvalidSingleQuestionAnswer_MultipleAnswers()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Single choice", "What is the capital?", "Delhi", "Mumbai", "Hyd", "Blr", "1;2");
            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorInvalidQuestionAnswerValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_InvalidMultipleQuestionAnswer()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Multiple choice", "What is the capital?", "Delhi", "Mumbai", "Hyd", "Blr", "1;2;6");
            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            SangamException ex = Assert.Throws<SangamException>(() => mecparser.ParseCsv());
            Assert.Equal(ErrorResourceCode.ErrorInvalidQuestionAnswerValue, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatusCode);
        }

        [Fact]
        public void ParseQuestionsCSV_ValidateMultiChoiceAnswerExplanation()
        {
            DataTable table = PopulateTableColumns();
            table.Rows.Add("1", "Multiple choice", "What is the capital?", "Delhi", "Mumbai", "Hyd", "Blr", "1;2;3", "Delhi Explanation; ;Hyd Explanation");
            JObject answerExplanation = new JObject();
            string answerExplanationsValue = "Delhi Explanation; ;Hyd Explanation";
            string[] answerExplanations = answerExplanationsValue.Split(Constants.CSVMultivalueDelimeter);
            answerExplanation[Constants.AnswerExplanations] = JArray.FromObject(answerExplanations.Select(s => s.Trim()));

            QuestionsCSVData questionCSVData = new QuestionsCSVData()
            {
                SerialNumber = "1",
                QuestionType = "Multiple choice",
                QuestionText = "What is the capital?",
                Choice1 = "Delhi",
                Choice2 = "Mumbai",
                Choice3 = "Hyd",
                Choice4 = "Blr",
                CorrectAnswer = "1;2;3",
                AnswerExplanation = JsonConvert.SerializeObject(answerExplanation)
            };
            Stream stream = GetStream(table);
            this.mecparser = new MecCsvParser(new Mock<ILogger>().Object, stream, dataAccessFactory);
            List<QuestionsCSVData> result = mecparser.ParseCsv();
            Assert.Single(result);
            Assert.IsType<List<QuestionsCSVData>>(result);
            Assert.Equal(questionCSVData.AnswerExplanation, result[0].AnswerExplanation);
        }

        private void CompareEntites(QuestionsCSVData expected, QuestionsCSVData actual)
        {
            Assert.Equal(expected.SerialNumber, actual.SerialNumber);
            Assert.Equal(expected.QuestionType, actual.QuestionType);
            Assert.Equal(expected.QuestionText, actual.QuestionText);
            Assert.Equal(expected.Choice1, actual.Choice1);
            Assert.Equal(expected.Choice2, actual.Choice2);
            Assert.Equal(expected.Choice3, actual.Choice3);
            Assert.Equal(expected.Choice4, actual.Choice4);
            Assert.Equal(expected.CorrectAnswer, actual.CorrectAnswer);
            Assert.Equal(expected.AdditionalInfo, actual.AdditionalInfo);
        }

        private Stream GetStream(DataTable table)
        {
            StringBuilder sb = new StringBuilder();
            List<string> columns = new List<string>();
            foreach (DataColumn dataColumn in table.Columns)
            {
                columns.Add(dataColumn.ColumnName);
            }

            sb.AppendLine(string.Join(",", columns));

            foreach (DataRow row in table.Rows)
            {
                List<string> fields = row.ItemArray.Select(x => x.ToString()).ToList();
                sb.AppendLine(string.Join(",", fields));
            }

            // convert string to stream
            byte[] byteArray = Encoding.UTF8.GetBytes(sb.ToString());
            MemoryStream stream = new MemoryStream(byteArray);
            return stream;
        }

        private FillBlankQuestionCorrectAnswers PopulateTestFillBlankQuestionCorrectAnswers()
        {
            FillBlankQuestionCorrectAnswers fillBlankQuestionCorrectAnswers = new FillBlankQuestionCorrectAnswers();
            fillBlankQuestionCorrectAnswers.CorrectAnswers = new List<BlankAnswers>();
            fillBlankQuestionCorrectAnswers.CorrectAnswers.Add(new BlankAnswers() { BlankId = 1, Answers = new List<string>() { "New Delhi" } });
            fillBlankQuestionCorrectAnswers.CorrectAnswers.Add(new BlankAnswers() { BlankId = 2, Answers = new List<string>() { "Asia", "Europe", "South Africa" } });
            return fillBlankQuestionCorrectAnswers;
        }

        private AdditionalInfo PopulateTestAdditionalInfo()
        {
            AdditionalInfo additionalInfo = new AdditionalInfo();
            additionalInfo.FillBlankInfo = new List<BlankInfo>();
            additionalInfo.FillBlankInfo.Add(new BlankInfo() { BlankId = 1, BlankType = (int)Microsoft.Learning.Mlx.Models.Enums.BlankType.OpenEntry, MatchCriterion = (int)Microsoft.Learning.Mlx.Models.Enums.MatchCriterion.ExactMatch });
            additionalInfo.FillBlankInfo.Add(new BlankInfo() { BlankId = 2, BlankType = (int)Microsoft.Learning.Mlx.Models.Enums.BlankType.OpenEntry, MatchCriterion = (int)Microsoft.Learning.Mlx.Models.Enums.MatchCriterion.Contains });
            return additionalInfo;
        }

        private QuestionsCSVData PopulateTestQuestionCSVData(string serialNumber, string questionType, string questionText, List<string> choices, string correctAnswer, string additionalInfo)
        {
            QuestionsCSVData questionCSVData = new QuestionsCSVData()
            {
                SerialNumber = serialNumber,
                QuestionType = questionType,
                QuestionText = questionText,
                Choice1 = choices[0],
                Choice2 = choices[1],
                Choice3 = choices[2],
                Choice4 = choices[3],
                CorrectAnswer = correctAnswer,
                AdditionalInfo = additionalInfo
            };

            return questionCSVData;
        }

        private DataTable PopulateTableColumns(string missingHeader = null, bool isInvalid = false)
        {
            DataTable table = new DataTable();

            if (string.IsNullOrWhiteSpace(missingHeader) || !missingHeader.Equals(MecCsvParser.SerialNumber))
            {
                table.Columns.Add(MecCsvParser.SerialNumber);
            }

            if (string.IsNullOrWhiteSpace(missingHeader) || !missingHeader.Equals(MecCsvParser.QuestionType))
            {
                table.Columns.Add(MecCsvParser.QuestionType);
            }

            if (string.IsNullOrWhiteSpace(missingHeader) || !missingHeader.Equals(MecCsvParser.QuestionTexts))
            {
                table.Columns.Add(MecCsvParser.QuestionTexts);
            }

            if (string.IsNullOrWhiteSpace(missingHeader) || !missingHeader.Equals(MecCsvParser.Choice1))
            {
                table.Columns.Add(MecCsvParser.Choice1);
            }

            if (string.IsNullOrWhiteSpace(missingHeader) || !missingHeader.Equals(MecCsvParser.Choice2))
            {
                table.Columns.Add(MecCsvParser.Choice2);
            }

            if (string.IsNullOrWhiteSpace(missingHeader) || !missingHeader.Equals(MecCsvParser.Choice3))
            {
                table.Columns.Add(MecCsvParser.Choice3);
            }

            if (string.IsNullOrWhiteSpace(missingHeader) || !missingHeader.Equals(MecCsvParser.Choice4))
            {
                table.Columns.Add(MecCsvParser.Choice4);
            }

            if (string.IsNullOrWhiteSpace(missingHeader) || !missingHeader.Equals(MecCsvParser.CorrectAnswer))
            {
                table.Columns.Add(MecCsvParser.CorrectAnswer);
            }

            if (string.IsNullOrWhiteSpace(missingHeader) || !missingHeader.Equals(MecCsvParser.AnswerExplanation))
            {
                table.Columns.Add(MecCsvParser.AnswerExplanation);
            }

            if (string.IsNullOrWhiteSpace(missingHeader) || !missingHeader.Equals(MecCsvParser.MatchCriterion))
            {
                table.Columns.Add(MecCsvParser.MatchCriterion);
            }

            if (isInvalid)
            {
                table.Columns.Add("Test Header");
            }

            return table;
        }
    }
}