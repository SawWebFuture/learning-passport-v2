// ***********************************************************************
// <copyright file="CKBSearchIndex.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SeAL.Models
{
    using Microsoft.Azure.Search;

    /// <summary>
    /// Model object representing the search index schema for the content knowledge base
    /// </summary>
    public class CKBSearchIndex
    {
        /// <summary>
        /// Gets or sets the course item id field
        /// </summary>
        [IsFilterable]
        [System.ComponentModel.DataAnnotations.Key]
        public string CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the lesson id field
        /// </summary>
        [IsFilterable]
        public int LessonId { get; set; }

        /// <summary>
        /// Gets or sets the course id field
        /// </summary>
        [IsFilterable]
        public string CourseId { get; set; }

        /// <summary>
        /// Gets or sets the category id field
        /// </summary>
        [IsFilterable]
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the lesson thumbnail url
        /// </summary>
        public string LessonThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets the course icon file url
        /// </summary>
        public string CourseThumbnailUrl { get; set; }

        /// <summary>
        /// Gets or sets the lesson content download url
        /// </summary>
        [IsRetrievable(false)]
        public string LessonDownloadUrl { get; set; }

        #region Default standard lucene analyzed fields

        /// <summary>
        /// Gets or sets the lesson title field
        /// </summary>
        [IsSearchable]
        [SynonymMaps(SearchConstants.SynonymMapsName)]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the lesson filetype field
        /// </summary>
        /// TODO: Since FileType here consists of a small set of fixed values, a separate synonym map can be created for filetypes
        [IsSearchable]
        [IsFilterable]
        [SynonymMaps(SearchConstants.SynonymMapsName)]
        public string FileType { get; set; }

        /// <summary>
        /// Gets or sets the lesson tags field
        /// </summary>
        [IsSearchable]
        [IsFilterable]
        [SynonymMaps(SearchConstants.SynonymMapsName)]
        public string[] Tags { get; set; }

        /// <summary>
        /// Gets or sets the course name field
        /// </summary>
        [IsSearchable]
        [SynonymMaps(SearchConstants.SynonymMapsName)]
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the course description field
        /// </summary>
        [IsSearchable]
        [SynonymMaps(SearchConstants.SynonymMapsName)]
        public string CourseDescription { get; set; }

        /// <summary>
        /// Gets or sets the category name field
        /// </summary>
        [IsSearchable]
        [IsFacetable]
        [SynonymMaps(SearchConstants.SynonymMapsName)]
        public string CategoryName { get; set; }
        #endregion

        #region Front side NGram token filter analyzed fields for prefix search

        /// <summary>
        /// Gets or sets the lesson title field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.NGramAnalyzerName)]
        public string TitleNGram { get; set; }

        /// <summary>
        /// Gets or sets the lesson tags field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.NGramAnalyzerName)]
        public string[] TagsNGram { get; set; }

        /// <summary>
        /// Gets or sets the course name field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.NGramAnalyzerName)]
        public string CourseNameNGram { get; set; }

        /// <summary>
        /// Gets or sets the course description field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.NGramAnalyzerName)]
        public string CourseDescriptionNGram { get; set; }

        /// <summary>
        /// Gets or sets the category name field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.NGramAnalyzerName)]
        public string CategoryNameNGram { get; set; }
        #endregion

        #region Phonetic analyzed fields

        /// <summary>
        /// Gets or sets the lesson title field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.PhoneticAnalyzerName)]
        public string TitlePhonetic { get; set; }

        /// <summary>
        /// Gets or sets the lesson filetype field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.PhoneticAnalyzerName)]
        public string FileTypePhonetic { get; set; }

        /// <summary>
        /// Gets or sets the lesson tags field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.PhoneticAnalyzerName)]
        public string[] TagsPhonetic { get; set; }

        /// <summary>
        /// Gets or sets the course name field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.PhoneticAnalyzerName)]
        public string CourseNamePhonetic { get; set; }

        /// <summary>
        /// Gets or sets the course description field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.PhoneticAnalyzerName)]
        public string CourseDescriptionPhonetic { get; set; }

        /// <summary>
        /// Gets or sets the category name field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.PhoneticAnalyzerName)]
        public string CategoryNamePhonetic { get; set; }
        #endregion

        #region Hindi analyzed fields translated using cognitive services

        /// <summary>
        /// Gets or sets the lesson title field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.HindiAnalyzerName)]
        public string TitleHindi { get; set; }

        /// <summary>
        /// Gets or sets the lesson tags field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.HindiAnalyzerName)]
        public string[] TagsHindi { get; set; }

        /// <summary>
        /// Gets or sets the course name field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.HindiAnalyzerName)]
        public string CourseNameHindi { get; set; }

        /// <summary>
        /// Gets or sets the course description field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.HindiAnalyzerName)]
        public string CourseDescriptionHindi { get; set; }

        /// <summary>
        /// Gets or sets the category name field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.HindiAnalyzerName)]
        public string CategoryNameHindi { get; set; }
        #endregion

        #region Arabic analyzed fields translated using cognitive services

        /// <summary>
        /// Gets or sets the lesson title field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.ArabicAnalyzerName)]
        public string TitleArabic { get; set; }

        /// <summary>
        /// Gets or sets the lesson tags field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.ArabicAnalyzerName)]
        public string[] TagsArabic { get; set; }

        /// <summary>
        /// Gets or sets the course name field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.ArabicAnalyzerName)]
        public string CourseNameArabic { get; set; }

        /// <summary>
        /// Gets or sets the course description field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.ArabicAnalyzerName)]
        public string CourseDescriptionArabic { get; set; }

        /// <summary>
        /// Gets or sets the category name field
        /// </summary>
        [IsSearchable]
        [IsRetrievable(false)]
        [Analyzer(SearchConstants.ArabicAnalyzerName)]
        public string CategoryNameArabic { get; set; }
        #endregion
    }
}
