const sanitize = require('sanitize-html');
import { fromHtml, isNodeEmpty } from "../editor/roosterjs-react/lib";

export function sanitizeHTML(dirty)
{
  const options = {
    allowedTags: [ 'b', 'i', 'em', 'strong', 'a', 'p', 'img' ],
    allowedAttributes: {
      'a': [ 'href' ]
    },
  };

  return sanitize(dirty, options);
}

export function CheckHtmlEmpty(html) {
  if (html === null || html.length === 0) {
      return true;
  }

  const tempNode = fromHtml(`<div>${html}</div>`, document)[0];
  return isNodeEmpty(tempNode, true);
}

export function SetQuestionContentAnchorTarget(html) {
  const tempNode = fromHtml(`<div style="display:inline-block;">${html}</div>`, document)[0];
  const anchorTags = tempNode.querySelectorAll('a');
  anchorTags.forEach(element => {
    element.setAttribute("target", "_blank");
  });
  return tempNode.outerHTML;
}

export function SetQuestionContentTag(html) {
  const tempNode = fromHtml(`<div>${html}</div>`, document)[0];
  const anchorTags = tempNode.querySelectorAll('a');
  anchorTags.forEach(element => {
    element.setAttribute("target", "_blank");
  });
  return tempNode.outerHTML;
}

export const SanitizeHtmlOptions = {
  // remove height and line-height from inline style
  attributeCallbacks: { style: (value) => value.replace(/(height|line-height)\s*:.+?(;[\s]?|$)/g, "") }
};

export function removeHtmlTags(str) { 
  if ((str===null) || (str==='')) 
      return ''; 
  else
      str = str.toString(); 
        
  // Regular expression to identify HTML tags in the input string. Replacing the identified HTML tag with a null string. 
  return str.replace( /(<([^>]+)>)/ig, ''); 
}