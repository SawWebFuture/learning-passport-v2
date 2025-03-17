export function SetLangInHtml(code: string): void {
    document.getElementsByTagName('html')[0].setAttribute('lang', code);
}