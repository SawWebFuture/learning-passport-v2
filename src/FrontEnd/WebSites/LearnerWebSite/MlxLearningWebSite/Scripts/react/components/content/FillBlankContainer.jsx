import React from 'react';

class FillBlankContainer extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
     
    }
  }


  render() {
    const {question, index, blankLength, hasBlanks, groupname} = this.props;
    return (
      // &zwnj; ensures that the cursor is available outside the non content editable element
      (index < blankLength && hasBlanks ? (<>&zwnj;
      <span
           dangerouslySetInnerHTML={{
             __html: question}}>
          </span>
          <span className='fillBlankOuterDiv' contentEditable='false' id={`blankFieldSpan${groupname}${index + 1}`} readOnly='readOnly' suppressContentEditableWarning={true}> 
             <span contentEditable='false' className='fillBlankInnerDiv' readOnly='readOnly' suppressContentEditableWarning={true}>
               {this.props.translate('BlankFieldNumber', { 0: index + 1 })}
             </span>
           </span>&zwnj;</>
      ) : (
        question !== "" && 
        <span
           dangerouslySetInnerHTML={{
             __html: question}}>
          </span>
      )
    )
  )}
}

export default FillBlankContainer;