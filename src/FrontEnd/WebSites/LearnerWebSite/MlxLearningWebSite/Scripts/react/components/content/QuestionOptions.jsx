import React from 'react';
import DOMPurify from 'dompurify';
import Alert from "react-s-alert";
import { TextField, IconButton, TooltipHost, DirectionalHint, Checkbox } from "@fluentui/react";
import { AppConfig, MultiChoiceQuestionTypeId, TrueOrFalseQuestionTypeId } from '../utilities/constants.jsx';

const ControlOptionStyles = {
  root: {
    color: '#fff',
    opacity: 0.9
  },
  rootHovered: {
    color: '#fff',
    opacity: 0.9
  }
};

class Option extends React.Component {
  fileInputRef = React.createRef();
  constructor(props) {
    super(props);
    this.state = {
      showExplanation: props.optionObject.showExplanation
    }

    this.UpdateAnswerIndex = this.UpdateAnswerIndex.bind(this);
    this.RemoveOption = this.RemoveOption.bind(this);
    this._OnSelectFile = this._OnSelectFile.bind(this);
    this.getErrorMessage = this.getErrorMessage.bind(this);
  }

  handleOptionTitleChange(event, value) {
    const { isValid } = this.props.question.AnswerOptions[this.props.optionkey];
    this.props.question.AnswerOptions[this.props.optionkey].text = value;
    !isValid && this._CheckOptionContentValid(this.props.optionkey);
    this.props.self.setState({
      disablesavebutton: false
    })
  }

  handleAnswerExplanation(event){
    this.props.optionObject.answerExplanations = event.target.value;

    this.setState({
      showExplanation: true
    });

    this.props.self.setState({
      disablesavebutton: false
    });
  }

  UpdateAnswerIndex(event, optionkey) {
    if (event.charCode === 32) {
      event.target.checked = true;
    }
    if (event.target.checked) {
      if(this.props.question.QuestionTypeId === TrueOrFalseQuestionTypeId){
        this.props.setCorrectAnswers($('#quizoption' + this.props.groupname + optionkey).val(), this.props.question);
      } else {
        this.props.question.AnswerIndex = parseInt(optionkey) + 1
      }
      $(".lblmarkcorrectanswer" + (this.props.groupname)).addClass('hide');
      this.props.self.setState({
        questions: this.props.self.state.questions,
        disablesavebutton: false
      });
    }
  }

  AddExplanation(e) {
    if(!this.state.showExplanation){
      this.setState({showExplanation : true});
     } else {
      this.setState({showExplanation : false});
     }  
  }


  getErrorMessage() {
    const { placeholder, translate } = this.props;
    return translate('CEPleaseEnterValidOption', { 0: placeholder });
  }

  _CheckOptionContentValid(optionIndex) {
    const { imgUrl, text } = this.props.question.AnswerOptions[optionIndex];
    this.props.question.AnswerOptions[optionIndex].isValid = imgUrl ? true : text !== "" ? true : false;
  }

  RemoveOption(evt, optionkey) {
    const { AnswerOptions: options } = this.props.question;
    options.splice(optionkey, 1);

    if (optionkey === (this.props.question.AnswerIndex - 1)) {
      this.props.question.AnswerIndex = -1;
    }
    else if (this.props.question.AnswerIndex != -1 && optionkey < (this.props.question.AnswerIndex - 1)) {
      this.props.question.AnswerIndex = this.props.question.AnswerIndex - 1;
    }

    if (options.length == 0) {
      $(".lblmarkcorrectanswer" + (this.props.groupname)).addClass('hide');
    }
    this.props.self.setState({
      questions: this.props.self.state.questions,
      disablesavebutton: false
    })

  }

  addImageToOption(event) {
    this.fileInputRef.current && this.fileInputRef.current.click();
  }

  _OnSelectFile(event, optionKey) {
    event.preventDefault();
    if (event.target.files && event.target.files.length) {
      const selectedPicSize = event.target.files[0].size / 1000;
      const selectedPicType = event.target.files[0].type;
      const validIndex = AppConfig.acceptedQuizImageTypes.findIndex((type) => {
        return type.includes(selectedPicType);
      });
      const validType = validIndex === -1 ? false : true;
      if (selectedPicSize >= AppConfig.maxSize) {
        Alert.error(this.props.translate('ErrorQuestionImageFileSizeExceeded'));
      } else if (!validType) {
        Alert.error(this.props.translate('ErrorUnsupportedQuestionImageFileExtension'));
      } else {
        this.props.question.AnswerOptions[optionKey].imgUrl = URL.createObjectURL(event.target.files[0]);
        this.props.question.AnswerOptions[optionKey].file = event.target.files[0];
        this.props.question.AnswerOptions[optionKey].imgFileName = event.target.files[0].name;
        this._CheckOptionContentValid(optionKey);
        this.props.self.setState({
          questions: this.props.self.state.questions,
          disablesavebutton: false
        });
      }
      event.target.value = null;
    }
  }

  removeImageFromOption(event, optionKey) {
    this.props.question.AnswerOptions[optionKey].imgUrl = null;
    this.props.question.AnswerOptions[optionKey].file = null;
    this.props.question.AnswerOptions[optionKey].imgFileName = null;
    this.props.self.setState({
      questions: this.props.self.state.questions,
      disablesavebutton: false
    });
  }

  isOptionChecked = (question, optionkey) => {
    if(question.QuestionTypeId === 1) {
      const optionIndex = (question.Answer.correctAnswers || []).findIndex(element => element === (optionkey + 1));
      return optionIndex != -1;
    }
  }

  render() {
    const { placeholder, groupname, optionObject, iscorrectoption, optionkey, question, translate, isMultiOptionEnabled, disableExplanationBtn, questionType } = this.props;
    const showExplanation = (this.state.showExplanation || optionObject.showExplanation) && !disableExplanationBtn;
    const showMultiOption =  (this.props.question.QuestionTypeId === MultiChoiceQuestionTypeId);
    const isTrueFalseQuestion = questionType === TrueOrFalseQuestionTypeId || question.QuestionTypeId === TrueOrFalseQuestionTypeId;
    const isoptionChecked = (!isTrueFalseQuestion) ? (question.AnswerIndex === (parseInt(optionkey) + 1)): (question.Answer.correctAnswers === optionObject.text);
  
    return (
      <div className="option-container">
        {iscorrectoption &&
          <React.Fragment>
            {(showMultiOption && !isTrueFalseQuestion) ? 
            <Checkbox
              onChange={(e, checked) => this.props.updateOptionCheck(checked)}
              checked={this.isOptionChecked(question, optionkey)}
              name={`quizoption` + groupname}
            /> :
            <div className="radio-button-column" onKeyPress={((e) => this.props.SelectOnClick(e, this.props.optionkey))}>
              <input tabIndex="0" aria-checked={isoptionChecked} checked={isoptionChecked} id={`quizoption` + groupname + optionkey} onClick={((e) => this.props.SelectOnClick(e, this.props.optionkey))} type="radio" name={`quizoption` + groupname} value={DOMPurify.sanitize(optionObject.text)} />
              <label title={translate('Home_CEditor_MarkAsCorrect', { 0: placeholder })} htmlFor={`quizoption` + groupname + optionkey} className="ms-radioBox"></label>
            </div>
          }
            <div className="content-column">
              <div className="content-row">
                <TextField
                  ariaLabel={placeholder}
                  validateOnLoad={false}
                  className="quizoptiontext"
                  onChange={this.handleOptionTitleChange.bind(this)}
                  value={DOMPurify.sanitize(optionObject.text)}
                  placeholder={placeholder} 
                  disabled={isTrueFalseQuestion}/>
                {!isTrueFalseQuestion && <IconButton onClick={((e) => this.AddExplanation(e, optionkey))} iconProps={{ iconName: 'CommentAdd' }} disabled={disableExplanationBtn} title={translate('AddExplanationToolTip')} ariaLabel={translate('AddExplanation', { 0: placeholder })} />}         
                {!optionObject.imgUrl && !isTrueFalseQuestion &&
                  <TooltipHost
                    content={translate('CEAddImage')}
                    calloutProps={{ gapSpace: 0 }}
                    directionalHint={DirectionalHint.bottomAutoEdge}
                  >
                    <IconButton onClick={((e) => this.addImageToOption(e))} iconProps={{ iconName: 'Photo2' }} ariaLabel={translate('CEInsertImageForOption', { 0: placeholder })} />
                  </TooltipHost>
                }
                {!isTrueFalseQuestion && <IconButton onClick={((e) => this.RemoveOption(e, optionkey))} iconProps={{ iconName: 'Delete' }} title={`${translate('Remove')} ${placeholder}`} ariaLabel={`${translate('Remove')} ${placeholder}`} />}
              </div>
              {showExplanation && !isTrueFalseQuestion &&
                  <TextField 
                    placeholder={translate('AddExplanation')} 
                    multiline="true" 
                    className="expStyle"
                    id={`answerExp`+ groupname + optionkey}
                    onChange={this.handleAnswerExplanation.bind(this)}
                    value={DOMPurify.sanitize(optionObject.answerExplanations)}
                  />
              }
              {!optionObject.isValid &&
                <label role="alert" className="label-alert-red">{this.getErrorMessage()}</label>
              }
              {optionObject.imgUrl && !isTrueFalseQuestion &&
                <div className="image-row">
                  <div className="option-image-container">
                    <img className="option-img" src={DOMPurify.sanitize(optionObject.imgUrl)} alt={translate('ImageFor', { 0: placeholder })} />
                    <div className="control-group">
                      <IconButton styles={ControlOptionStyles} onClick={((e) => this.addImageToOption(e))} title={translate('CEReplaceImageForOption', { 0: placeholder })} iconProps={{ iconName: 'Edit' }} ariaLabel={translate('CEReplaceImageForOption', { 0: placeholder })} />
                      <IconButton styles={ControlOptionStyles} onClick={((e) => this.removeImageFromOption(e, optionkey))} title={translate('CERemoveImageForOption', { 0: placeholder })} iconProps={{ iconName: 'Delete' }} ariaLabel={translate('CERemoveImageForOption', { 0: placeholder })} />
                    </div>
                  </div>
                </div>
              }
              <input
                className="option-img-input"
                ref={this.fileInputRef}
                accept={AppConfig.acceptedQuizImageExts}
                type="file"
                onChange={((event) => this._OnSelectFile(event, optionkey))}
              />
            </div>
          </React.Fragment>
        }
        {!iscorrectoption &&
          <React.Fragment>
            {(showMultiOption && !isTrueFalseQuestion) ?
            <Checkbox
              onChange={(e, checked) => this.props.updateOptionCheck(checked)}
              checked={this.isOptionChecked(question, optionkey)}
              name={`quizoption` + groupname}
           /> :
            <div className="radio-button-column" onKeyPress={((e) => this.props.SelectOnClick(e, this.props.optionkey))}>
              <input tabIndex="0" aria-checked={isoptionChecked} checked={isoptionChecked} id={`quizoption` + groupname + optionkey} onClick={((e) => this.props.SelectOnClick(e, this.props.optionkey))} type="radio" name={`quizoption` + groupname} value={optionObject.text} />
              <label title={translate('Home_CEditor_MarkAsCorrect', { 0: placeholder })} htmlFor={`quizoption` + groupname + optionkey} className="ms-radioBox"></label>
            </div>
              }
            <div className="content-column">
              <div className="content-row">
                <TextField
                 componentRef={(r) => this.lastAddedOptionRef = r}
                  ariaLabel={placeholder}
                  validateOnLoad={false}
                  className="quizoptiontext"
                  onChange={this.handleOptionTitleChange.bind(this)}
                  value={DOMPurify.sanitize(optionObject.text)}
                  placeholder={placeholder} 
                  disabled={isTrueFalseQuestion}/>
                {!isTrueFalseQuestion && <IconButton onClick={((e) => this.AddExplanation(e, optionkey))} iconProps={{ iconName: 'CommentAdd' }} disabled={disableExplanationBtn} title={translate('AddExplanationToolTip')} ariaLabel={translate('AddExplanation', { 0: placeholder })} />}
                {!optionObject.imgUrl && !isTrueFalseQuestion &&
                  <TooltipHost
                    content={translate('CEAddImage')}
                    calloutProps={{ gapSpace: 0 }}
                    directionalHint={DirectionalHint.bottomAutoEdge}
                  >
                    <IconButton onClick={((e) => this.addImageToOption(e))} iconProps={{ iconName: 'Photo2' }} ariaLabel={translate('CEInsertImageForOption', { 0: placeholder })} />
                  </TooltipHost>
                }
                {!isTrueFalseQuestion && <IconButton onClick={((e) => this.RemoveOption(e, optionkey))} iconProps={{ iconName: 'Delete' }} title={`${translate('Remove')} ${placeholder}`} ariaLabel={`${translate('Remove')} ${placeholder}`} />}
              </div>
              {showExplanation && !isTrueFalseQuestion &&
                  <TextField 
                    placeholder={translate('AddExplanation')} 
                    multiline="true" 
                    className="expStyle"
                    id={`answerExp`+ groupname + optionkey}
                    onChange={this.handleAnswerExplanation.bind(this)}
                    value={DOMPurify.sanitize(optionObject.answerExplanations)}
                  />
              }
              {!optionObject.isValid &&
                <label role="alert" className="label-alert-red">{this.getErrorMessage()}</label>
              }
              {optionObject.imgUrl && !isTrueFalseQuestion &&
                <div className="image-row">
                  <div className="option-image-container">
                    <img className="option-img" src={DOMPurify.sanitize(optionObject.imgUrl)} alt={translate('ImageFor', { 0: placeholder})} />
                    <div className="control-group">
                      <IconButton styles={ControlOptionStyles} onClick={((e) => this.addImageToOption(e))} title={translate('CEReplaceImageForOption', { 0: placeholder })} iconProps={{ iconName: 'Edit' }} ariaLabel={translate('CEReplaceImageForOption', { 0: placeholder })} />
                      <IconButton styles={ControlOptionStyles} onClick={((e) => this.removeImageFromOption(e, optionkey))} title={translate('CERemoveImageForOption', { 0: placeholder })} iconProps={{ iconName: 'Delete' }} ariaLabel={translate('CERemoveImageForOption', { 0: placeholder })} />
                    </div>
                  </div>
                </div>
              }
              <input
                className="option-img-input"
                ref={this.fileInputRef}
                accept={AppConfig.acceptedQuizImageExts}
                type="file"
                onChange={((event) => this._OnSelectFile(event, optionkey))}
              />
            </div>
          </React.Fragment>
        }
      </div>
    )
  }
}

export default Option;