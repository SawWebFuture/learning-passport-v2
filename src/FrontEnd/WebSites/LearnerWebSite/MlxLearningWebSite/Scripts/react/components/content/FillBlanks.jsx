import React from 'react';
import { TextField, IconButton, Icon, Dropdown, TooltipHost, DirectionalHint, ITooltipHostStyles} from "@fluentui/react";
import { ExactAnswer, ContainsAnswer } from "../utilities/constants";
import { blankFieldStyles, fillBlankToolTip } from "../utilities/quizhelper";
import DOMPurify from 'dompurify';

class FillBlanks extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      showExplanation: props.optionObject.showExplanation,
      matchCriterion: [{
        text: props.translate("ExactAnswers"), key: ExactAnswer
       }, {
         text: props.translate("ContainsAnswer"), key: ContainsAnswer
       }],
       blankFieldCount: 0,
       answerBlanks: this.props.answerBlanks,
       answerType: this.props.matchCriteria,
       answerExplanations: this.props.answerExplanations
    }
    this.getErrorMessage = this.getErrorMessage.bind(this);
    this.handleAnswerChange = this.handleAnswerChange.bind(this);
  }

    
  AddExplanation(e) {
    if(!this.state.showExplanation){
      this.setState({showExplanation : true});
     } else {
      this.setState({showExplanation : false});
     }  
  }

  RemoveAnswer(e, optionkey) { 
      this.props.answerTypeValue.splice(optionkey, 1);  
      this.props.self.setState({
        disablesavebutton: false
      })
      const blankClassName = '#blankField' + this.props.groupname + parseInt(optionkey, 10);
      const blankClass = '#blankFieldSpan' + this.props.groupname + parseInt(optionkey + 1, 10);
      $(blankClassName).remove();
      $(blankClass).remove();
      this.props.setEditorContent();
      this.props.decreaseBlankFieldCount();
  }

  getErrorMessage() {
    const { placeholder, translate } = this.props;
    return translate('ErrorAnswerMissing', { 0: placeholder });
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

  handleAnswerChange = (e, index) => {
    this.props.optionObject.answers = e.target.value;
    this.props.optionObject.matchCriterion === 0 && e.target.value.includes(';') ? $('#label-multiple-answers' + index).removeClass('hide') : $('#label-multiple-answers' + index).addClass('hide');
    e.target.value  === "" ? $('#label-missing-answer' + index).removeClass('hide') : $('#label-missing-answer' + index).addClass('hide');
    this.props.self.setState({
      disablesavebutton: false
    });
  }

  handleAnswerTypeChange = (e, option) => {
     this.setState({ answerType: option.key });
     this.props.optionObject.matchCriterion = option.key
     this.props.self.setState({
      disablesavebutton: false
    });
  } 

  render() {
    const { placeholder, optionObject, translate, disableExplanationBtn, optionkey, questionIndex, groupname } = this.props;
    const { matchCriterion, answerType } = this.state;
    const showExplanation = (this.state.showExplanation || optionObject.showExplanation) && !disableExplanationBtn;
 
    return (
      <div className="blankFieldValuesContainer">
      <span className="blankFieldDiv">{translate("BlankFieldNumber", {0: optionkey + 1})}</span>
      <Dropdown
        ariaLabel="Answer Type"
        inlineLabel
        multiple
        selectedKey={optionObject.matchCriterion}
        onChange={this.handleAnswerTypeChange}
        title={translate("MatchCriterionTitle")}
        options={matchCriterion}
        className="match-criterion-dropdown"
        styles={blankFieldStyles}
      />
      <TooltipHost
          calloutProps={{ gapSpace: 0,
          styles: {
            beak: { backgroundColor: '#0078D4'},
            beakCurtain: { backgroundColor: '#0078D4'},
            calloutMain: { backgroundColor: '#0078D4'},
          }}}
          tooltipProps={{
            onRenderContent: () => {
              return <span><h4>{this.props.optionObject.matchCriterion === ContainsAnswer ? translate('ContainsAnswer'): translate("ExactAnswers") }</h4><span>{this.props.optionObject.matchCriterion === 1 ? translate('FillBlankContainsToolTip'): translate('FillBlankExactMatchToolTip') }</span></span>
            },
            styles: {
              content: { color: 'white', backgroundColor: '#0078D4', padding: '0px 2px 2px 2px', margin:'0' }
            }
          }}
          directionalHint={DirectionalHint.bottomAutoEdge}
          styles={fillBlankToolTip}
        >
        <Icon iconName='Error' className='match-criterion-error-icon'/>
      </TooltipHost>
      <TextField
       ariaLabel='add filter text'
        validateOnLoad={false}
        className="fill-blank-text"
        onChange={(e) => this.handleAnswerChange(e, optionkey + 1)}
        value={DOMPurify.sanitize(optionObject.answers)}
        />
      <IconButton onClick={((e) => this.AddExplanation(e, optionkey))} iconProps={{ iconName: 'CommentAdd' }} className="fillBlankExplanationIcon" disabled={this.props.disableExplanationBtn} title={translate('AddExplanationToolTip')} ariaLabel={translate('AddExplanation', { 0: placeholder })} />
      <IconButton onClick={((e) => this.RemoveAnswer(e, optionkey))} iconProps={{ iconName: 'Delete' }} className="fillBlankDeleteIcon" title={`${translate('Remove')} ${translate("BlankFieldNumber", {0: optionkey + 1})}`} ariaLabel={`${translate('Remove')}`} /> 
        <label role="alert" id= {`label-missing-answer${optionkey + 1}`} className="label-alert-red label-missing-answer hide">{this.getErrorMessage()}</label>
        <label role="alert" id= {`label-multiple-answers${optionkey + 1}`} className="label-alert-red label-multiple-answers hide">{translate('FillBlankExactMatchToolTip')}</label>
      {
         (showExplanation && 
          <TextField 
            placeholder={translate('AddExplanation')} 
            multiline="true" 
            className="fillExpStyle"
            id={`blankExp`+  groupname + optionkey}
            onChange={this.handleAnswerExplanation.bind(this)}
            value={DOMPurify.sanitize(optionObject.answerExplanations)}
          />
         )
      }
      <div className="btn-option">
          <label role="alert" aria-label="The correct answer(s) for the question are missing. Please provide and try again." className={"ms-fontColor-red hide lblfillBlankAnswer" + questionIndex + optionkey}>{translate("ErrorAnswerMissing")}</label>
      </div>
    </div>   
    )
  }
}

export default FillBlanks;