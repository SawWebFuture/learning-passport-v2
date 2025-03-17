export default function (questionContent: string, switchOrder: boolean = false): string {
    const htmlQuestion = new DOMParser().parseFromString(
      questionContent,
      'text/html'
    );
    const imgsNode = htmlQuestion.getElementsByTagName('img');
    for (let index = 0; index < imgsNode.length; index++) {
      const imgParentElement = imgsNode[index].parentElement;
      const imgSource = imgsNode[index].getAttribute('src');
      const imgName = imgsNode[index].getAttribute('alt');
      const lastDot = imgName ? imgName.lastIndexOf('.') : -1;
      let webpSource = '';
      if (imgSource!.includes('_webp.webp') && lastDot !== -1) {
        const lastUnderscore = imgSource!.lastIndexOf('_');
        const newSource =
          imgSource!.substring(0, lastUnderscore) +
          '_compressed' +
          imgName!.substring(lastDot);
        imgsNode[index].setAttribute('src', newSource);
      } else if (
        !imgSource!.includes('_webp.webp') &&
        !imgSource!.includes('_compressed') &&
        lastDot === -1
      ) {
        const newLastDot = imgSource!.lastIndexOf('.');
        const tokenStartIndex = imgSource!.indexOf('?');
        const newSource =
          imgSource!.substring(0, newLastDot) +
          '_compressed' +
          imgSource!.substring(newLastDot);
        webpSource = imgSource!.substring(0, newLastDot) + '_webp.webp';
        
        if (tokenStartIndex != -1) {
          webpSource +=  imgSource!.substring(tokenStartIndex);
        }
        imgsNode[index].setAttribute('src', newSource);
      }
      const pictureNode = document.createElement('picture');
      const sourceNode = document.createElement('source');
      sourceNode.setAttribute('srcSet', webpSource !== '' ? webpSource : imgSource!);
      sourceNode.setAttribute('type', 'image/webp');
      pictureNode.appendChild(sourceNode);
      pictureNode.appendChild(imgsNode[index]);
      imgParentElement!.appendChild(pictureNode);
      if (switchOrder) {
          const previousEleSibling = pictureNode!.previousElementSibling;
          imgParentElement!.insertBefore(pictureNode!, previousEleSibling);
      }
    }
    const newQuestionContent = new XMLSerializer().serializeToString(
      htmlQuestion
    );

    return newQuestionContent;
}