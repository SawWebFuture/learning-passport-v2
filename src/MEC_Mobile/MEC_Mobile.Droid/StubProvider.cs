// ***********************************************************************
// <copyright file="StubProvider.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid
{
    using Android.Content;

    [ContentProvider(
        new[] { "${applicationId}.fileprovider" },
        Name = "mec_mobile.droid.StubProvider",
        Exported = false,
        Syncable = true)]
    /// <summary>
    /// Defines the <see cref="StubProvider" />
    /// </summary>
    public class StubProvider : ContentProvider
    {
        /// <summary>
        /// The OnCreate
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        public override bool OnCreate()
        {
            return true;
        }

        /// <summary>
        /// The GetType
        /// </summary>
        /// <param name="uri">The uri<see cref="Android.Net.Uri"/></param>
        /// <returns>The <see cref="string"/></returns>
        public override string GetType(Android.Net.Uri uri)
        {
            return string.Empty;
        }

        /// <summary>
        /// The Query
        /// </summary>
        /// <param name="uri">The uri<see cref="Android.Net.Uri"/></param>
        /// <param name="projection">The projection<see cref="string[]"/></param>
        /// <param name="selection">The selection<see cref="string"/></param>
        /// <param name="selectionArgs">The selectionArgs<see cref="string[]"/></param>
        /// <param name="sortOrder">The sortOrder<see cref="string"/></param>
        /// <returns>The <see cref="Android.Database.ICursor"/></returns>
        public override Android.Database.ICursor Query(Android.Net.Uri uri, string[] projection, string selection, string[] selectionArgs, string sortOrder)
        {
            return null;
        }

        /// <summary>
        /// The Insert
        /// </summary>
        /// <param name="uri">The uri<see cref="Android.Net.Uri"/></param>
        /// <param name="values">The values<see cref="ContentValues"/></param>
        /// <returns>The <see cref="Android.Net.Uri"/></returns>
        public override Android.Net.Uri Insert(Android.Net.Uri uri, ContentValues values)
        {
            return null;
        }

        /// <summary>
        /// The Delete
        /// </summary>
        /// <param name="uri">The uri<see cref="Android.Net.Uri"/></param>
        /// <param name="selection">The selection<see cref="string"/></param>
        /// <param name="selectionArgs">The selectionArgs<see cref="string[]"/></param>
        /// <returns>The <see cref="int"/></returns>
        public override int Delete(Android.Net.Uri uri, string selection, string[] selectionArgs)
        {
            return 0;
        }

        /// <summary>
        /// The Update
        /// </summary>
        /// <param name="uri">The uri<see cref="Android.Net.Uri"/></param>
        /// <param name="values">The values<see cref="ContentValues"/></param>
        /// <param name="selection">The selection<see cref="string"/></param>
        /// <param name="selectionArgs">The selectionArgs<see cref="string[]"/></param>
        /// <returns>The <see cref="int"/></returns>
        public override int Update(Android.Net.Uri uri, ContentValues values, string selection, string[] selectionArgs)
        {
            return 0;
        }
    }
}
