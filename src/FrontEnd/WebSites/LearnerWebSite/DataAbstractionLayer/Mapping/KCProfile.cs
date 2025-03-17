// <copyright file="KCProfile.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Mapping
{
    using AutoMapper;
    using Microsoft.Learning.Mlx;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class for mapping between KC Database Entities and DTOs
    /// </summary>
    public class KCProfile : Profile
    {
        /// <summary>
        /// Constructor for KC Mapping profile
        /// </summary>
        /// <seealso cref="CourseProfile" />
        public KCProfile()
        {
            CreateMap<DataAccess.Entities.KC, KCDTO>();
            CreateMap<DataAccess.Entities.KCQuestion, KCQuestionDTO>();
            CreateMap<DataAccess.Entities.Question, QuestionDTO>();
        }
    }
}
