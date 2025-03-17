// ***********************************************************************
// <copyright file="Job.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.Collections.Generic;
    using System.Globalization;
    using MEC_Mobile.LocResources;
    using SQLite;
    using SQLiteNetExtensions.Attributes;
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="Job" />
    /// </summary>
    public class Job
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Job"/> class.
        /// </summary>
        public Job()
        {
        }

        /// <summary>
        /// Gets or sets the _id
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        [Unique]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the CourseId
        /// </summary>
        [ForeignKey(typeof(Course))]
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the JobName
        /// </summary>
        public string JobName { get; set; }

        /// <summary>
        /// Gets or sets the JobDescription
        /// </summary>
        public string JobDescription { get; set; }

        /// <summary>
        /// Gets or sets the CompanyName
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the Location
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the Country
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        /// Gets or sets the State
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the City
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the ApplyUrl
        /// </summary>
        public string ApplyUrl { get; set; }

        /// <summary>
        /// Gets or sets the Salary
        /// </summary>
        public string Salary { get; set; }

        /// <summary>
        /// Gets or sets the Salary_Meta
        /// </summary>
        public string Salary_Meta { get; set; }

        /// <summary>
        /// Gets or sets the Type
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the Posted
        /// </summary>
        public string Posted { get; set; }

        /// <summary>
        /// Gets or sets the JobValid Upto
        /// </summary>
        public string JobValidUpto { get; set; }

        /// <summary>
        /// Gets or sets the Status
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the JobLink
        /// </summary>
        public string JobLink { get; set; }

        /// <summary>
        /// Gets or sets the LowEndAmount
        /// </summary>
        public string LowEndAmount { get; set; }

        /// <summary>
        /// Gets or sets the HighEndAmount
        /// </summary>
        public string HighEndAmount { get; set; }

        /// <summary>
        /// Gets or sets the Currency
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// Gets or sets the ApplyStatus
        /// </summary>
        public int ApplyStatus { get; set; }

        /// <summary>
        /// Gets or sets the SalaryType
        /// </summary>
        public string SalaryType { get; set; }

        /// <summary>
        /// Gets or sets the CompensationRangesResultList
        /// </summary>
        [Ignore]
        public List<CompensationRanges> CompensationRangesResultList { get; set; }

        /// <summary>
        /// Gets the SalaryInRs
        /// </summary>
        public string SalaryInRs
        {
            get
            {
                string salaryObj = "";
                string salaryAmount = "";
                if (!string.IsNullOrEmpty(this.LowEndAmount) && !string.IsNullOrEmpty(this.HighEndAmount))
                {

                    salaryAmount = (this.LowEndAmount.Equals(this.HighEndAmount)) ? this.LowEndAmount : this.LowEndAmount + "-" + this.HighEndAmount;

                }
                else
                {
                    if (!string.IsNullOrEmpty(this.LowEndAmount))
                    {
                        salaryAmount = this.LowEndAmount;
                    }
                    else if (!string.IsNullOrEmpty(this.HighEndAmount))
                    {
                        if (string.Equals(this.Salary, AppResource.SalaryUnavailable,
                            System.StringComparison.CurrentCultureIgnoreCase))
                            return this.Salary;
                        salaryAmount = this.HighEndAmount;
                    }
                }

                if (!string.IsNullOrEmpty(salaryAmount))
                {
                    CultureInfo india = new CultureInfo("hi-IN");
                    string rupeeSymbol = india.NumberFormat.CurrencySymbol;
                    salaryObj = string.Format(rupeeSymbol + " " + this.Salary);
                    salaryObj = string.Format(rupeeSymbol + " " + salaryAmount);
                }
                return salaryObj;
            }
        }

        /// <summary>
        /// Gets or sets the SalaryResult
        /// </summary>
        [OneToOne]
        public SalaryData SalaryResult { get; set; }

        /// <summary>
        /// Defines the <see cref="SalaryData" />
        /// </summary>
        public class SalaryData
        {
            /// <summary>
            /// Gets or sets the Min
            /// </summary>
            public string Min { get; set; }

            /// <summary>
            /// Gets or sets the Max
            /// </summary>
            public string Max { get; set; }

            /// <summary>
            /// Gets or sets the Currency
            /// </summary>
            public string Currency { get; set; }

            /// <summary>
            /// Gets or sets the Period
            /// </summary>
            public string Period { get; set; }
        }

        /// <summary>
        /// Gets or sets the JobCourses
        /// </summary>
        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<JobCourse> JobCourses { get; set; }

        /// <summary>
        /// The ToString
        /// </summary>
        /// <returns>The <see cref="string"/></returns>
        public
        override string ToString()
        {
            string result = "Job id value: " + this.Id +
                " title :" + this.JobName + "JobDescription :" + this.JobDescription + " organization_name :" + this.CompanyName + " city:" + this.Location + " country:" + this.Country +
                " salary:" + this.Salary + " type: " + this.Type + " jobPostDate: " + this.Posted;

            return result;
        }

        /// <summary>
        /// The Compare
        /// </summary>
        /// <param name="obj">The obj<see cref="Job"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool Compare(Job obj)
        {
            if ((this.ApplyUrl == obj.ApplyUrl) && (this.City == obj.City) && (this.CompanyName == obj.CompanyName) &&
                (this.Country == obj.Country) && (this.CourseId == obj.CourseId)
               && (this.Currency == obj.Currency) && (this.HighEndAmount == obj.HighEndAmount) && (this.Id == obj.Id)
               && (this.JobCourses == obj.JobCourses) && (this.JobDescription == obj.JobDescription) && (this.JobLink == obj.JobLink) &&
               (this.JobName == obj.JobName) && (this.JobValidUpto == obj.JobValidUpto) && (this.Location == obj.Location)
               && (this.LowEndAmount == obj.LowEndAmount) && (this.Posted == obj.Posted) && (this.Salary == obj.Salary)
                && (this.SalaryInRs == obj.SalaryInRs) && (this.SalaryResult == obj.SalaryResult) && (this.SalaryType == obj.SalaryType)
               && (this.Salary_Meta == obj.Salary_Meta) && (this.State == obj.State) && (this.Status == obj.Status) &&
               (this.Type == obj.Type))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// The Equals
        /// </summary>
        /// <param name="obj">The obj<see cref="object"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public override bool Equals(object obj)
        {
            Job jobObj = obj as Job;
            if (jobObj == null)
                return false;
            else
                return this.Id.Equals(jobObj.Id);
        }

        /// <summary>
        /// The GetHashCode
        /// </summary>
        /// <returns>The <see cref="int"/></returns>
        public override int GetHashCode()
        {
            return this.Id.GetHashCode();
        }
    }

    /// <summary>
    /// Defines the <see cref="JobsList" />
    /// </summary>
    public class JobsList
    {
        /// <summary>
        /// Defines the Jobs
        /// </summary>
        public List<Job> Jobs;
    }

    /// <summary>
    /// Defines the <see cref="JobGroup" />
    /// </summary>
    public class JobGroup : List<JobItem>
    {
        /// <summary>
        /// Gets or sets the job
        /// </summary>
        public Job job { get; set; }

        /// <summary>
        /// The Equals
        /// </summary>
        /// <param name="obj">The obj<see cref="object"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public override bool Equals(object obj)
        {
            JobGroup jobObj = obj as JobGroup;
            if (jobObj == null)
                return false;
            else
                return this.job.Id.Equals(jobObj.job.Id);
        }

        /// <summary>
        /// The GetHashCode
        /// </summary>
        /// <returns>The <see cref="int"/></returns>
        public override int GetHashCode()
        {
            return this.job.Id.GetHashCode();
        }
    }

    /// <summary>
    /// Defines the <see cref="JobItem" />
    /// </summary>
    public class JobItem
    {
        /// <summary>
        /// Gets or sets the jobDescription
        /// </summary>
        public string jobDescription { get; set; }

        /// <summary>
        /// Gets or sets the jobLink
        /// </summary>
        public string jobLink { get; set; }

        /// <summary>
        /// Gets or sets the jobDescriptionTextColor
        /// </summary>
        public Color jobDescriptionTextColor { get; set; }

        /// <summary>
        /// Gets or sets the jobDescriptionFontSize
        /// </summary>
        public double jobDescriptionFontSize { get; set; }

        /// <summary>
        /// Gets or sets the applyStatus
        /// </summary>
        public int applyStatus { get; set; }

        /// <summary>
        /// Gets or sets the jobData
        /// </summary>
        public Job jobData { get; set; }
    }
}
