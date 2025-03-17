// Logs error by calling a csharp method from java script.
function LogError(error)
{
    // Trying to open a dummy url on webview and this will detected in webview Navigating event to log errors.
	window.location.assign("https://sangamdummypage.html/?methodName=LogPDFError&Error="+ error);
}