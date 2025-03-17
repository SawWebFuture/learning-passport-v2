export const GetCookieLang = (): string => {
  const name = '_culture';
  let cookie = document.cookie;
  let result = '';
  cookie = document.cookie;
  const culture: string[] = cookie.split(';').filter(item => item.indexOf(name) > -1);
  if (culture[0]) {
    result = culture[0].split('=')[1];
    return result;
  }
  return result;
};