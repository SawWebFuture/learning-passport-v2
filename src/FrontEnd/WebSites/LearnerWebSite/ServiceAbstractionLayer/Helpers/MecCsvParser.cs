// ***********************************************************************
// <copyright file="MecCsvParser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Data;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using CsvHelper;
    using CsvHelper.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.FrontEnd.Models;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.Models;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using rm.Trie;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class MEC CSV Parser.
    /// </summary>
    public class MecCsvParser
    {
        /// <summary>
        /// The serial number.
        /// </summary>
        public static readonly string SerialNumber = "Serial Number";

        /// <summary>
        /// The question text.
        /// </summary>
        public static readonly string QuestionTexts = "Question Text";

        /// <summary>
        /// The question type.
        /// </summary>
        public static readonly string QuestionType = "Question Type";

        /// <summary>
        /// The first choice.
        /// </summary>
        public static readonly string Choice1 = "Choice 1";

        /// <summary>
        /// The second choice.
        /// </summary>
        public static readonly string Choice2 = "Choice 2";

        /// <summary>
        /// The third choice.
        /// </summary>
        public static readonly string Choice3 = "Choice 3";

        /// <summary>
        /// The fourth choice.
        /// </summary>
        public static readonly string Choice4 = "Choice 4";

        /// <summary>
        /// The fifth choice.
        /// </summary>
        public static readonly string Choice5 = "Choice 5";

        /// <summary>
        /// The sixth choice.
        /// </summary>
        public static readonly string Choice6 = "Choice 6";

        /// <summary>
        /// The correct answer.
        /// </summary>
        public static readonly string CorrectAnswer = "Correct Answer";

        /// <summary>
        /// The additional information.
        /// </summary>
        public static readonly string AdditionalInfo = "Additional Info";

        /// <summary>
        /// The answer explanation.
        /// </summary>
        public static readonly string AnswerExplanation = "Answer Explanation";

        /// <summary>
        /// The partial marking enabled.
        /// </summary>
        public static readonly string PartialMarkingEnabled = "Partial Marking Enabled";

        /// <summary>
        /// The total marks.
        /// </summary>
        public static readonly string TotalMarks = "Total Marks";

        /// <summary>
        /// The match criterion.
        /// </summary>
        public static readonly string MatchCriterion = "Match Criterion";

        /// <summary>
        /// The fill blanks question type.
        /// </summary>
        private const string FillBlanksTypeValue = "Fill blanks";

        /// <summary>
        /// The true false question type.
        /// </summary>
        private const string TrueFalseTypeValue = "True false";

        /// <summary>
        /// The true false question type.
        /// </summary>
        private const string SingleChoiceTypeValue = "Single choice";

        /// <summary>
        /// The true false question type.
        /// </summary>
        private const string MultipleChoiceTypeValue = "Multiple choice";

        /// <summary>
        /// The true false question type.
        /// </summary>
        private const int TrueFalseNumberOptions = 2;

        /// <summary>
        /// The list of mandatory question headers.
        /// </summary>
        private static readonly List<string> MandatoryQuestionHeaders = new List<string>() { "Serial Number", "Question Type", "Question Text", "Choice 1", "Choice 2", "Choice 3", "Choice 4", "Correct Answer" };

        /// <summary>
        /// The list of optional question headers.
        /// </summary>
        private static readonly List<string> NonMandatoryQuestionHeaders = new List<string>() { Choice5, Choice6, AnswerExplanation, TotalMarks, MatchCriterion };

        /// <summary>
        /// The list of optional valued choice headers in questions CSV.
        /// </summary>
        private static readonly List<string> MultipleChoiceHeaders = new List<string>() { "Choice 2", "Choice 3", "Choice 4", "Choice 5", "Choice 6" };

        /// <summary>
        /// The list of question types in questions CSV.
        /// </summary>
        private static readonly List<string> QuestionTypes = new List<string>() { "Single choice", "Multiple choice", "Fill blanks", "True false" };

        /// <summary>
        /// The list of match criteriion types in questions CSV.
        /// </summary>
        private static readonly Dictionary<int, string> MatchCriterionTypes = new Dictionary<int, string>() { { (int)Mlx.Models.Enums.MatchCriterion.ExactMatch, "Exact match" }, { (int)Mlx.Models.Enums.MatchCriterion.Contains, "Contains" } };

        /// <summary>
        /// The header items
        /// </summary>
        private static List<KeyValuePair<string, string>> headerItems = new List<KeyValuePair<string, string>>();

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// The stream
        /// </summary>
        private Stream stream;

        /// <summary>
        /// The CSV items by columns model object
        /// </summary>
        private CsvItemsByColumnsModel csvItemsByColumnsModelObject = new CsvItemsByColumnsModel();

        /// <summary>
        /// List of headers in the imported user CSV
        /// </summary>
        private List<string> headerList;

        /// <summary>
        /// List of user objects parsed from the CSV.
        /// </summary>
        private List<CsvParserObject> csvUserDataParseList;

        /// <summary>
        /// List of user objects parsed from the CSV to be supplied to XML Parser.
        /// </summary>
        private List<CsvUserData> csvUserDataList;

        /// <summary>
        /// List of custom profile field details in the system.
        /// </summary>
        private List<ProfileField> profileFields;

        /// <summary>
        /// List of users in Db.
        /// </summary>
        private List<MLXUser> usersInDb;

        /// <summary>
        /// Initializes static members of the <see cref="MecCsvParser"/> class.
        /// </summary>
        static MecCsvParser()
        {
            // We can keep populating dictionary
            headerItems.Add(new KeyValuePair<string, string>("answer", "Answer"));
            headerItems.Add(new KeyValuePair<string, string>("answer", "Ans"));
            headerItems.Add(new KeyValuePair<string, string>("isprivate", "Is Private"));
            headerItems.Add(new KeyValuePair<string, string>("isprivate", "IsPrivate"));
            headerItems.Add(new KeyValuePair<string, string>("emailaddress", "Email Address"));
            headerItems.Add(new KeyValuePair<string, string>("emailaddress", "EmailAddress"));
            headerItems.Add(new KeyValuePair<string, string>("emailaddress", "Email Id"));
            headerItems.Add(new KeyValuePair<string, string>("emailaddress", "EmailId"));
            headerItems.Add(new KeyValuePair<string, string>("phonenumber", "Phone Number"));
            headerItems.Add(new KeyValuePair<string, string>("phonenumber", "PhoneNumber"));
            headerItems.Add(new KeyValuePair<string, string>("countrycode", "Country Code"));
            headerItems.Add(new KeyValuePair<string, string>("countrycode", "CountryCode"));
            headerItems.Add(new KeyValuePair<string, string>("contact", "Contact"));
            headerItems.Add(new KeyValuePair<string, string>("username", "UserName"));
            headerItems.Add(new KeyValuePair<string, string>("username", "User Name"));
            headerItems.Add(new KeyValuePair<string, string>("password", "Password"));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MecCsvParser"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="stream">The stream input.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        public MecCsvParser(ILogger logger, Stream stream, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.stream = stream;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Validate that value of match criterion is one of the allowed values
        /// </summary>
        /// <param name="matchCriterion">Match criterion.</param>
        /// <param name="errorMessage">Error message</param>
        public static void ValidateMatchCriterion(string matchCriterion, string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(matchCriterion) || !MatchCriterionTypes.Values.ToHashSet().Contains(matchCriterion.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                throw new SangamException(errorMessage, ErrorResourceCode.ErrorInvalidMatchCriterion, HttpStatusCode.BadRequest, Severity.Ordinary);
            }
        }

        /// <summary>
        /// Validate that value of match criterion is one of the allowed values
        /// </summary>
        /// <param name="matchCriterion">Match criterion.</param>
        /// <param name="errorMessage">Error message</param>
        public static void ValidateMatchCriterion(int matchCriterion, string errorMessage)
        {
            if (!MatchCriterionTypes.Keys.ToHashSet().Contains(matchCriterion))
            {
                throw new SangamException(errorMessage, ErrorResourceCode.ErrorInvalidMatchCriterion, HttpStatusCode.BadRequest, Severity.Ordinary);
            }
        }

        /// <summary>
        /// Validate that value of blank type is one of the possible values.
        /// </summary>
        /// <param name="blankType">Blank Type.</param>
        /// <param name="errorMessage">Error Message.</param>
        public static void ValidateBlankType(int blankType, string errorMessage)
        {
            if (blankType != (int)BlankType.OpenEntry)
            {
                throw new SangamException(errorMessage, ErrorResourceCode.ErrorInvalidBlankType, HttpStatusCode.BadRequest, Severity.Ordinary);
            }
        }

        /// <summary>
        /// Get number of blanks in the question text.
        /// </summary>
        /// <param name="questionText">Question Text.</param>
        /// <returns>Number of blanks in the question text</returns>
        public static int GetNumberOfBlanksQuestion(string questionText)
        {
           if (string.IsNullOrWhiteSpace(questionText))
           {
                return 0;
           }

           return questionText.Count(f => f == Constants.CSVFillBlankDelimeter);
        }

        /// <summary>
        /// Check if the number of blanks in the question text is zero.
        /// </summary>
        /// <param name="numBlanks">Number of blanks.</param>
        /// <param name="errorMessage">Error message.</param>
        public static void ValidateNumberBlanks(int numBlanks, string errorMessage)
        {
            if (numBlanks == 0)
            {
                throw new SangamException(errorMessage, ErrorResourceCode.ErrorBlankAbsentQuestion, HttpStatusCode.BadRequest, Severity.Ordinary);
            }
        }

        /// <summary>
        /// Validates and populates answer explanation.
        /// </summary>
        /// <param name="maxNumberPossible">Maximun possible number of answer explanations for a specific question.</param>
        /// <param name="answerExplanationsValue">Answer explanation string.</param>
        /// <param name="rowindex">Row index.</param>
        /// <param name="questionType">Question Type</param>
        public static string ValidatePopulateAnswerExplanation(int maxNumberPossible, string answerExplanationsValue, int rowindex, int questionType)
        {
            string result = string.Empty;
            if (!string.IsNullOrWhiteSpace(answerExplanationsValue))
            {
                string[] answerExplanations;

                if (answerExplanationsValue.Contains(Constants.CSVMultivalueDelimeter))
                {
                    answerExplanations = answerExplanationsValue.Split(Constants.CSVMultivalueDelimeter);
                }
                else
                {
                    answerExplanations = new string[] { answerExplanationsValue };
                }

                switch (questionType)
                {
                    case (int)Mlx.Models.Enums.QuestionType.FillBlank:

                        if (answerExplanations.Length > maxNumberPossible)
                        {
                            throw new SangamException(string.Format(ErrorResource.ErrorInvalidAnswerExplanationCountQuestionsCSV, "blanks", rowindex), ErrorResourceCode.ErrorAnswerExplanationCountBlankCountMismatch, HttpStatusCode.BadRequest, Severity.Ordinary);
                        }

                        FillBlankAnswerExplanations fillBlankAnswerExplanations = new FillBlankAnswerExplanations();
                        fillBlankAnswerExplanations.AnswerExplanations = new List<BlankAnswerExplanation>();
                        for (int i = 1; i <= answerExplanations.Length; i++)
                        {
                            BlankAnswerExplanation blankAnswerExplanation = new BlankAnswerExplanation()
                            {
                                BlankId = i,
                                Explanation = !string.IsNullOrWhiteSpace(answerExplanations[i - 1]) ? answerExplanations[i - 1].Trim() : string.Empty
                            };

                            fillBlankAnswerExplanations.AnswerExplanations.Add(blankAnswerExplanation);
                        }

                        result = JsonConvert.SerializeObject(fillBlankAnswerExplanations);

                        break;

                    case (int)Mlx.Models.Enums.QuestionType.TrueFalse:

                        throw new SangamException(string.Format(ErrorResource.ErrorTrueFalseAnswerExplanationNotSupportedCSV, rowindex), ErrorResourceCode.ErrorTrueFalseAnswerExplanationNotSupported, HttpStatusCode.BadRequest, Severity.Ordinary);

                    case (int)Mlx.Models.Enums.QuestionType.SingleOptionCorrect:
                    case (int)Mlx.Models.Enums.QuestionType.MultipleOptionsCorrect:

                        if (answerExplanations.Length > maxNumberPossible)
                        {
                            throw new SangamException(string.Format(ErrorResource.ErrorInvalidAnswerExplanationCountQuestionsCSV, "options", rowindex), ErrorResourceCode.ErrorAnswerExplanationCountOptionCountMismatch, HttpStatusCode.BadRequest, Severity.Ordinary);
                        }

                        JObject answerExplanation = new JObject();
                        answerExplanation[Constants.AnswerExplanations] = JArray.FromObject(answerExplanations.Select(s => s.Trim()));

                        result = JsonConvert.SerializeObject(answerExplanation);

                        break;

                    default:

                        throw new SangamException(ErrorResource.ErrorInvalidQuestionTypeAnswerSubmission, ErrorResourceCode.ErrorQuestionTypeNotSupported, HttpStatusCode.BadRequest, Severity.Ordinary);
                }
            }            

            return result;
        }

        /// <summary>
        /// Validate that the number of blanks in question text is same as the number of match criterion and correct answers.
        /// </summary>
        /// <param name="numBlanks">Number of blanks.</param>
        /// <param name="matchCriteria">Array of match criterion</param>
        /// <param name="answers">Array of correct answers</param>
        /// <param name="errorNumMatchCriterion">Error message string</param>
        /// <param name="errorNumAnswers">Error message string</param>
        public static void ValidateBlankFormat(int numBlanks, string[] matchCriteria, string[] answers, string errorNumMatchCriterion, string errorNumAnswers)
        {
            if (matchCriteria.Length != numBlanks)
            {
                throw new SangamException(errorNumMatchCriterion, ErrorResourceCode.ErrorBlankCountMatchCriterionCountMismatchQuestion, HttpStatusCode.BadRequest, Severity.Ordinary);
            }

            if (answers.Length != numBlanks)
            {
                throw new SangamException(errorNumAnswers, ErrorResourceCode.ErrorBlankCountAnswerCountMismatchQuestion, HttpStatusCode.BadRequest, Severity.Ordinary);
            }
        }

        /// <summary>
        /// Validate the value of answer of a true false type question when choices are specified.
        /// </summary>
        /// <param name="option1">First option's value.</param>
        /// <param name="option2">Second option's value.</param>
        /// <param name="answer">Answer</param>
        /// <param name="errorMessage">Error message.</param>
        public static void ValidateTrueFalseQuestionAnswerValueChoicesPresent(string option1, string option2, string answer, string errorMessage)
        {
            HashSet<string> choices = new HashSet<string>();
            choices.Add(option1);
            choices.Add(option2);

            if (!choices.Contains(answer, StringComparer.OrdinalIgnoreCase))
            {
                throw new SangamException(errorMessage, ErrorResourceCode.ErrorInvalidQuestionAnswerValue, HttpStatusCode.BadRequest);
            }
        }

        /// <summary>
        /// Validate the number of options in true false type question.
        /// </summary>
        /// <param name="numOptions">Number of options.</param>
        /// <param name="errorMessage">Error message.</param>
        public static void ValidateTrueFalseNumberOptions(int numOptions, string errorMessage)
        {
            if (numOptions != 2 && numOptions != 0)
            {
                throw new SangamException(errorMessage, ErrorResourceCode.ErrorInvalidChoicesTrueFalse, HttpStatusCode.BadRequest);
            }
        }

        /// <summary>
        /// Validate the value of answer of true false type question when no options specified.
        /// </summary>
        /// <param name="answer">Answer value</param>
        /// <param name="errorMessage">Error message</param>
        public static void ValidateTrueFalseAnswerValueChoicesAbsent(string answer, string errorMessage)
        {
            if (!answer.Equals(TrueFalse.True.ToString(), StringComparison.InvariantCultureIgnoreCase) && !answer.Equals(TrueFalse.False.ToString(), StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SangamException(errorMessage, ErrorResourceCode.ErrorInvalidQuestionAnswerValue, HttpStatusCode.BadRequest);
            }
        }

        /// <summary>
        /// Validates the email format.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="emailId">The email identifier.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public static bool ValidateEmailFormat(ILogger logger, string emailId)
        {
            if (string.IsNullOrWhiteSpace(emailId))
            {
                return false;
            }

            try
            {
                AuthenticationIdentity idpType = (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);

                if (AuthenticationIdentity.Email.Equals(idpType))
                {
                    // Basic validation for ADB2C type login.
                    if (string.IsNullOrWhiteSpace(emailId) || emailId.Length > 200)
                    {
                        return false;
                    }

                    return true;
                }
                else
                {
                    // email id validation
                    var emailAddress = new System.Net.Mail.MailAddress(emailId);
                    return emailAddress.Address == emailId;
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CSVParsing));
                return false;
            }
        }

        /// <summary>
        /// Validated phone number format
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="identityStr">input provided</param>
        /// <returns>true if valid phone number</returns>
        public static bool ValidatePhoneFormat(ILogger logger, string identityStr)
        {
            if (string.IsNullOrWhiteSpace(identityStr))
            {
                return false;
            }

            bool valid = false;
            try
            {
                // Validates a generic international phone number
                var regex = @"^\+?(\d[\d-. ]+)?(\([\d-. ]+\))?[\d-. ]+\d$";

                if (Regex.Match(identityStr, regex, RegexOptions.None, TimeSpan.FromSeconds(Constants.RegexMatchTimeoutSpan)).Success)
                {
                    valid = true;
                }
                else
                {
                }

                return valid;
            }
            catch (RegexMatchTimeoutException ex)
            {
                string msg = ex.Message;
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CSVParsing));
                return false;
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CSVParsing));
                return false;
            }
        }

        /// <summary>
        /// Validate offline user identity string.
        /// Currently the only validation is that minimum length 
        /// </summary>
        /// <param name="identityStr">User identity </param>
        /// <returns>True if validation succeeds</returns>
        public static bool ValidateOfflineId(string identityStr)
        {
            if (string.IsNullOrWhiteSpace(identityStr) || identityStr.Length < 3)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Gets the list of user data from CSV.
        /// </summary>
        /// <returns> List of user information objects.</returns>
        public List<CsvUserData> GetCsvUserDataList()
        {
            return this.csvUserDataList;
        }

        /// <summary>
        /// Initializes the custom profile details in the system for use in header validation and extended profile name and mapping id conversion.
        /// </summary>
        public async Task InitializeCustomProfileDetailsAsync()
        {
            var orgConfigNew = dataAccessFactory.GetOrganizationConfigNewInstance();

            // TODO Remove hardcoding once org id changes are done.
            this.profileFields = await orgConfigNew.GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);
        }

        /// <summary>
        /// Reads header of CSV.
        /// </summary>
        /// <param name="csvReader">The Stream Reader.</param>
        /// <param name="requiredHeaders">The required Identity Provider.</param>
        public void ReadHeaders(StreamReader csvReader, string[] requiredHeaders)
        {
            string inputDataRead;
            if ((inputDataRead = csvReader.ReadLine()) != null)
            {
                string[] rowValues;
                rowValues = inputDataRead.Trim().Split(',');
                for (int i = 0; i < rowValues.Length; i++)
                {
                    string header = rowValues[i].Trim();

                    //// Validate headers
                    if (!this.ValidateHeaderUserCSV(header, requiredHeaders))
                    {
                        throw new SangamException(ErrorResource.ErrorInvalidHeader, ErrorResourceCode.ErrorInvalidHeader, HttpStatusCode.BadRequest);
                    }

                    this.headerList.Add(header);
                }
            }
        }

        /// <summary>
        /// Reads rows of CSV. Parallelly parses them. 
        /// </summary>
        /// <param name="csvReader">The Stream Reader.</param>
        /// <param name="requiredHeaders">The required identity provider.</param>
        public void ReadParseData(StreamReader csvReader, string[] requiredHeaders)
        {
            string inputDataRead;
            int count = 0;
            Dictionary<int, string> filedict = new Dictionary<int, string>();

            //// Read row data from the CSV and assign the row number. This is done for all rows of the CSV.
            while ((inputDataRead = csvReader.ReadLine()) != null)
            {
                filedict[count] = inputDataRead;
                count++;
            }

            ConcurrentQueue<CsvParserObject> concCsvUserDataParseList = new ConcurrentQueue<CsvParserObject>();
            ConcurrentQueue<Exception> exceptions = new ConcurrentQueue<Exception>();
            ConcurrentQueue<int> rownumber = new ConcurrentQueue<int>();

            if (filedict != null && filedict.Count > 0)
            {
                //// Parallely split and partially parse read CSV rows.
                Parallel.ForEach(
                filedict,
                row =>
                {
                    try
                    {
                        string csvSplit = "(?:^|,)(\"(?:[^\"]+|\"\")*\"|[^,]*)";
                        string matchedString = string.Empty;

                        MatchCollection matchedFields = Regex.Matches(row.Value, csvSplit, RegexOptions.Compiled, TimeSpan.FromSeconds(Constants.RegexMatchTimeoutSpan));
                        int countmatch = matchedFields.Count;

                        JObject extendedProfileFields = new JObject();

                        //// Initialize to null as only those columns will ultimately be updated in DB which have non values in the CSV.
                        CsvParserObject userRow = new CsvParserObject(true)
                        {
                            //// Populate row number in the uploaded CSV - to be used for ordering in case of exceptions.
                            RowNumber = row.Key
                        };

                        for (int i = 0; i < countmatch; i++)
                        {
                            matchedString = matchedFields[i].Value.TrimStart(',').Trim();

                            if (string.Equals(this.headerList[i], LocResources.GenericResource.FirstName, StringComparison.OrdinalIgnoreCase))
                            {
                                userRow.FirstName = matchedString;
                            }
                            else if (string.Equals(this.headerList[i], LocResources.GenericResource.LastName, StringComparison.OrdinalIgnoreCase))
                            {
                                userRow.LastName = matchedString;
                            }
                            else if (requiredHeaders.Any(x => string.Equals(this.headerList[i], x, StringComparison.OrdinalIgnoreCase)))
                            {
                                if (string.Equals(this.headerList[i], LocResources.GenericResource.CountryCode, StringComparison.OrdinalIgnoreCase))
                                {
                                    userRow.CountryCode = matchedString;
                                }
                                else if (string.Equals(this.headerList[i], LocResources.GenericResource.Password, StringComparison.OrdinalIgnoreCase))
                                {
                                    userRow.Password = matchedString;
                                }
                                else
                                {
                                    userRow.Contact = matchedString;
                                }
                            }
                            else
                            {
                                extendedProfileFields[this.headerList[i]] = matchedString;
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(userRow.Contact))
                        {
                            if (this.AuthIdentityUsesPhone())
                            {
                                userRow.Contact = FormatCountryCode(userRow.CountryCode, userRow.Contact);
                            }

                            userRow.CustomProfileFields = extendedProfileFields;

                            concCsvUserDataParseList.Enqueue(userRow);
                        }
                    }
                    catch (Exception ex)
                    {
                        exceptions.Enqueue(ex);
                        rownumber.Enqueue(row.Key + 2);
                    }
                });

                this.csvUserDataParseList = concCsvUserDataParseList.ToList();
            }

            if (exceptions.Count > 0)
            {
                // Throwing custom exception. This is a system generated exception without specific row numbers. Row numbers will be mentioned if an exception occurs during data validation which is taken care of in another method below.
                SangamException ex = new SangamException(ErrorResource.ErrorReadingParsing, ErrorResourceCode.ErrorValueShouldBeString, HttpStatusCode.PreconditionFailed, Severity.Significant, new AggregateException(exceptions));

                //// Concatenating first 10 exceptions in order of appearance from top to bottom in the CSV
                List<int> topExceptions = rownumber.OrderBy(x => x).Take(10).ToList();
                ex.Data["rownumbers"] = string.Join(",", topExceptions);

                throw ex;
            }
        }

        /// <summary>
        /// Parallelly populates and validates custom profile fields across all rows.
        /// </summary>
        public void PopulateValidateCustomProfileMapping()
        {
            //// Get list of users which are being imported in the CSV but ALREADY EXIST in the DB and have a NON NULL/ NON EMPTY value for Custom Profile Field Column.
            IUser userDataAccess = dataAccessFactory.GetUserInstance();

            this.usersInDb = userDataAccess.GetBulkUsersList(this.csvUserDataParseList.Select(x => x.Contact).ToList()).Where(x => !string.IsNullOrWhiteSpace(x.CustomProfileFields)).ToList();

            ConcurrentQueue<int> invalidRows = new ConcurrentQueue<int>();

            ConcurrentQueue<CsvParserObject> concValidateCsvUserDataParseList = new ConcurrentQueue<CsvParserObject>();

            //// Parallel processing of CSV rows to convert the custom profile name in JObject key to corresponding Mapping Id and Check if each user element that is being imported in the CSV ALREADY EXISTS in the DB and has a NON NULL/ NON EMPTY value for Custom Profile Field Column.
            Parallel.ForEach(
                this.csvUserDataParseList,
                element =>
                {
                    //// Check if each user element that is being imported in the CSV ALREADY EXISTS in the DB and has a NON NULL/ NON EMPTY value for Custom Profile Field Column
                    var userInDB = this.usersInDb.Where(x => x.EmailAddress == element.Contact).FirstOrDefault();
                    JObject currentFields = (userInDB != null) ? JObject.Parse(userInDB.CustomProfileFields) : new JObject();

                    //// Value will be set to true if invalid data encountered in row.
                    bool validationFailed = false;

                    foreach (KeyValuePair<string, JToken> updatedField in element.CustomProfileFields)
                    {
                        string value = string.Empty;

                        //// Only supporting string values as of now
                        if (updatedField.Value.Type != JTokenType.String)
                        {
                            invalidRows.Enqueue(element.RowNumber + 2);
                            validationFailed = true;
                            break;
                        }

                        ProfileField customPF = FindProfileFieldByName(updatedField.Key, this.profileFields);

                        if (customPF == null)
                        {
                            invalidRows.Enqueue(element.RowNumber + 2);
                            validationFailed = true;
                            logger.LogInformation(string.Format("Profile field by name {0} not found", updatedField.Key));
                            continue;
                        }

                        if (updatedField.Value == null || updatedField.Value.Type == JTokenType.Null || updatedField.Value.ToString() == string.Empty)
                        {
                            continue;
                        }

                        try
                        {
                            switch (customPF)
                            {
                                case TextfieldType tft:
                                    value = updatedField.Value.ToObject<string>();
                                    ProfileServiceValidationHelper.TextfieldValueValidation(value, tft, Constants.DefaultLanguage);

                                    currentFields[tft.MappingId.ToString()] = value;

                                    break;
                                case DropdownType ddt:
                                    value = updatedField.Value.ToObject<string>();
                                    ProfileServiceValidationHelper.ValidValueCheck(ddt.OptionsTrieMap, value);

                                    currentFields[ddt.MappingId.ToString()] = value;

                                    break;
                                case MultiselectType mst:
                                    var values = updatedField.Value.ToObject<string>().Split(Constants.CSVMultivalueDelimeter).ToList();
                                    ProfileServiceValidationHelper.ValidValuesCheck(mst.OptionsTrieMap, values);

                                    currentFields[mst.MappingId.ToString()] = JArray.FromObject(values);

                                    break;
                            }
                        }
                        catch (Exception)
                        {
                            invalidRows.Enqueue(element.RowNumber + 2);
                            validationFailed = true;
                            continue;
                        }
                    }

                    //// Enqueue only of its a valid row
                    if (!validationFailed)
                    {
                        element.CustomProfileFields = currentFields;
                        concValidateCsvUserDataParseList.Enqueue(element);
                    }
                });

            if (invalidRows.Count > 0)
            {
                //// Concatenating first 10 exceptions in order of appearance from top to bottom in the CSV
                List<int> topExceptions = invalidRows.OrderBy(x => x).Take(10).ToList();
                SangamException ex = new SangamException(ErrorResource.ErrorValidatingData, ErrorResourceCode.ErrorCustomProfileInvalidFields, HttpStatusCode.PreconditionFailed, Severity.Ordinary);

                ex.Data["rownumbers"] = string.Join(",", topExceptions);
                throw ex;
            }

            this.csvUserDataParseList = concValidateCsvUserDataParseList.ToList();
        }

        /// <summary>
        /// Validates header of user CSV provided.
        /// </summary>
        /// <param name="header">The header string to be validated.</param>
        /// <param name="requiredHeaders">The required identity provider.</param>
        /// <returns>true if valid header.</returns>
        public bool ValidateHeaderUserCSV(string header, string[] requiredHeaders)
        {
            if (!string.Equals(header, LocResources.GenericResource.FirstName, StringComparison.OrdinalIgnoreCase) &&
                                !string.Equals(header, LocResources.GenericResource.LastName, StringComparison.OrdinalIgnoreCase) &&
                                !requiredHeaders.Any(x => x.Equals(header, StringComparison.OrdinalIgnoreCase)) &&
                                FindProfileFieldByName(header, this.profileFields) == null)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validates the CSV.
        /// </summary>
        /// <param name="requiredHeaders">The required headers.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public async Task<(bool, StringResult)> ValidateCsvRowwiseAsync(string[] requiredHeaders)
        {
            StringResult errorMessageToClient;
            if (requiredHeaders == null || requiredHeaders.Length == 0)
            {
                errorMessageToClient = new StringResult() { Error = LocResources.GlobalResource.MissingRequiredHeadersIDP };
                return (false, errorMessageToClient);
            }

            errorMessageToClient = await this.ParseUserCsvRowWiseAsync(requiredHeaders);

            if (errorMessageToClient.Error != null)
            {
                return (false, errorMessageToClient);
            }

            return (true, errorMessageToClient);
        }

        /// <summary>
        /// Validates if username is valid.
        /// </summary>
        /// <param name="validationFunction">Function that validates the contact details.</param>
        /// <param name="invalidContact">Invalid username.</param>
        /// <param name="rowNumberWithFault">Row number with invalid entry</param>
        /// <returns>true if valid, else false.</returns>
        public bool IsValidContact(Func<ILogger, string, bool> validationFunction, out string invalidContact, out int rowNumberWithFault)
        {
            List<string> contacts = this.csvUserDataList.Select(x => x.Contact).ToList();
            for (int i = 0; i < contacts.Count; i++)
            {
                if (!validationFunction(logger, contacts[i]))
                {
                    invalidContact = contacts[i];
                    rowNumberWithFault = i;
                    return false;
                }
            }

            invalidContact = null;
            rowNumberWithFault = 0;
            return true;
        }

        /// <summary>
        /// Validates if username is valid.
        /// </summary>
        /// <param name="validationFunction">Function that validates the contact details.</param>
        /// <returns>true if valid, else false.</returns>
        public async Task<(bool, string, int)> IsValidOfflineIdentityAsync(Func<string, string, Task<bool>> validationFunction)
        {
            string invalidContact;
            int rowNumberWithFault;

            for (int i = 0; i < csvUserDataList.Count; i++)
            {
                var userData = csvUserDataList[i];
                var isValid = await validationFunction(userData.Contact, userData.Password);
                if (isValid)
                {
                    invalidContact = userData.Contact;
                    rowNumberWithFault = i;
                    return (false, invalidContact, rowNumberWithFault);
                }
            }

            invalidContact = null;
            rowNumberWithFault = 0;
            return (true, invalidContact, rowNumberWithFault);
        }

        /// <summary>
        /// Parses and validates the stream for questions from the CSV.
        /// </summary>
        /// <returns>List of parsed questions from the CSV.</returns>
        public List<QuestionsCSVData> ParseCsv()
        {
            try
            {
                List<QuestionsCSVData> csvrows = new List<QuestionsCSVData>();
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    Delimiter = Constants.QuestionsDelimeter,
                    IgnoreBlankLines = true,
                    TrimOptions = TrimOptions.Trim,
                    HasHeaderRecord = true,
                    MissingFieldFound = null
                };

                using (var reader = new StreamReader(this.stream))
                using (var csv = new CsvReader(reader, config))
                {
                    csv.Context.RegisterClassMap<QuestionsCSVMap>();
                    csv.Read();
                    csv.ReadHeader();
                    var csvheaders = csv.HeaderRecord;
                    int rowindex = 1;
                    Dictionary<string, bool> optionalQuestionHeaders = new Dictionary<string, bool>() { { MecCsvParser.Choice5, false }, { MecCsvParser.Choice6, false }, { MecCsvParser.AnswerExplanation, false }, { MecCsvParser.PartialMarkingEnabled, false }, { MecCsvParser.TotalMarks, false }, { MecCsvParser.MatchCriterion, false } };

                    //// Verify if mandatory headers are present in the CSV.
                    List<string> missingHeaders;
                    if (!IsPresentMandatoryCSVHeaders(csvheaders, MandatoryQuestionHeaders, out missingHeaders))
                    {
                        throw new SangamException(string.Format(ErrorResource.ErrorMandatoryQuestionHeadersMissing, string.Join(Constants.QuestionsDelimeter, missingHeaders)), ErrorResourceCode.ErrorMandatoryQuestionHeadersMissing, HttpStatusCode.BadRequest, Severity.Ordinary);
                    }

                    //// Verify if each header in the CSV is valid.
                    List<string> invalidHeaders;
                    if (!IsValidQuestionCSVHeaders(csvheaders, MandatoryQuestionHeaders.Concat(new List<string>(optionalQuestionHeaders.Keys)).ToList(), out invalidHeaders))
                    {
                        throw new SangamException(string.Format(ErrorResource.ErrorInvalidQuestionHeader, string.Join(Constants.QuestionsDelimeter, invalidHeaders)), ErrorResourceCode.ErrorInvalidQuestionHeader, HttpStatusCode.BadRequest, Severity.Ordinary);
                    }

                    //// Populate a record of optional headers that are present
                    try
                    {
                        foreach (var optionalHeader in NonMandatoryQuestionHeaders)
                        {
                            if (csvheaders.Contains(optionalHeader))
                            {
                                optionalQuestionHeaders[optionalHeader] = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new SangamException(ErrorResource.ErrorParsingOptionalHeadersQuestionsCSV, ErrorResourceCode.ErrorParsingOptionalHeadersQuestionsCSV, HttpStatusCode.BadRequest, Severity.Ordinary, ex);
                    }

                    while (csv.Read())
                    {
                        Dictionary<string, string> rowdata = new Dictionary<string, string>();
                        string fieldvalue = string.Empty;
                        foreach (var header in MandatoryQuestionHeaders)
                        {
                            try
                            {
                                fieldvalue = csv.GetField(header);
                                rowdata.Add(header, fieldvalue);
                            }
                            catch (Exception ex)
                            {
                                throw new SangamException(string.Format(ErrorResource.ErrorParsingQuestionRowColumn, header, rowindex), ErrorResourceCode.ErrorParsingQuestionRowColumn, HttpStatusCode.BadRequest, Severity.Ordinary, ex);
                            }
                        }

                        foreach (KeyValuePair<string, bool> optionalHeader in optionalQuestionHeaders)
                        {
                            if (optionalHeader.Value)
                            {
                                try
                                {
                                    fieldvalue = csv.GetField(optionalHeader.Key);
                                    rowdata.Add(optionalHeader.Key, fieldvalue);
                                }
                                catch (Exception ex)
                                {
                                    throw new SangamException(string.Format(ErrorResource.ErrorParsingQuestionRowColumn, optionalHeader, rowindex, Severity.Ordinary), ErrorResourceCode.ErrorParsingQuestionRowColumn, HttpStatusCode.BadRequest, Severity.Ordinary, ex);
                                }
                            }
                        }

                        //// Verify that all mandatory values are present.
                        string missingValueHeader = string.Empty;
                        if (!IsPresentMandatoryValuesQuestionsCSV(rowdata, MandatoryQuestionHeaders, out missingValueHeader))
                        {
                            throw new SangamException(string.Format(ErrorResource.ErrorMandatoryQuestionValueMissing, missingValueHeader, rowindex), ErrorResourceCode.ErrorMandatoryQuestionValueMissing, HttpStatusCode.BadRequest, Severity.Ordinary);
                        }

                        if (!QuestionTypes.Contains(rowdata[MecCsvParser.QuestionType]))
                        {
                            throw new SangamException(string.Format(ErrorResource.ErrorInvalidQuestionType, rowindex), ErrorResourceCode.ErrorQuestionTypeNotSupported, HttpStatusCode.BadRequest, Severity.Ordinary);
                        }

                        QuestionsCSVData record = PopulateQuestionRecord(rowdata, optionalQuestionHeaders);

                        //// Calculate and validate number of options
                        
                        int numOptions = 0;

                        if (!string.IsNullOrWhiteSpace(rowdata["Choice 1"]))
                        {
                            numOptions++;
                        }

                        foreach (var choice in MultipleChoiceHeaders)
                        {
                            if ((MandatoryQuestionHeaders.Contains(choice) || optionalQuestionHeaders[choice] == true) && !string.IsNullOrWhiteSpace(rowdata[choice]))
                            {
                                numOptions++;
                            }
                        }

                        if (!rowdata[MecCsvParser.QuestionType].Equals(FillBlanksTypeValue))
                        {
                            //// Verify that successive options are populated ONLY IFF all preceding options have been populated.
                            ValidateQuestionOptionsCSV(numOptions, rowdata, optionalQuestionHeaders, rowindex);
                        }

                        //// Verify that correct answer is an integer, greater than equal to 1 and less than equal to total number of options.
                        int correctAnswer = 0;
                        switch (rowdata[MecCsvParser.QuestionType])
                        {
                            case SingleChoiceTypeValue:
                                if (!(int.TryParse(record.CorrectAnswer, out correctAnswer) && (correctAnswer <= numOptions && correctAnswer >= 1)))
                                {
                                    throw new SangamException(string.Format(ErrorResource.ErrorInvalidQuestionAnswerQuestionsCSV, rowindex), ErrorResourceCode.ErrorInvalidQuestionAnswerValue, HttpStatusCode.BadRequest);
                                }

                                //// Validate and populate answer explanation
                                record.AnswerExplanation = ValidatePopulateAnswerExplanation(numOptions, rowdata[MecCsvParser.AnswerExplanation], rowindex, (int)Mlx.Models.Enums.QuestionType.SingleOptionCorrect);

                                //// Validate match criterion does not exist
                                ValidateMatchCriterionNotExists(rowdata, optionalQuestionHeaders, rowindex);

                                break;

                            case MultipleChoiceTypeValue:
                                if (rowdata[MecCsvParser.CorrectAnswer].Contains(Constants.CSVMultivalueDelimeter))
                                {
                                    string[] correctAnswers = rowdata[MecCsvParser.CorrectAnswer].Split(Constants.CSVMultivalueDelimeter);
                                    foreach (var answer in correctAnswers)
                                    {
                                        if (!int.TryParse(answer, out correctAnswer) || (correctAnswer > numOptions || correctAnswer < 1))
                                        {
                                            throw new SangamException(string.Format(ErrorResource.ErrorInvalidQuestionAnswerQuestionsCSV, rowindex), ErrorResourceCode.ErrorInvalidQuestionAnswerValue, HttpStatusCode.BadRequest);
                                        }
                                    }

                                    correctAnswers = correctAnswers.OrderBy(x => x).ToArray();
                                    rowdata[MecCsvParser.CorrectAnswer] = string.Join(Constants.QuestionsDelimeter, correctAnswers);
                                }
                                else
                                {
                                    if (!(int.TryParse(record.CorrectAnswer, out correctAnswer) && (correctAnswer <= numOptions && correctAnswer >= 1)))
                                    {
                                        throw new SangamException(string.Format(ErrorResource.ErrorInvalidQuestionAnswerQuestionsCSV, rowindex), ErrorResourceCode.ErrorInvalidQuestionAnswerValue, HttpStatusCode.BadRequest);
                                    }
                                }

                                //// Validate and populate answer explanation
                                record.AnswerExplanation = ValidatePopulateAnswerExplanation(numOptions, rowdata[MecCsvParser.AnswerExplanation], rowindex, (int)Mlx.Models.Enums.QuestionType.MultipleOptionsCorrect);

                                //// Validate match criterion does not exist
                                ValidateMatchCriterionNotExists(rowdata, optionalQuestionHeaders, rowindex);

                                break;

                            case FillBlanksTypeValue:
                                if (numOptions > 0)
                                {
                                    throw new SangamException(string.Format(ErrorResource.ErrorInvalidNumberOfChoicesQuestionsCSV, rowindex), ErrorResourceCode.ErrorInvalidNumberOfChoices, HttpStatusCode.BadRequest);
                                }

                                int numBlanks = GetNumberOfBlanksQuestion(rowdata[MecCsvParser.QuestionTexts]);

                                //// Validate that the question has at least 1 blank.
                                ValidateNumberBlanks(numBlanks, string.Format(ErrorResource.ErrorBlankAbsentQuestionsCSV, rowindex));

                                //// Validate and populate answer explanation
                                if (!string.IsNullOrWhiteSpace(rowdata[MecCsvParser.AnswerExplanation]))
                                {
                                    record.AnswerExplanation = ValidatePopulateAnswerExplanation(numBlanks, rowdata[MecCsvParser.AnswerExplanation], rowindex, (int)Mlx.Models.Enums.QuestionType.FillBlank);
                                }

                                List<BlankInfo> blankInfoList = new List<BlankInfo>();
                                List<BlankAnswers> blankAnswersList = new List<BlankAnswers>();

                                if (rowdata[MecCsvParser.CorrectAnswer].Contains(Constants.CSVFillBlankDelimeter))
                                {
                                    string[] answersToBlanks = rowdata[MecCsvParser.CorrectAnswer].Split(Constants.CSVFillBlankDelimeter);
                                    string[] matchCriteriaBlanks;
                                    if (optionalQuestionHeaders[MecCsvParser.MatchCriterion] && !string.IsNullOrWhiteSpace(rowdata[MecCsvParser.MatchCriterion]))
                                    {
                                        matchCriteriaBlanks = rowdata[MecCsvParser.MatchCriterion].Split(Constants.CSVFillBlankDelimeter);
                                    }
                                    else
                                    {
                                        matchCriteriaBlanks = new string[numBlanks];
                                        Array.Fill(matchCriteriaBlanks, MatchCriterionTypes[(int)Mlx.Models.Enums.MatchCriterion.Contains]);
                                    }                   

                                    ValidateBlankFormat(numBlanks, matchCriteriaBlanks, answersToBlanks, string.Format(ErrorResource.ErrorBlankCountMatchCriterionCountMismatchQuestionsCSV, rowindex), string.Format(ErrorResource.ErrorBlankCountAnswerCountMismatchQuestionsCSV, rowindex));

                                    int blankId = 1;

                                    //// Iterate over the answer to each blank
                                    foreach (var answer in answersToBlanks)
                                    {
                                        BlankAnswers blankAnswer = PopulateFillBlankQuestionDetails(blankId, matchCriteriaBlanks[blankId - 1], answer, rowindex);

                                        BlankInfo blankInfo = PopulateAdditionalInfoFillBlankQuestion(blankId, matchCriteriaBlanks[blankId - 1]);                                                                            

                                        blankInfoList.Add(blankInfo);
                                        blankAnswersList.Add(blankAnswer);

                                        blankId++;
                                    }                                  
                                }
                                else
                                {
                                    if (numBlanks != 1)
                                    {
                                        throw new SangamException(string.Format(ErrorResource.ErrorBlankCountAnswerCountMismatchQuestionsCSV, rowindex), ErrorResourceCode.ErrorBlankCountQuestion, HttpStatusCode.BadRequest, Severity.Ordinary);
                                    }

                                    string[] matchCriteriaBlanks;
                                    string[] answersToBlanks = new string[] { rowdata[MecCsvParser.CorrectAnswer] };

                                    if (optionalQuestionHeaders[MecCsvParser.MatchCriterion] && !string.IsNullOrWhiteSpace(rowdata[MecCsvParser.MatchCriterion]))
                                    {
                                        matchCriteriaBlanks = new string[] { rowdata[MecCsvParser.MatchCriterion] };
                                    }
                                    else
                                    {
                                        matchCriteriaBlanks = new string[] { MatchCriterionTypes[(int)Mlx.Models.Enums.MatchCriterion.Contains] };
                                    }

                                    ValidateBlankFormat(numBlanks, matchCriteriaBlanks, answersToBlanks, string.Format(ErrorResource.ErrorBlankCountMatchCriterionCountMismatchQuestionsCSV, rowindex), string.Format(ErrorResource.ErrorBlankCountAnswerCountMismatchQuestionsCSV, rowindex));

                                    BlankAnswers blankAnswer = PopulateFillBlankQuestionDetails(1, matchCriteriaBlanks[0], rowdata[MecCsvParser.CorrectAnswer], rowindex);

                                    BlankInfo blankInfo = PopulateAdditionalInfoFillBlankQuestion(1, matchCriteriaBlanks[0]);

                                    blankInfoList.Add(blankInfo);
                                    blankAnswersList.Add(blankAnswer);
                                }

                                FillBlankQuestionCorrectAnswers fillBlankQuestionCorrectAnswers = new FillBlankQuestionCorrectAnswers();
                                fillBlankQuestionCorrectAnswers.CorrectAnswers = blankAnswersList;
                                AdditionalInfo additionalInfo = new AdditionalInfo();
                                additionalInfo.FillBlankInfo = blankInfoList;
                                record.CorrectAnswer = JsonConvert.SerializeObject(fillBlankQuestionCorrectAnswers);
                                record.AdditionalInfo = JsonConvert.SerializeObject(additionalInfo);
                                break;

                            case TrueFalseTypeValue:
                                ValidateTrueFalseNumberOptions(numOptions, string.Format(ErrorResource.ErrorInvalidNumberOfChoicesQuestionsCSV, rowindex));

                                TrueFalseQuestionCorrectAnswers correctAnswersTrueFalse;

                                if (numOptions == 2)
                                {                                    
                                    record.Choice1 = rowdata["Choice 1"];
                                    record.Choice2 = rowdata["Choice 2"];
                                    ValidateTrueFalseQuestionAnswerValueChoicesPresent(rowdata["Choice 1"], rowdata["Choice 2"], rowdata[MecCsvParser.CorrectAnswer], string.Format(ErrorResource.ErrorInvalidQuestionAnswerQuestionsCSV, rowindex));
                                    correctAnswersTrueFalse = new TrueFalseQuestionCorrectAnswers()
                                    {
                                        CorrectAnswers = rowdata[MecCsvParser.CorrectAnswer]
                                    };
                                }
                                else
                                {
                                    record.Choice1 = string.Empty;
                                    record.Choice2 = string.Empty;
                                    ValidateTrueFalseAnswerValueChoicesAbsent(rowdata[MecCsvParser.CorrectAnswer], string.Format(ErrorResource.ErrorInvalidQuestionAnswerQuestionsCSV, rowindex));
                                    correctAnswersTrueFalse = new TrueFalseQuestionCorrectAnswers()
                                    {
                                        CorrectAnswers = string.Equals(rowdata[MecCsvParser.CorrectAnswer], TrueFalse.True.ToString(), StringComparison.InvariantCultureIgnoreCase) ?
                                                       TrueFalse.True.ToString() :
                                                       TrueFalse.False.ToString()
                                    };
                                }         

                                //// Validate and populate answer explanation
                                record.AnswerExplanation = ValidatePopulateAnswerExplanation(TrueFalseNumberOptions, rowdata[MecCsvParser.AnswerExplanation], rowindex, (int)Mlx.Models.Enums.QuestionType.TrueFalse);
                                record.CorrectAnswer = JsonConvert.SerializeObject(correctAnswersTrueFalse);

                                //// Validate match criterion does not exist
                                ValidateMatchCriterionNotExists(rowdata, optionalQuestionHeaders, rowindex);

                                break;

                            default:
                                throw new SangamException(ErrorResource.ErrorQuestionTypeNotSupported, ErrorResourceCode.ErrorQuestionTypeNotSupported, HttpStatusCode.BadRequest, LoggingConstants.Severity.Ordinary);
                        }                     

                        csvrows.Add(record);
                        rowindex++;
                    }
                }

                return csvrows;
            }
            catch (SangamException ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CSVParsing));
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CSVParsing));
                throw new SangamException(string.Format(ErrorResource.ErrorParsingQuestionsGeneric), ErrorResourceCode.ErrorGenericParsingQuestions, HttpStatusCode.BadRequest, Severity.Significant, ex);
            }
        }

        // Finds corresponding profile fields for each name value pair.
        private static ProfileField FindProfileFieldByName(string name, List<ProfileField> profileFields)
        {
            foreach (var pf in profileFields)
            {
                foreach (var localizedName in pf.Name)
                {
                    // Updating custom profile fields through csv/json,
                    // is only supported by using default translation of custom profile field name.
                    if (localizedName.IsDefault && localizedName.Value.Equals(name, StringComparison.OrdinalIgnoreCase))
                    {
                        return pf;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Format country code.
        /// </summary>
        /// <param name="countryCode">The country code.</param>
        /// <param name="contact">The contact.</param>
        /// <returns> Formatted country code concatenated to phone number.</returns>
        private static string FormatCountryCode(string countryCode, string contact)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
            {
                throw new SangamException(ErrorResource.ErrorFormattingCountryCode, ErrorResourceCode.ErrorCountryCodeMissingIncorrect, HttpStatusCode.BadRequest, Severity.Minor);
            }

            char[] charsToTrim = { '+', '0', ' ', '\t' };

            try
            {
                //// Trim spaces
                countryCode = countryCode.Trim();

                //// Trim all the leading zeroes and pluses
                //// Trimming leading pluses to handle the case when multiple leading pluses are present
                countryCode = countryCode.TrimStart(charsToTrim);

                if (string.IsNullOrWhiteSpace(countryCode))
                {
                    throw new SangamException(ErrorResource.ErrorFormattingCountryCode, ErrorResourceCode.ErrorCountryCodeMissingIncorrect, HttpStatusCode.BadRequest, Severity.Minor);
                }

                //// Append a single plus as prefix
                countryCode = string.Format("{0}{1}", '+', countryCode);

                //// Append it to phone number with a space
                string processedcontact = string.Format("{0}{1}{2}", countryCode, ' ', contact);

                return processedcontact;
            }
            catch (Exception ex)
            {
                throw new SangamException(ErrorResource.ErrorFormattingCountryCode, ErrorResourceCode.ErrorCountryCodeMissingIncorrect, HttpStatusCode.BadRequest, Severity.Minor, ex);
            }
        }

        /// <summary>
        /// Validate that no blank options are left before the next option is filled in the CSV.
        /// </summary>
        /// <param name="blankId"> Number of options in the row</param>
        /// <param name="matchCriterion">Row read from the CSV.</param>
        private BlankInfo PopulateAdditionalInfoFillBlankQuestion(int blankId, string matchCriterion)
        {
            BlankInfo blankInfo = new BlankInfo()
            {
                BlankId = blankId,
                BlankType = (int)BlankType.OpenEntry,
                MatchCriterion = string.Equals(MatchCriterionTypes[0], matchCriterion.Trim()) ? 
                                (int)Mlx.Models.Enums.MatchCriterion.ExactMatch :
                                (int)Mlx.Models.Enums.MatchCriterion.Contains
            };

            return blankInfo;
        }

        /// <summary>
        /// Validate that no blank options are left before the next option is filled in the CSV.
        /// </summary>
        /// <param name="blankId"> Number of options in the row</param>
        /// <param name="matchCriterion">Row read from the CSV.</param>
        /// <param name="correctAnswer">Optional question headers in the CSV.</param>
        /// <param name="rowindex">Row index</param>
        private BlankAnswers PopulateFillBlankQuestionDetails(int blankId, string matchCriterion, string correctAnswer, int rowindex)
        {
            ValidateMatchCriterion(matchCriterion, string.Format(ErrorResource.ErrorInvalidMatchCriterionQuestionsCSV, rowindex));

            string[] blankAnswers;
            if (correctAnswer.Contains(Constants.CSVMultivalueDelimeter))
            {
                if (string.IsNullOrWhiteSpace(matchCriterion) || string.Equals(matchCriterion.Trim(), MatchCriterionTypes[(int)Mlx.Models.Enums.MatchCriterion.ExactMatch], StringComparison.OrdinalIgnoreCase))
                {
                    throw new SangamException(string.Format(ErrorResource.ErrorMultipleAnswersNotSupportedExactMatchQuestionsCSV, rowindex), ErrorResourceCode.ErrorMultipleAnswersNotSupportedExactMatch, HttpStatusCode.BadRequest, Severity.Ordinary);
                }

                blankAnswers = correctAnswer.Split(Constants.CSVMultivalueDelimeter);              
            }
            else
            {
                blankAnswers = new string[] { correctAnswer };
            }

            foreach (var possibleAnswer in blankAnswers)
            {
                if (string.IsNullOrWhiteSpace(possibleAnswer) || string.IsNullOrWhiteSpace(possibleAnswer.Trim()))
                {
                    throw new SangamException(string.Format(ErrorResource.ErrorFillBlankPossibleAnswerCSV, rowindex), ErrorResourceCode.ErrorFillBlankPossibleAnswer, HttpStatusCode.BadRequest, Severity.Ordinary);
                }
            }

            BlankAnswers result = new BlankAnswers()
            {
                BlankId = blankId,
                Answers = blankAnswers.ToList()
            };

            return result;
        }

        /// <summary>
        /// Validate match criterion does not exist.
        /// </summary>
        /// <param name="rowdata">Row read from the CSV.</param>
        /// <param name="optionalQuestionHeaders">Optional question headers in the CSV.</param>
        /// <param name="rowindex">Row index.</param>
        private void ValidateMatchCriterionNotExists(Dictionary<string, string> rowdata, Dictionary<string, bool> optionalQuestionHeaders, int rowindex)
        {
            if (optionalQuestionHeaders[MecCsvParser.MatchCriterion] && !string.IsNullOrWhiteSpace(rowdata[MecCsvParser.MatchCriterion]))
            {
                throw new SangamException(string.Format(ErrorResource.ErrorMatchCriterionNonNullQuestionsCSV, rowindex), ErrorResourceCode.ErrorAdditionalInfoValue, HttpStatusCode.BadRequest, Severity.Ordinary);
            }
        }

        /// <summary>
        /// Validate that no blank options are left before the next option is filled in the CSV.
        /// </summary>
        /// <param name="numOptions"> Number of options in the row</param>
        /// <param name="rowdata">Row read from the CSV.</param>
        /// <param name="optionalQuestionHeaders">Optional question headers in the CSV.</param>
        /// <param name="rowindex">Row index.</param>
        private void ValidateQuestionOptionsCSV(int numOptions, Dictionary<string, string> rowdata, Dictionary<string, bool> optionalQuestionHeaders, int rowindex)
        {
            for (int i = 2; i < 5; i++)
            {
                if (numOptions >= i && string.IsNullOrWhiteSpace(rowdata[string.Format("{0}{1}{2}", "Choice", ' ', i)]))
                {
                    throw new SangamException(string.Format(ErrorResource.ErrorInvalidQuestionChoicePopulated, i, rowindex), ErrorResourceCode.ErrorInvalidQuestionChoicePopulated, HttpStatusCode.BadRequest, Severity.Ordinary);
                }
            }

            if (numOptions >= 5 && (!optionalQuestionHeaders[MecCsvParser.Choice5] || string.IsNullOrWhiteSpace(rowdata[MecCsvParser.Choice5])))
            {
                throw new SangamException(string.Format(ErrorResource.ErrorInvalidQuestionChoicePopulated, 5, rowindex), ErrorResourceCode.ErrorInvalidQuestionChoicePopulated, HttpStatusCode.BadRequest, Severity.Ordinary);
            }
        }

        /// <summary>
        /// Populates the question record form the parsed csv row.
        /// </summary>
        /// <param name="rowdata"> Row read from the CSV.</param>
        /// <param name="optionalQuestionHeaders"> Optional headers of the Questions CSV.</param>
        /// <returns> Populated question record.</returns>
        private QuestionsCSVData PopulateQuestionRecord(Dictionary<string, string> rowdata, Dictionary<string, bool> optionalQuestionHeaders)
        {
            QuestionsCSVData record = new QuestionsCSVData();
            record.SerialNumber = rowdata[MecCsvParser.SerialNumber];
            record.QuestionType = rowdata[MecCsvParser.QuestionType];
            record.QuestionText = rowdata[MecCsvParser.QuestionTexts];
            record.Choice1 = rowdata[MecCsvParser.Choice1];
            record.Choice2 = rowdata[MecCsvParser.Choice2];
            record.Choice3 = rowdata[MecCsvParser.Choice3];
            record.Choice4 = rowdata[MecCsvParser.Choice4];
            record.CorrectAnswer = rowdata[MecCsvParser.CorrectAnswer];

            if (optionalQuestionHeaders[MecCsvParser.Choice5])
            {
                record.Choice5 = rowdata[MecCsvParser.Choice5];
            }

            if (optionalQuestionHeaders[MecCsvParser.Choice6])
            {
                record.Choice6 = rowdata[MecCsvParser.Choice6];
            }

            record.AdditionalInfo = null;

            if (optionalQuestionHeaders[MecCsvParser.AnswerExplanation])
            {
                record.AnswerExplanation = rowdata[MecCsvParser.AnswerExplanation];
            }

            if (optionalQuestionHeaders[MecCsvParser.PartialMarkingEnabled])
            {
                record.PartialMarkingEnabled = rowdata[MecCsvParser.PartialMarkingEnabled];
            }

            if (optionalQuestionHeaders[MecCsvParser.TotalMarks])
            {
                record.TotalMarks = rowdata[MecCsvParser.TotalMarks];
            }

            return record;
        }

        /// <summary>
        /// Verify that mandatory headers are present in the parsed CSV.
        /// </summary>
        /// <param name="csvheaders"> Headers of the parsed CSV.</param>
        /// <param name="mandatoryQuestionHeaders"> Mandatory headers of the questions CSV.</param>
        /// <param name="missingHeaders"> Outputs missing headers if any.</param>
        /// <returns>True, if all mandatory headers are present, false otherwise.</returns>
        private bool IsPresentMandatoryCSVHeaders(string[] csvheaders, List<string> mandatoryQuestionHeaders, out List<string> missingHeaders)
        {
            missingHeaders = new List<string>();
            foreach (var header in mandatoryQuestionHeaders)
            {
                if (!csvheaders.Contains(header))
                {
                    missingHeaders.Add(header);
                }
            }

            return !missingHeaders.Any();
        }

        /// <summary>
        /// Verify that all headers are valid.
        /// </summary>
        /// <param name="csvheaders"> Headers of the parsed CSV.</param>
        /// <param name="questionHeaders"> All headers in the questions CSV.</param>
        /// <param name="invalidHeaders"> Output parameter. </param>
        /// <returns>True, if all headers are valid, false otherwise.</returns>
        private bool IsValidQuestionCSVHeaders(string[] csvheaders, List<string> questionHeaders, out List<string> invalidHeaders)
        {
            invalidHeaders = new List<string>();
            foreach (var header in csvheaders)
            {
                if (!questionHeaders.Contains(header) && !questionHeaders.Contains(header))
                {
                    invalidHeaders.Add(header);
                }
            }

            return !invalidHeaders.Any();
        }

        /// <summary>
        /// Validates if mandatory values are present in the row data.
        /// </summary>
        /// <param name="rowdata"> Data of row parsed by the CSV.</param>
        /// <param name="mandatoryQuestionHeaders"> Mandatory headers of the questions CSV.</param>
        /// <param name="missingValueHeader"> Mandatory header for which the value is missing.</param>
        /// <returns>True, if all mandatory values are present, false otherwise.</returns>
        private bool IsPresentMandatoryValuesQuestionsCSV(Dictionary<string, string> rowdata, List<string> mandatoryQuestionHeaders, out string missingValueHeader)
        {
            switch (rowdata[MecCsvParser.QuestionType])
            {
                case SingleChoiceTypeValue:
                case MultipleChoiceTypeValue:
                    foreach (var header in mandatoryQuestionHeaders)
                    {
                        if (header != MecCsvParser.Choice2 && header != MecCsvParser.Choice3 && header != MecCsvParser.Choice4 && string.IsNullOrWhiteSpace(rowdata[header]))
                        {
                            missingValueHeader = header;
                            return false;
                        }
                    }

                    break;

                case TrueFalseTypeValue:
                case FillBlanksTypeValue:
                    foreach (var header in mandatoryQuestionHeaders)
                    {
                        if (header != MecCsvParser.Choice1 && header != MecCsvParser.Choice2 && header != MecCsvParser.Choice3 && header != MecCsvParser.Choice4 && string.IsNullOrWhiteSpace(rowdata[header]))
                        {
                            missingValueHeader = header;
                            return false;
                        }
                    }

                    break;

                default:
                    missingValueHeader = string.Empty;
                    return true;
            }

            missingValueHeader = string.Empty;
            return true;
        }

        /// <summary>
        /// Verify if the required headers are present in the CSV
        /// </summary>
        /// <param name="requiredHeaders"> The required headers list.</param>
        /// <returns>True, if each required header is present. False, otherwise.</returns>
        private bool IsValidRequiredHeaders(string[] requiredHeaders)
        {
            try
            {
                var lookup = headerItems.ToLookup(kvp => kvp.Key, kvp => kvp.Value);

                for (int i = 0; i < requiredHeaders.Length; i++)
                {
                    string requiredHeader = requiredHeaders[i].Trim().Replace(" ", string.Empty).ToLower(CultureInfo.InvariantCulture);
                    var lookedUpHeaders = lookup[requiredHeader];
                    if (this.headerList.Find(item => lookedUpHeaders.Contains(item, StringComparer.OrdinalIgnoreCase)) == null)
                    {
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new SangamException(LocResources.GlobalResource.MissingRequiredHeadersCSV, ErrorResourceCode.ErrorInvalidHeader, HttpStatusCode.BadRequest, Severity.Minor, ex);
            }
        }

        /// <summary>
        /// Whether Authentication Identity uses Phone.
        /// </summary>
        /// <returns>True, if authentication identity uses phone. False, otherwise.</returns>
        private bool AuthIdentityUsesPhone()
        {
            AuthenticationIdentity idpType = (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);
            if (idpType.Equals(AuthenticationIdentity.Phone))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Parses the User CSV Row wise into a list of objects.
        /// </summary>
        /// <param name="requiredHeaders">The required identity provider.</param>
        /// <returns>String Result.</returns>
        private async Task<StringResult> ParseUserCsvRowWiseAsync(string[] requiredHeaders)
        {
            try
            {
                using (var csvReader = new StreamReader(this.stream))
                {
                    this.csvUserDataParseList = new List<CsvParserObject>();
                    this.csvUserDataList = new List<CsvUserData>();
                    this.headerList = new List<string>();

                    //// Initialize the custom profile details in the system for use in header validation and extended profile name and mapping id conversion.
                    await this.InitializeCustomProfileDetailsAsync();

                    //// Read Headers.
                    this.ReadHeaders(csvReader, requiredHeaders);

                    //// Verify Required Headers are present
                    if (!this.IsValidRequiredHeaders(requiredHeaders))
                    {
                        return new StringResult() { Error = LocResources.GlobalResource.IncorrectHeaderCsvParsing };
                    }

                    //// Read the rows containing data.
                    this.ReadParseData(csvReader, requiredHeaders);
                    //// Do the Name to Mapping Id conversion for Extended Profile attribute in each row object by iterating over each row object of CSV to convert the custom profile name in JObject key 
                    //// to corresponding Mapping Id and Check if each user element that is being imported in the CSV ALREADY EXISTS in the DB and has a NON NULL/ NON EMPTY value for Custom Profile Field Column.
                    this.PopulateValidateCustomProfileMapping();
                }

                //// Generate the list of user related information with serialised value for custom profile fields for each user. This list is directly supplied to the XML Parser function which then converts it to XML
                this.csvUserDataList = this.csvUserDataParseList
                                               .Select(x => new CsvUserData()
                                               {
                                                   FirstName = x.FirstName,
                                                   LastName = x.LastName,
                                                   Contact = x.Contact,
                                                   Password = x.Password,
                                                   CustomProfileFields = (x.CustomProfileFields != null) ? JsonConvert.SerializeObject(x.CustomProfileFields, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None }) : null
                                               }).ToList();

                return new StringResult();
            }
            catch (SangamException ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CSVParsing));

                if (Constants.InvalidHeader.Equals(ex.Message))
                {
                    return new StringResult() { Error = LocResources.GlobalResource.IncorrectHeaderCsvParsing };
                }
                else if (ErrorResource.IDPValueMissingCSV.Equals(ex.Message))
                {
                    return new StringResult() { Error = LocResources.GlobalResource.ValueOf + requiredHeaders[0] + LocResources.GlobalResource.MissingFromCSV };
                }
                else if (ErrorResource.ErrorReadingParsing.Equals(ex.Message))
                {
                    return new StringResult() { Error = LocResources.GlobalResource.ErrorReadingParsing + " on rows " + ex.Data["rownumbers"] };
                }
                else if (ErrorResource.ErrorValidatingData.Equals(ex.Message))
                {
                    return new StringResult() { Error = LocResources.GlobalResource.ErrorValidatingData + " on rows " + ex.Data["rownumbers"] };
                }
                else if (ErrorResource.ErrorFormattingCountryCode.Equals(ex.Message))
                {
                    return new StringResult() { Error = LocResources.GlobalResource.ErrorFormattingCountryCode + " on rows " + ex.Data["rownumbers"] };
                }
                else if (ErrorResource.MissingRequiredHeadersCSV.Equals(ex.Message))
                {
                    return new StringResult() { Error = LocResources.GlobalResource.MissingRequiredHeadersCSV };
                }

                return new StringResult() { Error = ErrorCodes.GetCustomErrorMessage(ex, LocResources.GlobalResource.Serv_Impl_CsvParser_ErParsing) };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CSVParsing));
                return new StringResult() { Error = ErrorCodes.GetCustomErrorMessage(ex, LocResources.GlobalResource.Serv_Impl_CsvParser_ErParsing) };
            }
        }
    }
}
