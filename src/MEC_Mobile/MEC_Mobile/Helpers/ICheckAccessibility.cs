namespace MEC_Mobile.Helpers
{
    /// <summary>
    /// Interface for Checking Accessibility
    /// </summary>
    public interface ICheckAccessibility
    {
        /// <summary>
        /// Determines whether [is accessibility enabled].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is accessibility enabled]; otherwise, <c>false</c>.
        /// </returns>
        bool IsAccessibilityEnabled();
    }
}