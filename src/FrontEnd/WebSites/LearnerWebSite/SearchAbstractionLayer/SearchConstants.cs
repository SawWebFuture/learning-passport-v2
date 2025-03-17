// ***********************************************************************
// <copyright file="SearchConstants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SeAL
{
    using System;
    using System.IO;
    using System.Web;

    /// <summary>
    /// Search constants file
    /// </summary>
    public static class SearchConstants
    {
        #region Search Analyzer names

        /// <summary>
        /// Name of the custom NGram analyzer used for creating NGrams when indexing and searching
        /// </summary>
        public const string NGramAnalyzerName = "NGramAnalyzer";

        /// <summary>
        /// Name of the custom Phonetic analyzer having phonetic token filters
        /// </summary>
        public const string PhoneticAnalyzerName = "PhoneticAnalyzer";

        /// <summary>
        /// Name of the predefined Hindi text analyzer in Azure Cognitive Search
        /// </summary>
        public const string HindiAnalyzerName = "hi.microsoft";

        /// <summary>
        /// Name of the predefined Arabic text analyzer in Azure Cognitive Search
        /// </summary>
        public const string ArabicAnalyzerName = "ar.microsoft";
        #endregion

        #region Hit Highlighting constants

        /// <summary>
        /// The opening tag used for highlighting hits in search results
        /// </summary>
        public const string HighlightPreTag = "<strong>";

        /// <summary>
        /// The closing tag used for highlighting hits in search results
        /// </summary>
        public const string HighlightPostTag = "</strong>";
        #endregion

        #region Lucene constants

        /// <summary>
        /// Lucene syntax for boosting search term by a factor of 2
        /// </summary>
        public const string LuceneTermBoostingFactor2Operator = "^2";

        /// <summary>
        /// Lucene syntax for enabling fuzzy search with a default edit distance of 2
        /// </summary>
        public const string LuceneFuzzySearchOperator = "~";

        /// <summary>
        /// Lucene syntax for mandating search term in a document using and operator
        /// </summary>
        public const string LucenePrefixAndOperator = "+";
        #endregion

        #region Synonym Map constants

        /// <summary>
        /// Name of the default synonym map used by the search service
        /// </summary>
        public const string SynonymMapsName = "mct-ckb-defaultsynonymmap";

        /// <summary>
        /// Path of the synonym maps file to be used by the search service
        /// </summary>
        public static readonly string SynonymMapsPath = Path.Combine("Content", "defaultSynonymMap.txt");
        #endregion
    }
}
