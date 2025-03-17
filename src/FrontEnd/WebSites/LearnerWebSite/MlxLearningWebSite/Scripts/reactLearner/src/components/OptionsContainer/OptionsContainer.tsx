import * as React from 'react';
import DOMPurify from 'dompurify';
import { TFunction } from 'i18next';
import { IQuestion } from '../../redux/lesson/models';
import { OptionsCardContainer, getOptionsStyles, OptionContentContainer, LabelSpan, getCheckboxStyles, MultiChoiceOptionLabel } from './styles';
import { IAnswer, IOption } from '../../redux/quiz/model';
import { ChoiceGroup, IChoiceGroupOption, IChoiceGroup, FocusTrapZone, Checkbox } from "@fluentui/react";
import QuizImageHelper from '../../utils/QuizImageHelper';
import { AppConfig } from '../../config/appConfig';
import { QuestionTypes } from '../../utils/QuizHelper';
import { engTranslateOption } from '../../utils/TranslationsHelper';

interface IProps {
  index: number;
  question: IQuestion;
  selectedKey: string;
  selectedAnswers: string;
  onChangeOption: (answer: IAnswer) => void;
  isMobile: boolean;
  translate: TFunction;
}

interface IState {
  answerOptions: IChoiceGroupOption[];
  disableFocusTrap: boolean;
  submittedAnswers: string[];
  optionFocusCount: number;
}

class QuestionCard extends React.PureComponent<IProps, IState> {

  private choiceRef = React.createRef<IChoiceGroup>();

  constructor(props: IProps) {
    super(props);
    this.state = {
      answerOptions: this._parseOptions(props.question),
      disableFocusTrap: false,
      submittedAnswers: Number(this.props.selectedAnswers) === 0 ? [] : this.props.selectedAnswers.split(","),
      optionFocusCount: 0
    };
    this._OnOptionChanged = this._OnOptionChanged.bind(this);
    this._KeyBoardPress = this._KeyBoardPress.bind(this);
    this._KeydownFocusTrap = this._KeydownFocusTrap.bind(this);
    this._RemoveFocusTrap = this._RemoveFocusTrap.bind(this);
  }

  handleFocus = () => {
    if (this.props.question.QuestionTypeId === QuestionTypes.MultiChoiceQuestionTypeId) {
      const option = document?.getElementById(`current-quiz-option0`);
      option?.focus();
    } else {
      const option = document?.getElementById(`choice-group-option0`);
      option?.focus();
    }  
  }

  public componentDidUpdate(oldProps: IProps, prevState: IState): void {
    if (this.props.question.Id !== oldProps.question.Id) {
      this.setState({
        answerOptions: this._parseOptions(this.props.question),
        submittedAnswers: Number(this.props.selectedAnswers) === 0 ? [] : this.props.selectedAnswers.split(","),
        optionFocusCount: this.state.optionFocusCount + 1
      });
    }
    if (this.state.optionFocusCount != prevState.optionFocusCount) {
      this.handleFocus();
    }
  }

  public _KeyBoardPress(event: React.KeyboardEvent<HTMLDivElement>): void {
    if (event.keyCode === 9) {
      const container = document.getElementById('question-card-choices');
      container && container.focus();
    }
  }

  isOptionChecked = (index: number) => {
    const { selectedKey } = this.props;
    const selectedIndex = (selectedKey.split(",")).findIndex(key => Number(key) === index);
    return selectedIndex != -1;
  }

  handleCheckboxClick = (checked: boolean | undefined, index: number, key: string) => {
    const { selectedKey, onChangeOption, question } = this.props;
    let answers = Number(selectedKey) === 0 ? [] : selectedKey.split(",");
    this.setState((prevState) => {
      let submittedAnswers: string[] = prevState.submittedAnswers;
      
      if (checked) {
        answers.push(index.toString());
        submittedAnswers.push(key);   
      } else {
        answers = answers.filter((value) => value != index.toString());
        submittedAnswers = submittedAnswers.filter((value) => value !== key);
      }

      onChangeOption({
        QuestionId: question.Id,
        SelectedAnswersIndex: answers.length === 0 ? AppConfig.skippedAnswer : answers.toString(),
        Answer: submittedAnswers.length === 0 ? AppConfig.skippedAnswer : submittedAnswers.toString(),
        FillBlankAnswers: ''
      });

      return {
        ...prevState,
        submittedAnswers: submittedAnswers
      }
    });
  }

  public render(): JSX.Element {
    const { disableFocusTrap } = this.state;
    const { question, isMobile, translate } = this.props;
    return (
      <OptionsCardContainer id="question-card-container">
        <MultiChoiceOptionLabel isMobile={isMobile}>{question.QuestionTypeId === QuestionTypes.MultiChoiceQuestionTypeId ? translate("MultiChoiceOptionLabel") : translate("SingleChoiceOptionInfo")}</MultiChoiceOptionLabel>
        {question.QuestionTypeId === QuestionTypes.MultiChoiceQuestionTypeId ?
          <>
            {this.state.answerOptions.map((item: any, index) => {
              return (
                <Checkbox
                  className="quiz-option-check-box"
                  key={index}
                  ariaLabel={item.ariaLabel}
                  role={item.role}
                  checked={this.isOptionChecked(index + 1)}
                  onChange={(e, checked) => this.handleCheckboxClick(checked, index + 1, item.optionId)}
                  onRenderLabel={item.onRenderLabel}
                  styles={getCheckboxStyles(isMobile)}
                  id={`current-quiz-option${index}`}
                />
              )
            })
            }
          </> :
        <FocusTrapZone disabled={disableFocusTrap}>
          <ChoiceGroup
            onBlur={this._RemoveFocusTrap}
            onKeyDown={this._KeydownFocusTrap}
            componentRef={this.choiceRef}
            onChange={this._OnOptionChanged}
            selectedKey={DOMPurify.sanitize(this.props.selectedKey)}
            styles={getOptionsStyles(this.props.isMobile)}
            options={this.state.answerOptions}
            id="question-card-choices"
          />
        </FocusTrapZone>
      }
      </OptionsCardContainer>
    );
  }

  private _RemoveFocusTrap(event: React.FocusEvent<HTMLElement>): void {
    this.setState({ disableFocusTrap: true });
  }

  private _KeydownFocusTrap(event: React.KeyboardEvent<HTMLDivElement>): void {
    if (event.keyCode === 27) {
      this.setState({ disableFocusTrap: true }, () => {
        const container = document.getElementById('question-card-choices');
        container && container.focus();
      });
    }
  }

  private _OnOptionChanged(event?: React.FormEvent<HTMLElement>, option?: IChoiceGroupOption): void {
    if (option) {
      const index: number = parseInt(option.key, 10) - 1;
      this.props.onChangeOption({
        QuestionId: this.props.question.Id,
        SelectedAnswersIndex: option.key,
        Answer: this.props.question.QuestionTypeId !== QuestionTypes.TrueOrFalseQuestionTypeId ? this.state.answerOptions[index.toString()].optionId: JSON.parse(this.props.question.AnswerOptions).answerOptions[index],
        FillBlankAnswers: ''
      });
    }
  }

  private _parseOptions(question: IQuestion): IChoiceGroupOption[] {
    let options: IOption[] = [];
    if(question.QuestionTypeId !== QuestionTypes.TrueOrFalseQuestionTypeId) {
      options = JSON.parse(question.AnswerOptions).answerOptions;
    } else{
      JSON.parse(question.AnswerOptions).answerOptions.map((option : string, index: number)=>{
        options.push({optionId: (index + 1).toString(), optionName : option}); 
      })
    }

    const newOptions: string[] = [];
    options.map((value: IOption) => {
      const newValue = AppConfig.isHubDevice ? value.optionName : QuizImageHelper(value.optionName, true);
      newOptions.push(newValue);
    });
    
    return newOptions.map((value: string, index: number) => {
      if (question.QuestionTypeId === 1) {
        return ({
          key: `${index + 1}`,
          optionId: `${options[index].optionId}`,
          text: '',
          role: 'checbox',
          ariaLabel: this.props.translate('QuizOption', engTranslateOption),
          onRenderLabel: (props: any) => (<React.Fragment>
            <OptionContentContainer
              className="check-box-option"
              isMobile={this.props.isMobile}
              dangerouslySetInnerHTML={{
                __html: value
              }}
            />
          </React.Fragment>)
        });
      }
      return ({
      key: `${index + 1}`,
      optionId: `${options[index].optionId}`,
      text: '',
      role: 'radio',
      id: `choice-group-option${index}`,
      ariaLabel: this.props.translate('QuizOption', engTranslateOption),
      onRenderLabel: (props: any) => (<React.Fragment>
        <LabelSpan id={props.labelId} className="ms-ChoiceFieldLabel">
          {props.text}
        </LabelSpan>
        <OptionContentContainer
          isMobile={this.props.isMobile}
          dangerouslySetInnerHTML={{
            __html: value
          }}
        />
      </React.Fragment>)
    })
  });
  }
}

export default QuestionCard;