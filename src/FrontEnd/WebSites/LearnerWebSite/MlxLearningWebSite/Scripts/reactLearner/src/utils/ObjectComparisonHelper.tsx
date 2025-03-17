export const ObjectComparisonHelper = (obj1: object | undefined, obj2: object | undefined): boolean => {
  if(obj1 === null && obj2 === null) {
    return true;
  } else if(obj1 !== null) {
    for (const p of Object.keys(obj1!)) {
      if (obj1!.hasOwnProperty(p) !== obj2!.hasOwnProperty(p)) {
        return false;
      }
      switch (typeof (obj1![p])) {
        case 'object':
          if (!ObjectComparisonHelper(obj1![p], obj2![p])) {
            return false;
          }
          break;
        case 'function':
          if (typeof (obj2![p]) === 'undefined' || (p !== 'compare' && obj1![p].toString() !== obj2![p].toString())) {
            return false;
          }
          break;
        default:
          if (obj1![p] !== obj2![p]) {
            // if(obj2![p] === '') {
            //   return true;
            // }
            return false;
          }
      }
    }
    for (const q of Object.keys(obj2!)) {
      if (typeof (obj1![q]) === 'undefined') {
        return false;
      }
    }
    return true;
  } else {
    return false;
  }
};