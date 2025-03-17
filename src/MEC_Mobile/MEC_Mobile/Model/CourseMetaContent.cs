using System;
using System.Collections.Generic;
using System.Text;

namespace MEC_Mobile.Model
{
    public class CourseMetaContent : BaseModel
    {
        /// <summary>Gets or sets the name of the course.</summary>
        /// <value>The name of the course.</value>
        public string CourseName { get; set; }

        /// <summary>Gets or sets the course description.</summary>
        /// <value>The course description.</value>
        public string CourseDescription { get; set; }

        /// <summary>Gets or sets the product identifier.</summary>
        /// <value>The product identifier.</value>
        public long ProductId { get; set; }

        /// <summary>Gets or sets the course items.</summary>
        /// <value>The course items.</value>
        public string[] CourseItems { get; set; }

        /// <summary>Gets or sets a value indicating whether course is registered.</summary>
        /// <value>
        ///   <c>true</c> if this instance is registered; otherwise, <c>false</c>.</value>
        public bool IsRegistered { get; set; }

        /// <summary>The course image</summary>
        private string _courseImage;

        /// <summary>Gets or sets the course image.</summary>
        /// <value>The course image.</value>
        public string CourseImage
        {
            get
            {
                if (string.IsNullOrEmpty(_courseImage))
                {
                    return Helpers.IconConstantsHelper.FallbackIcon;
                }
                return _courseImage;
            }
            set
            {
                _courseImage = value;
                RaisePropertyChanged("CourseImage");
            }
        }

    }
}
