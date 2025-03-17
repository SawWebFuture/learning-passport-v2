// ***********************************************************************
// <copyright file="QuestionsCSVMap.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.FrontEnd.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using CsvHelper.Configuration;
    using Quartz.Util;

    /// <summary>
    /// Test CSV
    /// </summary>
    public sealed class QuestionsCSVMap : ClassMap<QuestionsCSVData>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QuestionsCSVMap"/> class.
        /// </summary>
        public QuestionsCSVMap()
        {
            Map(m => m.SerialNumber).Name("Serial number", "SerialNumber");
            Map(m => m.QuestionText).Name("Question Text", "QuestionText");
            Map(m => m.Choice1).Name("Choice 1", "Choice1");
            Map(m => m.Choice2).Name("Choice 2", "Choice2");
            Map(m => m.Choice3).Name("Choice 3", "Choice3");
            Map(m => m.Choice4).Name("Choice 4", "Choice4");
            Map(m => m.Choice5).Name("Choice 5", "Choice5").Optional();
            Map(m => m.Choice6).Name("Choice 6", "Choice6").Optional();
            Map(m => m.CorrectAnswer).Name("CorrectAnswer", "Correct Answer");
            Map(m => m.AnswerExplanation).Name("AnswerExplanation", "Answer Explanation").Optional();
            Map(m => m.PartialMarkingEnabled).Name("PartialMarkingEnabled", "Partial Marking Enabled").Optional();
            Map(m => m.TotalMarks).Name("TotalMarks", "Total Marks").Optional();
        }
    }
}