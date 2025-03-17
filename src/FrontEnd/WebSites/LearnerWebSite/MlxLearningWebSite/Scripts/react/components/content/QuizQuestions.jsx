import React from 'react';
import DOMPurify from 'dompurify';
import { Label, TextField, IconButton, getId, DefaultButton, Dropdown, Icon } from "@fluentui/react";
import Option from '../content/QuestionOptions.jsx';
import FillBlanks from '../content/FillBlanks.jsx';
import { TextEditor } from "../common/TextEditor.jsx";
import { uploadImage } from "../utilities/imageUploader.jsx";
import { dropDownStyles, deleteIconStyles } from "../utilities/quizhelper";
import { MultiChoiceQuestionTypeId, SingleChoiceQuestionTypeId, FillInTheBlanksQuestionTypeId, TrueOrFalseQuestionTypeId, ExactAnswer, ContainsAnswer } from "../utilities/constants";
import ConfirmDialog from "../common/ConfirmDialog";
import FillBlankContainer  from '../content/FillBlankContainer.jsx';
import ReactDOMServer from "react-dom/server";
import { removeHtmlTags } from "../utilities/HtmlHelper.jsx";

class Question extends React.Component {
  constructor(props) {
    super(props)
    this.state = {
      refreshcontent: false,
      questionEmpty: false,
      showDialog: false,
      toggle: false,
      isMultiOptionEnabled: this.props.question ? (this.props.question.QuestionTypeId === MultiChoiceQuestionTypeId ? true : false) : false,
      selectedItem: SingleChoiceQuestionTypeId,
      showExplanation: this.props.updateExplanationBtnStatus,
      matchCriterion: [{
         text: props.translate("ExactAnswers"), key: ExactAnswer
      }, {
          text: props.translate("ContainsAnswer"), key: ContainsAnswer
      }],
      blankFieldNumber: this.props.question.blankValues.length,
      additionalInfo: [],
      currentContent: this.props.question.QuestionTypeId === 3 ? this.props.question.QuestionContent: "",
      previousContent: ""
    }
    this.addoptionclick = this.addoptionclick.bind(this);
    this.DeleteQuestion = this.DeleteQuestion.bind(this);
    this.SelectOnClick = this.SelectOnClick.bind(this);
    this.updateBlankFieldCount = this.updateBlankFieldCount.bind(this);
    this.handleQuestionTitleChange = this.handleQuestionTitleChange.bind(this);
    this.handleQuestionTypeChange = this.handleQuestionTypeChange.bind(this);
  }

  DeleteQuestion() {
    var questions = this.props.self.state.questions;
    questions.splice((this.props.questionindex - 1), 1);
    this.props.self.setState({
      questions: questions,
      disablesavebutton: false
    })
  }

  addoptionclick() {
    this.props.question.AnswerOptions.push({ text: "", imgUrl: null, file: null, isValid: true, imgFileName: null, answerExplanations: "", showExplanation: false, answers: "" });
    this.setState(
      {
        refreshcontent: true
      },
      ()=>{
        // focusing the last added option input
        this.OptionRef.lastAddedOptionRef.focus()
      }
    );
    this.props.self.setState({
      disablesavebutton: false
    });
  }

  SelectOnClick(e, optionkey) {
    if (e.type === 'click' || e.type === 'keypress') {
      this.OptionRef.UpdateAnswerIndex(e, optionkey);
    }
  }

  updateBlankFieldCount(content, deletedContent){
    this.setState((prevState, props) => ({
      blankFieldCount: prevState.blankFieldCount + 1
    }));
  
    if(content != undefined && content != "" && !this.props.question.blankValues.includes(content)) {
      this.props.question.blankValues.push(content);
      $('#lblAddBlankField').addClass('hide');
    }
    this.props.question.answerBlanks.push({ text: "", imgUrl: null, file: null, isValid: true, imgFileName: null, answerExplanations: [], showExplanation: false, matchCriterion : 1, answerBlanks: [] });
  }


setBlankFieldCount = () => {
  this.setState((prevState, props) => ({
    blankFieldNumber: prevState.blankFieldNumber + 1
  }))
}

decreaseBlankFieldCount = () => {
  this.setState((prevState, props) => ({
    blankFieldNumber: prevState.blankFieldNumber - 1
  }))
}

  handleQuestionTitleChange(value, isblankValue) {    
      this.props.question.QuestionContent = value;
      if(this.props.question.blankValues.length === 0){
        $('#lblAddBlankField').removeClass('hide');
      }
  }

  setQuestionEmptystate(value) {
    this.setState({ questionEmpty: value });
  }

  handleToggle = () => {
    const { toggle } = this.state;
    this.setState({ isMultiOptionEnabled: toggle, showDialog: false });
    this.props.updateQuestionType(toggle, this.props.questionindex);
  }

  showConfirmationDialog = (e, checked) => {
    e.preventDefault();
    this.setState({ showDialog: true, toggle: checked });
  }

  handleQuestionTypeChange = (e, option) => {
    this.setState({ selectedItem: option.key });
    this.setState({ isMultiOptionEnabled: option.key === MultiChoiceQuestionTypeId, showDialog: false });
    this.props.updateQuestionType(option.key, this.props.questionindex);
  }

  showDeletedBlankFieldError() {
    $("#blankDeleteLabel" + this.props.questionindex).removeClass('hide');
  }

  showPastedBlankFieldError() {
    $("#blankPastedLabel" + this.props.questionindex).removeClass('hide');
  }

  dismissConfirmDialog = () => {
    this.setState({ showDialog: false });
  }

  isSelectedOption = (question, index) => {
    if (question.QuestionTypeId === MultiChoiceQuestionTypeId) {
      const optionIndex = (question.Answer.correctAnswers || []).findIndex(element => element === (index + 1));
      return optionIndex != -1;
    }
    return (index + 1) == question.AnswerIndex ? true : false
  }

 childClick = (e) => {
   e.stopPropagation();
 }

 setEditorContent = () => {
  const editorText = $('.QuestionsContaniner').find('.lean-rooster')[this.props.questionindex - 1].innerText.replace('\n', '');
  this.setState({currentContent:editorText})
}


  replacedString = (blankValues, currentContent) => {  
    for(var blank=0; blank < blankValues.length; blank++){
      if(currentContent === "") {
        currentContent = this.props.question.QuestionContent;
      }
      currentContent = removeHtmlTags(currentContent).toString().replace(blankValues[blank], '|');
    }
    if(this.props.answerBlanks.length > blankValues.length){
      this.props.question.blankValues.splice(blankValues.length - 1, 1);
    }
    return currentContent;
  }

  updateDeletedContent = (content) => {
    this.props.question.blankValues.push(content);
  }

  render() {
    const { placeholder, questionindex, question, self, translate, updateOptionCheck, questionTypes, answerBlanks  } = this.props;
    const { questionEmpty, isMultiOptionEnabled, showDialog, selectedItem } = this.state;
    const questionContent = getId("editor");
    const answerTypeValue = question.answerBlanks;
    const questionType = question.QuestionTypeId != "" ? question.QuestionTypeId : selectedItem;
    const addOptionVisible = selectedItem !== FillInTheBlanksQuestionTypeId && 
                                question.QuestionTypeId !== FillInTheBlanksQuestionTypeId &&
                                selectedItem !== TrueOrFalseQuestionTypeId && 
                                question.QuestionTypeId !== TrueOrFalseQuestionTypeId;
    const fillBlankContent = (question.QuestionTypeId === 3 || selectedItem === 3) ? this.replacedString(this.props.question.blankValues, this.state.currentContent): "";
    const hasBlanks = fillBlankContent.includes('|');
    const htmlContent = ReactDOMServer.renderToString(
                        fillBlankContent.split('|').map((question, index) =>{
                            return <FillBlankContainer question={question} index={index} translate={this.props.translate}  blankLength={fillBlankContent.split('|').length - 1} hasBlanks = {hasBlanks} groupname={questionindex}/>       
                        })
                      );
    
    return (
      <div className="QuestionsContaniner" onClick={(e) => this.childClick(e)}>
         <div className="QuestionTypeContainer">
          <Label htmlFor={questionContent} className="question-label">{`${translate('CEQuestionLabel')} ${questionindex}`}</Label>
              {question.Id === -1 && <Dropdown
                ariaLabel="Question Type"
                label={translate("QuestionTypeDropDownLabel")}
                inlineLabel
                multiple
                selectedKey={question.QuestionTypeId} 
                onChange={this.handleQuestionTypeChange}
                title={translate("QuestionTypeTitle")}
                options={questionTypes} 
                className="question-type-dropdown"
                styles={dropDownStyles}
              />}
            <IconButton className="icon-top-right deleteIcon" iconProps={{ iconName: 'Delete'}} styles={deleteIconStyles}  title={translate('Home_CEditor_DeleteQs')} ariaLabel="Delete Question" onClick={((e) => this.DeleteQuestion())} />
            <ConfirmDialog
              confirmDialogProp={!showDialog}
              title={translate('QuestionToggleInfo')}
              dismissDialog={this.dismissConfirmDialog}
              saveDialog={this.handleToggle}
              primaryActionText={translate('OKLabel')}
            />
        </div>    
        <div className="QuestionContentContainer">   
          <label aria-label="Remove the blanks by deleting through bin icon" id={`blankDeleteLabel` + questionindex} className="ms-fontColor-red hide deleteError"><Icon iconName='info'/> {translate('DeleteBlankNotification')} <Icon iconName='delete' /></label>
          <label aria-label="To add a new blank, add via 'Add a blank Field' button" id={`blankPastedLabel` + questionindex} className="ms-fontColor-red hide deleteError"><Icon iconName='info'/> {translate('PasteBlankNotification')}</label>
          <TextEditor
            uploadImageManager={(file) => uploadImage(file, translate)}
            ariaLabel={`question ${questionindex}`}
            htmlContent={question.QuestionTypeId !== 3 ? DOMPurify.sanitize(question.QuestionContent) : htmlContent}
            placeholder={translate('CEQuestionTitle')}
            onChange={this.handleQuestionTitleChange.bind(this)}
            checkQuestionEmpty={this.setQuestionEmptystate.bind(this)}
            updateSaveButtonState={this.props.updateSaveButton}
            questionTypes={questionType}
            blankFieldCount={this.updateBlankFieldCount.bind(this)}
            handleQuestionTitleChange={this.handleQuestionTitleChange}
            role="presentation"
            translate={translate}
            blankValues={this.props.question.blankValues}
            numberOfblankFields={this.state.blankFieldNumber}
            updateDeletedContent={this.updateDeletedContent.bind(this)}
            setBlankField={this.setBlankFieldCount.bind(this)}
            setEditorContent={this.setEditorContent.bind(this)}
            deleteNotification={this.showDeletedBlankFieldError.bind(this)}
            pasteNotification={this.showPastedBlankFieldError.bind(this)}
          />
          {questionEmpty && <label className="label-alert-red" id="emptyQuestionText" aria-label="Please enter question text">{translate('CEPleaseEnterQuestionText')}</label>}
          {!questionEmpty &&
            (this.props.question.blankValues.length === 0 &&  question.QuestionTypeId === FillInTheBlanksQuestionTypeId) &&
            <label aria-label="Please enter question text" id="lblAddBlankField" className="label-alert-red hide">{translate('ErrorBlankAbsentQuestion')}</label>  
          } 
          </div>
        <TextField className="questionId hide" value={question.Id} />
        {
          (question.QuestionTypeId !== FillInTheBlanksQuestionTypeId) &&
           this.props.question.AnswerOptions.map((optionObject, index) => (
            <Option
              ref={(r) => this.OptionRef = r}
              SetSelectedKey={this.SetSelectedKey}
              selectedKey={this.state.selectedKey}
              SelectOnClick={this.SelectOnClick}
              ariaLabel={`Option ${String.fromCharCode(65 + index)}`}
              self={self}
              key={index}
              optionkey={index}
              groupname={questionindex}
              setCorrectAnswers={this.props.setCorrectAnswers}
              question={question}
              iscorrectoption={(index + 1) == question.AnswerIndex ? true : false}
              optionObject={optionObject}
              disableExplanationBtn={!this.props.updateExplanationBtnStatus}
              placeholder={`${translate('CEOptionLabel')} ${String.fromCharCode(65 + index)}`}
              translate={translate}
              isMultiOptionEnabled={isMultiOptionEnabled}
              questionType={questionType}
              updateOptionCheck={(checked) => updateOptionCheck(checked, index, questionindex)}
            />
          ))
        }  
        {   
        (selectedItem === FillInTheBlanksQuestionTypeId || question.QuestionTypeId === FillInTheBlanksQuestionTypeId) &&  (   
            answerTypeValue.map((optionObject, index) => (
              <FillBlanks
                optionObject={optionObject}
                matchCriteria={(question.AdditionalInfo.length > 0 && answerTypeValue.length < question.AdditionalInfo.length)  ? question.AdditionalInfo[index].matchCriterion : 1}
                translate={translate}
                self={self}
                key={index}
                optionkey={index}
                answers={(question.Answer.correctAnswers.length > 0 && answerTypeValue.length < question.Answer.correctAnswers.length) ?  question.Answer.correctAnswers[index].answers : "" }
                answerBlanks={answerBlanks}
                groupname={questionindex}
                blankValues={question.blankValues}
                questionIndex = {questionindex}
                answerTypeValue={answerTypeValue}
                disableExplanationBtn={!this.props.updateExplanationBtnStatus}
                decreaseBlankFieldCount={this.decreaseBlankFieldCount.bind(this)}
                setEditorContent={this.setEditorContent.bind(this)}
              />
            ))    
          ) 
        }
        <div className="btn-option">
          { (this.props.question.AnswerOptions.length == 0 &&  question.QuestionTypeId !== FillInTheBlanksQuestionTypeId) &&
            <label aria-label="Please create at least one answer option" className="assessmentQuestionWarn-red">{translate('CECreateAtLeastOneOption')}</label>
          }
          {(this.props.question.Answer.correctAnswers.length == 0 && question.QuestionTypeId !== FillInTheBlanksQuestionTypeId) && 
            <label aria-label="Please mark one option as the correct answer" className={"assessmentQuestionWarn-red lblmarkcorrectanswer" + questionindex}>{question.QuestionTypeId === MultiChoiceQuestionTypeId ? translate('CEMultiMarkCorrectAnswer') : translate('CEMarkCorrectAnswer')}</label>
          }
          {
            addOptionVisible &&
            <DefaultButton text={translate('CEAddOption')} onClick={this.addoptionclick} />    
          }      
        </div>
      </div>
    )
  }
}

export default Question;
