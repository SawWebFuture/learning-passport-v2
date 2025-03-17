// <copyright file="CourseProfile.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Mapping
{
    using AutoMapper;

    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class for mapping between Course Database Entities and DTOs
    /// </summary>
    public class CourseProfile : Profile
    {
        /// <summary>
        /// Constructor for Mapping profile
        /// </summary>
        /// <seealso cref="CourseProfile" />
        public CourseProfile()
        {
            CreateMap<DataAccess.Entities.Course, CourseDTO>()
                .ReverseMap()
                .ForPath(s => s.CourseItems, opt => opt.Ignore())
                .ForPath(s => s.CourseStatus, opt => opt.Ignore());

            CreateMap<DataAccess.Entities.CourseItems, CourseItemsDTO>()
                .ReverseMap();

            CreateMap<DataAccess.Entities.CourseStatus, CourseStatusDTO>()
                .ReverseMap();

            CreateMap<DataAccess.Entities.spGetRegisteredCoursesV2_Result, RegisteredCourse>()
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.offerId))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.offerName))
                .ForMember(dest => dest.LocalizedCategoryNames, opt => opt.MapFrom(src => src.localizedOfferNames));

            CreateMap<DataAccess.Entities.spListRegisteredLearningPathCourses_Result, LearningPathCourseWrapper>();
        }
    }
}
