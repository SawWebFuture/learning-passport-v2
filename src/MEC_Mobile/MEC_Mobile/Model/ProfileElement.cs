// ***********************************************************************
// <copyright file="ProfileElement.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using MEC_Mobile.LocResources;
    using SQLite;

    /// <summary>
    /// User Profile model class
    /// </summary>
    public class ProfileElement : BaseModel
    {
        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        [PrimaryKey, AutoIncrement, Column("_id")]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        [Unique]
        public string Key { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        private string _value;

        /// <summary>
        /// Gets or sets the Value
        /// </summary>
        public string Value
        {
            get => this._value;
            set
            {
                this._value = value;
                this.RaisePropertyChanged("Value");
            }
        }

        /// <summary>
        /// Gets or sets Editable.
        /// </summary>
        private bool _editable = true;

        /// <summary>
        /// Gets or sets a value indicating whether Editable
        /// </summary>
        public bool Editable
        {
            get => this._editable;
            set
            {
                this._editable = value;
                this.RaisePropertyChanged("Editable");
            }
        }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        public int MappingId { get; set; }

        /// <summary>
        /// Gets or sets the DisplayOrder
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="ProfileElement"/> is mandatory.
        /// </summary>
        public bool Mandatory { get; set; }

        /// <summary>
        /// Gets the optional label.
        /// </summary>
        public string OptionalLabel => string.Format("({0})", AppResource.Optional);
    }
}
