// ***********************************************************************
// <copyright file="ServiceHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;
    using AuthIdentity = Microsoft.Learning.Mlx.Models.AuthenticationIdentity;

    /// <summary>
    /// Class ServiceHelper.
    /// </summary>
    public class ServiceHelper
    {
        /// <summary>
        /// Validates CSV while importing users.
        /// </summary>
        /// <param name="question">The parser object.</param>
        /// <param name="learnerQuesAnsInputDict">The question answer input dictionary.</param>
        /// <returns>String Result.</returns>
        public static LearnerAnswers ValidatePopulateLearnerAnswerSubmission(DataAccess.Entities.Question question, IDictionary<int, Tuple<string, FillBlankQuestionUserAnswers>> learnerQuesAnsInputDict)
        {
            Answers answer;
            FillBlankQuestionCorrectAnswers fillBlankAnswers;
            TrueFalseQuestionCorrectAnswers trueFalseAnswer;
            string correctAnswerMultipleChoice;
            LearnerAnswers quesAns = new LearnerAnswers
            {
                QuestionId = question.QuestionId
            };
            switch (question.QuestionTypeId)
            {
                case (int)QuestionType.SingleOptionCorrect:
                case (int)QuestionType.MultipleOptionsCorrect:

                    answer = JsonConvert.DeserializeObject<Answers>(question.Answer);
                    quesAns.Answer = learnerQuesAnsInputDict[question.QuestionId].Item1;
                    quesAns.FillBlankAnswers = null;
                    if (question.QuestionTypeId == (int)QuestionType.SingleOptionCorrect)
                    {
                        correctAnswerMultipleChoice = answer.CorrectAnswers.FirstOrDefault();
                    }
                    else
                    {
                        answer.CorrectAnswers.Sort();
                        correctAnswerMultipleChoice = string.Join(Constants.QuestionsDelimeter, answer.CorrectAnswers);
                        //// Sort user's answers received from the UI
                        if (!string.IsNullOrWhiteSpace(quesAns.Answer))
                        {
                            List<string> userAnswersList = quesAns.Answer.Split(Constants.QuestionsDelimeter).ToList();
                            userAnswersList.Sort();
                            quesAns.Answer = string.Join(Constants.QuestionsDelimeter, userAnswersList);
                        }
                    }

                    quesAns.IsCorrect = string.Equals(correctAnswerMultipleChoice, quesAns.Answer, StringComparison.OrdinalIgnoreCase);
                    break;

                case (int)QuestionType.FillBlank:

                    fillBlankAnswers = JsonConvert.DeserializeObject<FillBlankQuestionCorrectAnswers>(question.Answer);
                    quesAns.FillBlankAnswers = learnerQuesAnsInputDict[question.QuestionId].Item2;
                    quesAns.Answer = null;

                    Dictionary<int, string> userFillBankAnswersDict = new Dictionary<int, string>();
                    Dictionary<int, int> blankMatchCriterionDict = new Dictionary<int, int>();
                    AdditionalInfo addInfo = JsonConvert.DeserializeObject<AdditionalInfo>(question.AdditionalInfo);
                    foreach (var blank in addInfo.FillBlankInfo)
                    {
                        blankMatchCriterionDict.Add(blank.BlankId, blank.MatchCriterion);
                    }

                    if (quesAns.FillBlankAnswers != null)
                    {
                        foreach (var blankUserAnswer in quesAns.FillBlankAnswers.FillBlankUserAnswers)
                        {
                            userFillBankAnswersDict.Add(blankUserAnswer.BlankId, blankUserAnswer.Answer);
                        }
                    }

                    quesAns.IsCorrect = true;
                    foreach (var blankCorrectAnswer in fillBlankAnswers.CorrectAnswers)
                    {
                        //// If the blank is not attemoted by the user at all, mark the question as incorrectly attempted by the user
                        if (!userFillBankAnswersDict.ContainsKey(blankCorrectAnswer.BlankId))
                        {
                            quesAns.IsCorrect = false;
                            break;
                        }

                        int matchCriterion = blankMatchCriterionDict[blankCorrectAnswer.BlankId];
                        string userAnswerForBlank = userFillBankAnswersDict[blankCorrectAnswer.BlankId];

                        //// If the blank has empty string mark the question as incorrectly attempted for the user
                        if (string.IsNullOrWhiteSpace(userAnswerForBlank))
                        {
                            quesAns.IsCorrect = false;
                            break;
                        }

                        List<string> correctAnswerForBlank = blankCorrectAnswer.Answers;
                        if (matchCriterion == (int)MatchCriterion.ExactMatch)
                        {
                            if (!correctAnswerForBlank.Contains(userAnswerForBlank))
                            {
                                quesAns.IsCorrect = false;
                                break;
                            }
                        }
                        else if (matchCriterion == (int)MatchCriterion.Contains)
                        {
                            if (correctAnswerForBlank.Where(x => x.Contains(userAnswerForBlank, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault() == null)
                            {
                                quesAns.IsCorrect = false;
                                break;
                            }
                        }
                    }

                    break;

                case (int)QuestionType.TrueFalse:

                    trueFalseAnswer = JsonConvert.DeserializeObject<TrueFalseQuestionCorrectAnswers>(question.Answer);
                    quesAns.Answer = learnerQuesAnsInputDict[question.QuestionId].Item1;
                    string correctAnswer = trueFalseAnswer.CorrectAnswers;
                    quesAns.IsCorrect = false;
                    if (string.Equals(quesAns.Answer, correctAnswer, StringComparison.InvariantCultureIgnoreCase))
                    {
                        quesAns.IsCorrect = true;
                    }

                    break;

                default:

                    throw new SangamException(string.Format(ErrorResource.ErrorInvalidQuestionTypeAnswerSubmission), ErrorResourceCode.ErrorQuestionTypeNotSupported, HttpStatusCode.BadRequest, Severity.Ordinary);
            }

            quesAns.CorrectAnswer = string.Empty;
            return quesAns;
        }

        /// <summary>
        /// Validates CSV while importing users.
        /// </summary>
        /// <param name="csvParser">The parser object.</param>
        /// <param name="idpType">The identity provider.</param>
        /// <returns>String Result.</returns>
        public static async Task<StringResult> ValidateImportedUsersAsync(MecCsvParser csvParser, AuthIdentity idpType)
        {
            string[] validationColumns = idpType switch
            {
                AuthIdentity.Email => new string[] { Constants.Contact },
                AuthIdentity.Phone => new string[] { Constants.Phone, Constants.Country },
                AuthIdentity.AzureAD => new string[] { Constants.Email },

                // Offline uses phone number for authentication
                AuthIdentity.Offline => new string[] { Constants.Username, Constants.Password },
                _ => new string[] { },
            };

            StringResult messageToClient;
            bool valid;
            (valid, messageToClient) = await csvParser.ValidateCsvRowwiseAsync(validationColumns);
            if (!valid && messageToClient.Error == null)
            {
                messageToClient.Error = LocResources.GlobalResource.Serv_Impl_EditCourse_ErHeader;
            }

            return messageToClient;
        }

        /// <summary>
        /// Validates all values in the identity provider column of CSV.
        /// </summary>
        /// <param name="csvParser">The parser object.</param>
        /// <param name="idpType">The identity provider.</param>
        /// <param name="userManagerService">User manager service for validation.</param>
        /// <returns>String Result.</returns>
        public static async Task<ValidateIdentityImportUsers> ValidateIdentityImportUsersAsync(MecCsvParser csvParser, AuthIdentity idpType, IManageUserService userManagerService)
        {
            string faultyIdpId = null;
            int faultyRowNumber = 0;
            StringResult messageToClient = new StringResult();
            bool isValidIdp = false;
            ValidateIdentityImportUsers result = new ValidateIdentityImportUsers();
            if (idpType == AuthIdentity.Email || idpType == AuthIdentity.AzureAD)
            {
                if (csvParser.IsValidContact(MecCsvParser.ValidateEmailFormat, out faultyIdpId, out faultyRowNumber))
                {
                    isValidIdp = true;
                }
                else
                {
                    faultyRowNumber += 2;
                    messageToClient.Error = LocResources.GlobalResource.Serv_Impl_OrgService_ErInvalidEmail1 + " \"" + faultyIdpId + "\" " + LocResources.GlobalResource.Serv_Impl_OrgService_ErInvalidEmail2 + faultyRowNumber;
                }
            }
            else if (idpType == AuthIdentity.Phone)
            {
                if (csvParser.IsValidContact(MecCsvParser.ValidatePhoneFormat, out faultyIdpId, out faultyRowNumber))
                {
                    isValidIdp = true;
                }
                else
                {
                    faultyRowNumber += 2;
                    messageToClient.Error = LocResources.GlobalResource.Serv_Impl_OrgService_ErInvalidPhoneNumber + " \"" + faultyIdpId + "\" " + LocResources.GlobalResource.Serv_Impl_OrgService_ErInvalidEmail2 + faultyRowNumber;
                }
            }
            else if (idpType == AuthIdentity.Offline)
            {
                (bool validOfflineIdentity, faultyIdpId, faultyRowNumber) = await csvParser.IsValidOfflineIdentityAsync(userManagerService.ValidateUserDetailsAsync);                
                if (validOfflineIdentity == true)
                {
                    isValidIdp = true;
                }
                else
                {
                    faultyRowNumber += 2;
                    messageToClient.Error = LocResources.GlobalResource.Serv_Impl_Offline_ErrInvalidOfflineId + " \"" + faultyIdpId + "\" " + LocResources.GlobalResource.Serv_Impl_OrgService_ErInvalidEmail2 + faultyRowNumber;
                }
            }
            else
            {
            }

            result.IsValidIdp = isValidIdp;
            result.MessageToClient = messageToClient;
            return result;
        }

        /// <summary>
        /// Get unique ID name
        /// </summary>
        /// <returns>Unique ID name</returns>
        public static string GetUniqueIdName()
        {
            AuthIdentity authenticationIdentity = (AuthIdentity)Enum.ToObject(typeof(AuthIdentity), ConfigHelper.IdpSelection);

            switch (authenticationIdentity)
            {
                case AuthIdentity.Email:
                    return LocResources.GenericResource.SocialUniqueID;

                case AuthIdentity.AzureAD:
                    return LocResources.GenericResource.AzureADUniqueID;

                case AuthIdentity.Phone:
                    return LocResources.GenericResource.PhoneUniqueID;

                case AuthIdentity.Offline:
                    return LocResources.GenericResource.OfflineUniqueId;

                default:
                    throw new SangamException(ErrorResource.ErrorIdentityNotConfigured, ErrorResourceCode.ErrorIdentityNotConfigured, HttpStatusCode.PreconditionFailed, Severity.Critical);
            }
        }

        /// <summary>
        /// Validates the identity format.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="userContact">The user contact.</param>
        public static void ValidateIdentityFormat(ILogger logger, string userContact)
        {
            AuthIdentity idpType = (AuthIdentity)Enum.ToObject(typeof(AuthIdentity), ConfigHelper.IdpSelection);
            
            bool isValidFormat = idpType switch
            {
                AuthIdentity.Email => MecCsvParser.ValidateEmailFormat(logger, userContact),
                AuthIdentity.AzureAD => MecCsvParser.ValidateEmailFormat(logger, userContact),
                AuthIdentity.Phone => MecCsvParser.ValidatePhoneFormat(logger, userContact),
                AuthIdentity.Offline => MecCsvParser.ValidateOfflineId(userContact),
                _ => throw new SangamException(ErrorResource.ErrorIdentityNotConfigured, ErrorResourceCode.ErrorIdentityNotConfigured, HttpStatusCode.PreconditionFailed, Severity.Critical),
            };

            if (!isValidFormat)
            {
                var idpTypeName = LocResources.GlobalResource.ResourceManager.GetString("AuthenticationIdentityType_" + (int)idpType);
                throw new SangamException(string.Format(LocResources.GlobalResource.InvalidIdentityFormat, idpTypeName, CultureInfo.InvariantCulture), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.PreconditionFailed, Severity.Critical);
            }
        }

        /// <summary>
        /// Generate the next page Link for a paginated list of items.
        /// </summary>
        /// <param name="totalItemCount">Total item count.</param>
        /// <param name="skip">Total rows to be skipped.</param>
        /// <param name="pageSize">Page size.</param>
        /// <param name="searchTerm">Search token.</param>
        /// <returns>Generated next page link.</returns>
        public static string GetNextPageLink(int totalItemCount, int skip, int pageSize, string searchTerm = null)
        {
            string nextPageLink = null;
            if (skip + pageSize < totalItemCount)
            {
                nextPageLink = "?skip=" + (skip + pageSize) + "&pageSize=" + pageSize;
            }

            if (!string.IsNullOrWhiteSpace(nextPageLink) && !string.IsNullOrWhiteSpace(searchTerm))
            {
                nextPageLink = string.Concat(nextPageLink, "&searchTerm=", searchTerm);
            }

            return nextPageLink;
        }
    }
}
