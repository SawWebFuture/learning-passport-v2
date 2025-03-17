namespace shared
{
    public static class Constants
    {
        public static string ConfigurationName = "environment-configuration";

        public static string DefaultTargetContainerNamePrefix = "output-";

        public static class RateLimiting
        {
            /// <summary>
            /// The message when threshold is exceeded
            /// </summary>
            public static readonly string ThresholdExceededMessage = "API calls quota exceeded";
            /// <summary>
            /// The client type bucket when the client type is unknown
            /// </summary>
            public static readonly string UnknownClientType = "Unknown";
            /// <summary>
            /// The message details when threshold is exceeded
            /// </summary>
            public static readonly string ThresholdExceededDetails = "Quota exceeded. Maximum allowed: {0} per {1}. Please try again in {2} second(s).";
            /// <summary>
            /// Content type header value for application JSON
            /// </summary>
            public const string ApplicationJson = "application/json";
        }
    }
}
