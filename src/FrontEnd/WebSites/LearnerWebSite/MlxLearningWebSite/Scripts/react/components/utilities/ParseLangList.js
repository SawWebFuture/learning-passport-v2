export default function(langList) {
  const codes = Object.keys(langList);
  return codes.reduce((acc, curr, index) => {
    acc.push({
      key: curr,
      text: langList[curr].name
    })
    return acc;
  }, [])
}