export default function (url: any): string {
    var webpUrl = "";
    if (url) {
        let tokenStartIndex = url.indexOf('?');
        var extensionIndex = url.lastIndexOf('.');
        var webpExtension = "_webp.webp";
        webpUrl = url.substring(0, extensionIndex) + webpExtension;

        if (tokenStartIndex !== -1) {
            webpUrl += url.substring(tokenStartIndex);
        }
    }
    return webpUrl;
}