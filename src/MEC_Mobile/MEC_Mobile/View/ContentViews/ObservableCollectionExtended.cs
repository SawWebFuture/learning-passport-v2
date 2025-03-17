// ***********************************************************************
// <copyright file="ObservableCollectionExtended.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Collections.Specialized;
    using System.ComponentModel;

    /// <summary>
    /// To Be used in cases where we want to directly assign a group of values into the observable collection
    /// and fire the OnPropertyChanged event after every thing is done. 
    /// ObservableCollection by default doesnot allow to insert group of elements
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ObservableCollectionExtended<T> : ObservableCollection<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ObservableCollectionExtended{T}"/> class.
        /// </summary>
        public ObservableCollectionExtended() : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservableCollectionExtended{T}"/> class.
        /// </summary>
        /// <param name="collection">The collection<see cref="IEnumerable{T}"/></param>
        public ObservableCollectionExtended(IEnumerable<T> collection) : base(collection)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservableCollectionExtended{T}"/> class.
        /// </summary>
        /// <param name="list">The list<see cref="List{T}"/></param>
        public ObservableCollectionExtended(List<T> list) : base(list)
        {
        }

        /// <summary>
        /// The AddRange
        /// </summary>
        /// <param name="range">The range<see cref="IEnumerable{T}"/></param>
        public void AddRange(IEnumerable<T> range)
        {
            foreach (T item in range)
            {
                this.Items.Add(item);
            }

            this.OnPropertyChanged(new PropertyChangedEventArgs("Count"));
            this.OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
            this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }

        /// <summary>
        /// The Reset
        /// </summary>
        /// <param name="range">The range<see cref="IEnumerable{T}"/></param>
        public void Reset(IEnumerable<T> range)
        {
            this.Items.Clear();

            this.AddRange(range);
        }
    }
}
