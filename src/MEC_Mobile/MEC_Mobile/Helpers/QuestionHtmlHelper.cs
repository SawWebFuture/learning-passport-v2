// ***********************************************************************
// <copyright file="QuestionHtmlHelper.cs" 
//    company="Microsoft Corporation">
//    (c) © Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    /// <summary>
    /// Helper class to wrap the QuestionContent Html in a full HTML5 template
    /// </summary>
    public static class QuestionHtmlHelper
    {
        /// <summary>
        /// Defines the Html Wrapper string to impose styles and calculate body height of content
        /// </summary>
        public const string HtmlWrapperString = @"
<html>
<head>
    <meta charset = ""UTF-8"" >
    <meta name=""viewport"" id=""viewport"" content=""width=device-width,user-scalable=no"">
    <style text=""text/css"">         
        img {
            max-width: 100%;
            vertical-align: middle;
            margin: 8px 0;
        }  
    </style> 
</head>
<body style=""background-color: #00000000;"">    
        {0}    
</body>
</html>";

        /// <summary>
        /// Defines the XPath of the text container element in the option html string
        /// </summary>
        public const string OptionTextXPath = "//figcaption";

        /// <summary>
        /// Defines the XPath of the image container element in the option html string
        /// </summary>
        public const string ImageElementXPath = "//img";
    }
}
