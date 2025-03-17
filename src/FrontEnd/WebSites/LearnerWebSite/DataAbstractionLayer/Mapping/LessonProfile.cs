// <copyright file="LessonProfile.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Mapping
{
    using AutoMapper;    
    using Microsoft.Learning.Mlx.Models;

    using Lesson = Microsoft.Learning.Mlx.DataAccess.Entities.Lesson;

    /// <summary>
    /// Class for mapping between Database Entities and DTOs
    /// </summary>
    public class LessonProfile : Profile
    {
        /// <summary>
        /// Constructor for Lesson Mapping profile
        /// </summary>
        /// <seealso cref="LessonProfile" />
        public LessonProfile()
        {
            CreateMap<Lesson, LessonDTO>();
        }
    }
}
