// ***********************************************************************
// <copyright file="QnAConstants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// QnA Constants
    /// </summary>
    public class QnAConstants
    {
        /// <summary>
        /// The prompt.
        /// </summary>
        public const string Prompt = "<|im_start|>system\nYou are an AI assistant that helps people find information.\n<|im_end|>\n<|im_start|>user\n{0}\n\nGive 2 MCQ questions in JSON Format {{\"questions\": [{{\"question\": \"\", \"answer\": \"\", \"distractors\": [\"\"] }}]}} for the above content ensuring that answer is always the second option.\n<|im_end|>\n<|im_start|>assistant";

        /// <summary>
        /// The temperature.
        /// </summary>
        public const float Temperature = 0.7f;

        /// <summary>
        /// The top_p
        /// </summary>
        public const float TopP = 0.95f;

        /// <summary>
        /// The frequency_penalty.
        /// </summary>
        public const int FrequencyPenalty = 0;

        /// <summary>
        /// The presence_penalty.
        /// </summary>
        public const int PresencePenalty = 0;

        /// <summary>
        /// The max_tokens.
        /// </summary>
        public const int MaxTokens = 4000;
    }
}