// <copyright file="AssessmentsValidationHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Linq;
    using System.Net;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Newtonsoft.Json;

    /// <summary>
    /// Assessments Validation Helper.
    /// </summary>
    public class AssessmentsValidationHelper
    {
        /// <summary>
        /// Validates question.
        /// </summary>
        /// <param name="addUpdateQuestion">Question input.</param>
        public static void ValidateQuestion(AddUpdateQuestion addUpdateQuestion)
        {
            ValidateMandatoryQuestionAttributes(addUpdateQuestion);
         
            switch (addUpdateQuestion.Type)
            {
                case (int)QuestionType.SingleOptionCorrect:

                case (int)QuestionType.MultipleOptionsCorrect:

                    ValidateAdditionalInfoValue(addUpdateQuestion.AdditionalInfo, true);
                    break;

                case (int)QuestionType.FillBlank:

                    ValidateAdditionalInfoValue(addUpdateQuestion.AdditionalInfo, false);
                    int numBlanks = MecCsvParser.GetNumberOfBlanksQuestion(addUpdateQuestion.Content);
                    MecCsvParser.ValidateNumberBlanks(numBlanks, ErrorResource.ErrorBlankAbsentQuestion);
                    int blankId = 1;

                    if (addUpdateQuestion.AdditionalInfo.FillBlankInfo.Count != numBlanks)
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorBlankCountMatchCriterionCountMismatch);
                    }

                    foreach (var elem in addUpdateQuestion.AdditionalInfo.FillBlankInfo)
                    {
                        ValidateBlankIdentifier(elem.BlankId, blankId);

                        MecCsvParser.ValidateMatchCriterion(elem.MatchCriterion, ErrorResource.ErrorInvalidBlankMatchCriterion);

                        MecCsvParser.ValidateBlankType(elem.BlankType, ErrorResource.ErrorInvalidBlankType);
                        blankId++;
                    }

                    if (!string.IsNullOrWhiteSpace(addUpdateQuestion.AnswerOptions))
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorInvalidChoicesFillBlank);
                    }

                    ValidateFillBlankQuestionAnswers(numBlanks, addUpdateQuestion.Answer, addUpdateQuestion.AdditionalInfo);
                    break;

                case (int)QuestionType.TrueFalse:

                    ValidateAdditionalInfoValue(addUpdateQuestion.AdditionalInfo, true);
                    int numOptions = ValidateTrueFalseQuestionOptions(addUpdateQuestion);
                    ValidateTrueFalseQuestionAnswer(addUpdateQuestion.Answer, numOptions);
                    break;

                default:
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorInvalidQuestionType);
            }

            ValidateAnswerExplanations(addUpdateQuestion);
        }

        /// <summary>
        /// Validates additional information value of a question.
        /// </summary>
        /// <param name="additionalInfo">Additional information of a question.</param>
        /// <param name="isExpectedNull">True, if expected value is null, false otherwise.</param>
        public static void ValidateAdditionalInfoValue(AdditionalInfo additionalInfo, bool isExpectedNull)
        {
            if (isExpectedNull && additionalInfo != null)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorAdditionalInfoNonNullValue);
            }
            else if (!isExpectedNull && additionalInfo == null)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorAdditionalInfoNullValue);
            }
        }

        /// <summary>
        /// Validate answer of true-false type question
        /// </summary>
        /// <param name="answer">Answer to the question</param>
        /// <param name="numOptions">Number of options</param>
        public static void ValidateTrueFalseQuestionAnswer(string answer, int numOptions)
        {
            TrueFalseQuestionCorrectAnswers answerjson = null;
            try
            {
                answerjson = JsonConvert.DeserializeObject<TrueFalseQuestionCorrectAnswers>(answer);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorAnswerDeserialization,
                    innerException: ex);
            }

            if (answerjson == null || string.IsNullOrWhiteSpace(answerjson.CorrectAnswers))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorAnswerMissing);
            }

            if (numOptions == 0)
            {
                MecCsvParser.ValidateTrueFalseAnswerValueChoicesAbsent(answerjson.CorrectAnswers, ErrorResource.ErrorInvalidAnswerQuestion);
            }            
        }

        /// <summary>
        /// Validates options to true false type of question.
        /// </summary>
        /// <param name="addUpdateQuestion">Options to true false type question</param>
        public static int ValidateTrueFalseQuestionOptions(AddUpdateQuestion addUpdateQuestion)
        {
            int numOptions = 0;
            QuestionAnswersOptions answerOptions = null;
            if (!string.IsNullOrWhiteSpace(addUpdateQuestion.AnswerOptions))
            {
                try
                {
                    answerOptions = JsonConvert.DeserializeObject<QuestionAnswersOptions>(addUpdateQuestion.AnswerOptions);                   
                }
                catch (Exception ex)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorQuestionOptionsDeserialization, 
                        innerException: ex);
                }

                if (answerOptions != null && answerOptions.AnswersOptions.Any())
                {
                    foreach (var option in answerOptions.AnswersOptions)
                    {
                        if (string.IsNullOrWhiteSpace(option))
                        {
                            throw new HttpException(
                                httpStatus: HttpStatusCode.BadRequest,
                                code: ErrorCode.InvalidRequest.ToString(),
                                message: ErrorResource.ErrorInvalidAnswerOptions);
                        }
                    }

                    numOptions = answerOptions.AnswersOptions.Count;
                }
            }

            return numOptions;
        }

        /// <summary>
        /// Validates fill blank question answers
        /// </summary>
        /// <param name="numBlanks">Number of blanks in question</param>
        /// <param name="answersjson">Answers json</param>
        /// <param name="additionalInfo">Additional Information</param>
        public static void ValidateFillBlankQuestionAnswers(int numBlanks, string answersjson, AdditionalInfo additionalInfo)
        {
            FillBlankQuestionCorrectAnswers answers = null;
            try
            {
                answers = JsonConvert.DeserializeObject<FillBlankQuestionCorrectAnswers>(answersjson);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorAnswerDeserialization,
                    innerException: ex);
            }

            if (answers == null || answers.CorrectAnswers == null || !answers.CorrectAnswers.Any())
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorAnswerMissing);
            }
            else if (answers.CorrectAnswers.Count != numBlanks)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorBlankCountAnswerCountMismatch);
            }

            int blankId = 1;
            foreach (var elem in answers.CorrectAnswers)
            {
                ValidateBlankIdentifier(elem.BlankId, blankId);

                if (elem.Answers == null || !elem.Answers.Any())
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorAnswerMissing);
                }

                if (additionalInfo.FillBlankInfo[blankId - 1].MatchCriterion == (int)MatchCriterion.ExactMatch)
                {
                    if (elem.Answers.Count != 1)
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorMultipleAnswersNotSupportedExactMatch);
                    }
                }

                foreach (var possibleAnswer in elem.Answers)
                {
                    if (string.IsNullOrWhiteSpace(possibleAnswer))
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorFillBlankPossibleAnswer);
                    }
                }

                blankId++;
            }
        }

        /// <summary>
        /// Validates blank identifier.
        /// </summary>
        /// <param name="actualBlankId">Actual blank identifier</param>
        /// <param name="expectedBlankId">Expected blank identifier</param>
        public static void ValidateBlankIdentifier(int actualBlankId, int expectedBlankId)
        {
            if (actualBlankId != expectedBlankId)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorInvalidBlankIdentifier);
            }
        }

        /// <summary>
        /// Validates mandatory attributes of the question.
        /// </summary>
        /// <param name="addUpdateQuestion">The question.</param>
        public static void ValidateMandatoryQuestionAttributes(AddUpdateQuestion addUpdateQuestion)
        {
            if (string.IsNullOrWhiteSpace(addUpdateQuestion.Content) || string.IsNullOrWhiteSpace(addUpdateQuestion.Answer))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorMandatoryQuestionAttributesMissing);
            }
        }

        /// <summary>
        /// Validates answer explanations of the question.
        /// </summary>
        /// <param name="addUpdateQuestion">The question.</param>
        public static void ValidateAnswerExplanations(AddUpdateQuestion addUpdateQuestion)
        {
            switch (addUpdateQuestion.Type)
            {
                case (int)QuestionType.SingleOptionCorrect:

                case (int)QuestionType.MultipleOptionsCorrect:
                   
                    if (!string.IsNullOrWhiteSpace(addUpdateQuestion.Comments))
                    {
                        QuestionAnswersOptions answerOptions;
                        try
                        {
                            answerOptions = JsonConvert.DeserializeObject<QuestionAnswersOptions>(addUpdateQuestion.AnswerOptions);
                        }
                        catch (Exception ex)
                        {
                            throw new HttpException(
                                httpStatus: HttpStatusCode.BadRequest,
                                code: ErrorCode.InvalidRequest.ToString(),
                                message: ErrorResource.ErrorQuestionOptionsDeserialization,
                                innerException: ex);
                        }

                        MultiChoiceAnswerExplanations answerExplanations;
                        try
                        {
                            answerExplanations = JsonConvert.DeserializeObject<MultiChoiceAnswerExplanations>(addUpdateQuestion.Comments);
                        }
                        catch (Exception ex)
                        {
                            throw new HttpException(
                                httpStatus: HttpStatusCode.BadRequest,
                                code: ErrorCode.InvalidRequest.ToString(),
                                message: ErrorResource.ErrorQuestionAnswerExplanationDeserialization,
                                innerException: ex);
                        }

                        if (answerExplanations != null && answerExplanations.AnswerExplanations != null && answerExplanations.AnswerExplanations.Any())
                        {
                            if (answerOptions != null && answerOptions.AnswersOptions.Any())
                            {
                                int answerOptionCount = answerOptions.AnswersOptions.Count;

                                if (answerOptionCount < answerExplanations.AnswerExplanations.Count)
                                {
                                    throw new HttpException(
                                        httpStatus: HttpStatusCode.BadRequest,
                                        code: ErrorCode.InvalidRequest.ToString(),
                                        message: ErrorResource.ErrorAnswersExplanations);
                                }
                            }
                        }                       
                    }
                  
                    break;

                case (int)QuestionType.TrueFalse:

                    if (!string.IsNullOrWhiteSpace(addUpdateQuestion.Comments))
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: ErrorResource.ErrorTrueFalseAnswerExplanationNotSupported);
                    }

                    break;

                case (int)QuestionType.FillBlank:

                    int numBlanks = MecCsvParser.GetNumberOfBlanksQuestion(addUpdateQuestion.Content);

                    if (string.IsNullOrWhiteSpace(addUpdateQuestion.Comments))
                    {
                        FillBlankAnswerExplanations fillBlankAnswerExplanations;
                        try
                        {
                            fillBlankAnswerExplanations = JsonConvert.DeserializeObject<FillBlankAnswerExplanations>(addUpdateQuestion.Comments);
                        }
                        catch (Exception ex)
                        {
                            throw new HttpException(
                                httpStatus: HttpStatusCode.BadRequest,
                                code: ErrorCode.InvalidRequest.ToString(),
                                message: ErrorResource.ErrorQuestionAnswerExplanationDeserialization, 
                                innerException: ex);
                        }

                        if (fillBlankAnswerExplanations != null && fillBlankAnswerExplanations.AnswerExplanations != null && fillBlankAnswerExplanations.AnswerExplanations.Any() && numBlanks < fillBlankAnswerExplanations.AnswerExplanations.Count())
                        {
                            throw new HttpException(
                                httpStatus: HttpStatusCode.BadRequest,
                                code: ErrorCode.InvalidRequest.ToString(),
                                message: ErrorResource.ErrorAnswersExplanations);
                        }
                    }
                   
                    break;

                default:
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: ErrorResource.ErrorInvalidQuestionType);
            }
        }
    }
}
