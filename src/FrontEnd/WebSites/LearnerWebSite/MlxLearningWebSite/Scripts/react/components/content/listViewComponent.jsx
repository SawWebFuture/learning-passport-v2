import React from 'react';
import Alert from 'react-s-alert';
import DOMPurify from 'dompurify';
import { PrimaryButton, DefaultButton, IconButton } from 'office-ui-fabric-react/lib/Button';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import { Panel, PanelType } from 'office-ui-fabric-react/lib/Panel';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import Dropzone from 'react-dropzone';
import { publishCourse } from '../utilities/courseHelper.jsx'
import { OnContentUploadClicked, RemoveCourseItem, ChangeItemsOrder, videoEncodeStatus, ResetState, IsWebUrlValid } from '../utilities/courseContentHelper.jsx'
import Question from '../content/QuizQuestions.jsx';
import { AddQuestionToBank, PostQuestionsFromCsv, addQuestionStyles } from '../utilities/quizhelper.jsx';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react/lib/Spinner';
import { ClipLoader } from 'react-spinners';
import ConfirmDialog from './../common/ConfirmDialog.jsx';
import { Slider } from 'office-ui-fabric-react/lib/Slider';
import { IsValidFileSize } from '../utilities/commonhelper.jsx';
import { Toggle } from 'office-ui-fabric-react/lib/Toggle';
import SubTitleManager from './subtitleManager.jsx';
import { fromHtml } from 'roosterjs';
import { Html5Entities as Entities } from 'html-entities';
import { MctCourseContentId, MultiChoiceQuestionTypeId, SingleChoiceQuestionTypeId, FillInTheBlanksQuestionTypeId, TrueOrFalseQuestionTypeId } from '../utilities/constants';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from "../utilities/AppInsighthelper";
import CourseCardComponent from './CourseCardComponent';

const {
  LessonIdPrefix,
  QuizIdPrefix,
  Lesson,
  externalLinkLessonType,
  csvQuiz
} = window;

let selectedCourseItem = '';
let selectedFileRef = '';
let saveLessonFlag = 0;
var pickerTags = '';
const entities = new Entities();
const iconStyles = { zIndex: 10, icon: { color: 'rgb(51, 51, 51)' } };

class ListView extends React.Component {
  constructor(props) {
    super(props)
    this.state = {
      width: 0,
      courseId: this.props.courseId,
      files: [],
      csvfiles: [],
      percentComplete: 0,
      isProcessing: false,
      activelessonId: 0,
      activekcId: -1,
      activecourseItem: '',
      activequizItem: '',
      hideprogress: true,
      refreshcontent: false,
      showAddCard: false,
      showEditCard: false,
      showQuizCard: false,
      showExamCard: false,
      showEditQuizCard: false,
      questions: [],
      quiztitle: '',
      lessonTitle: '',
      lessonTags: [],
      externalText: '',
      contenturl: '',
      uploadPanel: false,
      disablesavebutton: false,
      confirmLessonDialog: true,
      confirmDialog: true,
      progressValue: 50,
      noOfAttempts: 2,
      progressCheck: false,
      spinnerFlag: {},
      questionTypes: [],
      isShuffleQuestions: true,
      isShuffleAnswers: true,
      isShowAnswers: false,
      additionalInfo: [],
      answerBlanks: [],
      isSCORMZipFile: false,
      showIsScormZipFile: false
    };

    this.ImageUploadRef = React.createRef();
    this.ImageUploadRef2 = React.createRef();
    this.txtLessonName = React.createRef();
    this.txtExternalLink = React.createRef();
    this.txtQuizName = React.createRef();
    this.StartTimeRef = React.createRef();
    this.EndTimeRef = React.createRef();
    this.AddNewLesson = this.AddNewLesson.bind(this);
    this.UpdateState = this.UpdateState.bind(this);
    this.AddNewQuiz = this.AddNewQuiz.bind(this);
    this.AddNewExam = this.AddNewExam.bind(this);
    this.UpdateCoursePublishStatus = this.UpdateCoursePublishStatus.bind(this);
    this.InitializeState = this.InitializeState.bind(this);
    this.updateDimensions = this.updateDimensions.bind(this);
    this.SaveLesson = this.SaveLesson.bind(this);
    this.SaveQuiz = this.SaveQuiz.bind(this);
    this.DeleteCourseItem = this.DeleteCourseItem.bind(this);
    this.EditLesson = this.EditLesson.bind(this);
    this.UpdateLesson = this.UpdateLesson.bind(this);
    this.getErrorMessage = this.getErrorMessage.bind(this);
    this.addQuestionClick = this.addQuestionClick.bind(this);
    this.interval = null;
    this.timeinterval = null;
    this.selectedlessonId = 0;
    this.timeintervalperiod = 15000;
    this.cancelclick = this.cancelclick.bind(this);
    this.UpdateVideoProgress = this.UpdateVideoProgress.bind(this);
    this.UpdatePublishButtonStatus = this.UpdatePublishButtonStatus.bind(this);
    this.UpdateSaveButtonStatus = this.UpdateSaveButtonStatus.bind(this);
    this.getNoOfAttemptsErrorMessage = this.getNoOfAttemptsErrorMessage.bind(this);
    this.CheckExamShuffle = this.CheckExamShuffle.bind(this);
    this.CheckAnswerShuffle = this.CheckAnswerShuffle.bind(this);
    this.CheckShowAnswer = this.CheckShowAnswer.bind(this);
    this.setCorrectAnswers = this.setCorrectAnswers.bind(this);
    this.tags = '';
  }

  updateDimensions() {
    let widthSorableList = $("#sortable-basic").width();
    this.setState({ width: widthSorableList });
  }

  componentWillMount() {
    this.updateDimensions();
  }

  UpdateState(data){
    this.setState({...data})
  }

  componentWillReceiveProps() {
    this.setState({ progressCheck: false });
  }

  componentDidMount() {
    this.updateDimensions();
    this.addDropDownOptions();
    window.addEventListener("resize", this.updateDimensions);
    this.UpdateVideoProgress(this.state.courseId);
  }

  componentDidUpdate(prevProps, prevState) {
  }

  UpdateVideoProgress(courseId) {
    clearInterval(this.timeinterval);
    this.props.course.HasEditAccess && videoEncodeStatus(this, courseId, false);
  }

  UpdatePublishButtonStatus() {
    if (this.props.coursecontent && this.props.coursecontent.length > 0) {
      var length = this.props.coursecontent.filter(item => item.IsPublished == false).length;
      this.props.disablepublishbutton(length == 0 ? true : false);
    }
  }

  componentWillUnmount() {
    window.removeEventListener("resize", this.updateDimensions);
    clearInterval(this.interval);
    clearInterval(this.timeinterval);
    this.props.state.setState({
      unmountlistview: false
    })
  }

  onFileUpload = (event) => {
    const { files } = event.target;
    if (files.length) {
      const fileName = files[0].name;
      const fileExtension = fileName.substring(fileName.lastIndexOf(".") + 1);
      let showScormFile = false;
      if (fileExtension === "zip") {
        showScormFile = true;
      }
      this.setState({ files: [files[0]], externalText: '', disablesavebutton: false, showIsScormZipFile: showScormFile, isSCORMZipFile: false });
      if ($.trim([files[0]]) == "") {
        Alert.error(this.props.translate('ErrorUnsupportedUploadFileExtension'));
      }
      $(".coursecontenterrormsg").addClass("hide");
    }
  }

  onCsvDrop(csvfiles) {
    this.setState({ csvfiles });
  }

  AddNewLesson() {
    this.selectedlessonId = 0;
    ResetState(this, false);
    this.setState({
      showAddCard: true,
      isSCORMZipFile: false,
    });
    this.UpdateVideoProgress(this.state.courseId);
  }

  AddNewQuiz() {
    this.selectedlessonId = 0;
    this.state.questions = [];
    ResetState(this, false);
    this.setState({
      showQuizCard: true,
    });
    this.addQuestionClick();
    this.UpdateVideoProgress(this.state.courseId);
  }

  AddNewExam() {
    this.selectedlessonId = 0;
    this.state.questions = [];
    ResetState(this, false);
    this.setState({
      showExamCard: true,
      noOfAttempts: 2
    });
    this.addQuestionClick();
    this.UpdateVideoProgress(this.state.courseId);
  }


  UpdateCoursePublishStatus(courseId) {
    publishCourse(courseId, this);
  }

  dismissDialog() {
    this.setState({ confirmDialog: true });
  }

  confirmDialog() {
    this.setState({ confirmDialog: true });
    trackEvent({
      name: IEventNames.addLessonClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { course_id: this.state.courseId }
    });
    if (saveLessonFlag == 0) {
      OnContentUploadClicked(this.state.courseId, selectedFileRef, 0, '', this);
    }
    else if (saveLessonFlag == 1) {
      OnContentUploadClicked(this.state.courseId, selectedFileRef, this.state.activelessonId, selectedCourseItem, this);
    }
  }

  SaveLesson() {
    // save : 0
    const { translate } = this.props;
    var fileRef = this.state.files[0];
    selectedFileRef = fileRef;
    saveLessonFlag = 0;
    if (fileRef && $.trim(this.txtLessonName.current.props.value) != "") {
      if (IsValidFileSize(this)) {
        Alert.error(translate('FileUploadSizeError'));
        this.setState({ files: [] });
        return;
      } else
        this.setState({ hideprogress: false });
    }
    if ($.trim(this.txtExternalLink.current.props.value) == "") {
      OnContentUploadClicked(this.state.courseId, fileRef, 0, '', this);
    } else if ($.trim(this.txtLessonName.current.props.value) != "" && $.trim(this.txtExternalLink.current.props.value) != "" && IsWebUrlValid(this.txtExternalLink.current.props.value, translate)) {
      this.setState({ confirmDialog: false });
    }
    trackEvent({
      name: IEventNames.saveLessonClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { name: this.txtLessonName.current.props.value }
    });
  }

  SaveQuiz(QuizType) {
    trackEvent({
      name: IEventNames.saveQuizClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { course_id: this.state.courseId, quiz_type: QuizType }
    });
    // if quiztype is 1 then it means an exam
    if (QuizType == 1) {
      this.state.noOfAttempts = numOfAttempt.value;
    }
    let passingValue = 0;
    if (this.state.progressCheck) {
      passingValue = this.state.progressValue;
    } else {
      passingValue = $("#dataValue").val();
    }
    let isShuffleQuestions = null;
    if (QuizType === 1) {
      const currentCourseItems = this.props.coursecontent;
      currentCourseItems.forEach((courseItem) => {
        if (courseItem && courseItem.Data && courseItem.Data.QuizData &&
          courseItem.Data.QuizData.Id === this.state.activekcId) {
          isShuffleQuestions = courseItem.Data.QuizData.IsShuffleQuestions ? 1 : 0;
        }
      });
    }

    if (isShuffleQuestions === null) {
      isShuffleQuestions = (QuizType === 1) ? this.state.isShuffleQuestions : 1;
    }

    let isShuffleAnswers = null;
    if (QuizType === 1) {
      const currentCourseItems = this.props.coursecontent;
      currentCourseItems.forEach((courseItem) => {
        if (courseItem && courseItem.Data && courseItem.Data.Question &&
          courseItem.Data.QuizData.Id === this.state.activekcId) {
          isShuffleAnswers = courseItem.Data.Question.isShuffleAnswers ? 1 : 0;
        }
      });
    }

    if (isShuffleAnswers === null) {
      isShuffleAnswers = (QuizType === 1) ? this.state.isShuffleAnswers : 1;
    }
    
    
    let isShowAnswers = null;
    if (QuizType === 1) {
      const {coursecontent} = this.props;
      coursecontent.forEach((courseItem) => {
        if (courseItem && courseItem.Data && courseItem.Data.QuizData &&
          courseItem.Data.QuizData.Id === this.state.activekcId) {
            isShowAnswers = !courseItem.Data.QuizData.IsAnswerCorrectnessHidden ? 1 : 0;
        }
      });
    }

    if (isShowAnswers === null) {
      isShowAnswers = (QuizType === 1) ? this.state.isShowAnswers : 1;
    }
    return AddQuestionToBank(this.state.courseId, this, QuizType, passingValue, isShuffleQuestions, isShowAnswers, isShuffleAnswers);
  }

  UpdateSaveButtonStatus(status) {
    this.setState({
      disablesavebutton: status
    });
  }

  UpdateLesson(courseitem) {
    // update : 1
    var fileRef = this.state.files[0];
    selectedFileRef = fileRef;
    selectedCourseItem = courseitem;
    saveLessonFlag = 1;
    if (fileRef && $.trim(this.txtLessonName.current.props.value) != "") {
      if (IsValidFileSize(this)) {
        Alert.error(this.props.translate('FileUploadSizeError'));
        this.setState({ files: [] });
        return;
      } else
        this.setState({ hideprogress: false });
    }
    if ($.trim(this.txtExternalLink.current.props.value) == "") {
      OnContentUploadClicked(this.state.courseId, fileRef, this.state.activelessonId, courseitem, this);
    } else if ($.trim(this.txtLessonName.current.props.value) != "" && $.trim(this.txtExternalLink.current.props.value) != "" && IsWebUrlValid(this.txtExternalLink.current.props.value, this.props.translate)) {
      this.setState({ confirmDialog: false });
    }
    trackEvent({
      name: IEventNames.editLessonClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { name: this.txtLessonName.current.props.value }
    });
  }

  EditLesson(item) {
    if (this.state.showEditCard == false || this.state.activelessonId != item.Data.Id) {
      ResetState(this, false);
      this.selectedlessonId = item.Data.Id;
      this.setState({
        showEditCard: true,
        activelessonId: item.Data.Id,
        activecourseItem: item,
        lessonTitle: item.Data.Title,
        lessonTags: (item.Data.Tags ? item.Data.Tags.split(',').map(item => ({ key: item, name: item })) : []),
        externalText: item.Data.LessonType == externalLinkLessonType ? item.Data.Url : '',
        contenturl: item.Data.LessonType != externalLinkLessonType ? item.Data.Url : '',
      });
      if (this.state.spinnerFlag[item.Data.Id]) {
        this.setState({
          hideprogress: false,
          disablesavebutton: true
        });
        clearInterval(this.interval);
        videoEncodeStatus(this, this.state.courseId, true);
      }
    }
    else {
      this.selectedlessonId = 0;
      ResetState(this, false);
      this.UpdatePublishButtonStatus();
    }
    this.UpdateVideoProgress(this.state.courseId);
  }

  EditQuiz(item, translate) {
    this.selectedlessonId = 0;
    this.setState({
      answerBlanks: []
    });
    if (this.state.showEditQuizCard == false || this.state.activekcId != item.Data.QuizData.Id) {
      ResetState(this, false);
      this.setState({
        showEditQuizCard: true,
        activekcId: item.Data.QuizData.Id,
        activequizItem: item,
        quiztitle: item.Data.QuizData.Title,
        questions: this.GetformattedQuestions(item.Data.Questions, translate, this.state.answerBlanks),
        kcData: item.Data.QuizData,
        isShowAnswers: !item.Data.QuizData.IsAnswerCorrectnessHidden
      });
    }
    else {
      ResetState(this, false);
    }
    this.UpdateVideoProgress(this.state.courseId);
  }

  dismissLessonDialog() {
    this.setState({ confirmLessonDialog: true });
  }

  confirmLessonDialog() {
    this.setState({ confirmLessonDialog: true });
    if (selectedCourseItem.ItemType == Lesson) {
      RemoveCourseItem(this.state.courseId, selectedCourseItem.CourseItemId, selectedCourseItem.Data.Title);
    }
    else {
      RemoveCourseItem(this.state.courseId, selectedCourseItem.CourseItemId, selectedCourseItem.Data.QuizData.Title);
    }
    this.props.UpdateComponentState(this.props.state);
  }

  DeleteCourseItem(e, courseItem) {
    e.stopPropagation();
    selectedCourseItem = courseItem;
    this.setState({ confirmLessonDialog: false });
    trackEvent({
      name: IEventNames.courseDeleteClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { courseId: courseItem.CourseItemId, courseType: courseItem.ItemType, 'component': 'List_view_component' }
    });
  }

  getErrorMessage(value) {
    return $.trim(value).length > 0
      ? ''
      : <div aria-live="assertive">{this.props.translate('CEEnterLessonName')}</div>;
  }

  getQuizErrorMessage = (value) => {
    return $.trim(value).length > 0
      ? ''
      : <div aria-live="assertive">{this.props.translate("CEEnterQuizTitle")}</div>;
  }

  getExamErrorMessage = (value) => {
    return $.trim(value).length > 0
      ? ''
      : <div aria-live="assertive">{this.props.translate('CEEnterExamTitle')}</div>;
  }

  getNoOfAttemptsErrorMessage(value) {
    if ($.trim(value) == "") {
      return <div aria-live="assertive">{this.props.translate("CEEnterValidNoOfAttempt")}</div>;
    } else if (parseInt($.trim(value)) >= 1) {
      return "";
    } else {
      return <div aria-live="assertive">{this.props.translate("CEEnterValidNoOfAttempt")}</div>;
    }
  }

  GetformattedQuestions(questions, translate, answerBlanks) {
    var list = [];
    $.each(questions, function (index, question) {
      let answerOptions = question.AnswerOptions.length > 0 ? JSON.parse(question.AnswerOptions).answerOptions : [];
      let answerExplanations = question.UserAnswerExplanation.length > 0 ? JSON.parse(question.UserAnswerExplanation).answerExplanations : [];
      const options = answerOptions.map((option, index) => {
        const optionNode = fromHtml(option, document)[0];
        const answerObject = {};
        answerObject.isValid = true;

        if(answerExplanations[index])
          answerObject.showExplanation = true;
        else
          answerObject.showExplanation = false;       
        answerObject.answerExplanations = answerExplanations[index];       

          if (optionNode.childNodes.length > 0) {
            answerObject.text = entities.decode(optionNode.querySelector('figcaption').innerHTML);
            answerObject.imgUrl = optionNode.querySelector('img').getAttribute('src') !== '' ? optionNode.querySelector('img').getAttribute('src') : null;
            answerObject.file = null;
            answerObject.imgFileName = optionNode.querySelector('img').getAttribute('alt') !== '' ? optionNode.querySelector('img').getAttribute('alt') : null;
          }
          else {
            answerObject.text = option;
            answerObject.imgUrl = null;
            answerObject.file = null;
            answerObject.imgFileName = null;
          }
        return Object.assign({}, answerObject);
      });
  
      var question = {
        Id: question.Id,
        QuestionContent: question.QuestionContent,
        AnswerOptions: options,
        AnswerExplanation: answerExplanations,
        AnswerIndex: question.Answer.length > 0 ? JSON.parse(question.Answer).correctAnswers[0] : -1,
        QuestionTypeId: question.QuestionTypeId,
        Answer: question.Answer.length > 0 ? JSON.parse(question.Answer): {},
        AdditionalInfo : question.QuestionTypeId === FillInTheBlanksQuestionTypeId ?  (question.AdditionalInfo.length > 0 ? JSON.parse(question.AdditionalInfo).fillBlankInfo : [{blankId: 0, blankType: 0, matchCriterion: 0}]): "",
        blankValues: [],
        answerBlanks: []
      }

      if(question.QuestionTypeId === 3 && question.AdditionalInfo.length !== answerBlanks.length){
        const questionBlank = question.QuestionContent.split('|');
        if(question.AdditionalInfo.length > 0){
        for(var blank = 0; blank < question.AdditionalInfo.length; blank++){        
             question.blankValues.push(translate("BlankFieldNumber", {0 : blank + 1}));
             question.answerBlanks.push({ 
               text: "", 
               imgUrl: null, 
               file: null, 
               isValid: true, 
               imgFileName: null, 
               answerExplanations: (blank + 1)  <= question.AnswerExplanation.length ? question.AnswerExplanation[blank].explanation : [], 
               showExplanation: (blank + 1)  <= question.AnswerExplanation.length ? question.AnswerExplanation[blank].explanation !== "" : false, 
               matchCriterion : question.AdditionalInfo[blank].matchCriterion, answers: question.Answer.correctAnswers[blank].answers });
           }
        }       
      }

      list.push(question);
    });
    return list;
  }

  getAnswerOptions = (questionType = 2) => {
    const { translate } = this.props;
    const options =
      questionType !== TrueOrFalseQuestionTypeId
        ? Array.from({ length: 4 }, (element, index) => ({
            text: "",
            imgUrl: null,
            file: null,
            isValid: true,
            imgFileName: null,
            answerExplanations: "",
            showExplanation: false,
          }))
        : Array.from({ length: 2 }, (element, index) => ({
            text: index == 0 ? translate("True") : translate("False"),
            imgUrl: null,
            file: null,
            isValid: true,
            imgFileName: null,
            answerExplanations: "",
            showExplanation: false,
          }));
    return options;
  }

  addQuestionClick() {
    var {questions} = this.state;
    const options = Array.from({ length: 4 }, (element, index) => ({ 
      text: "", 
      imgUrl: null, 
      file: null, 
      isValid: true, 
      imgFileName: null, 
      answerExplanations: "", 
      showExplanation: false 
    }));

    questions.push({ Id: -1, Answer: { correctAnswers: [] }, QuestionContent: "", AnswerOptions: this.getAnswerOptions(SingleChoiceQuestionTypeId), AnswerIndex: -1, QuestionTypeId: SingleChoiceQuestionTypeId, AnswerExplanation: "", blankValues: [], AdditionalInfo : [], answerBlanks: []} );
    this.setState({
      answerBlanks: []
    });
    
    this.setState({
      questions: questions,
      disablesavebutton: false
    });
  }

  addDropDownOptions() {
    const {questionTypes} = this.state;
    const {translate} = this.props;
    
    questionTypes.push({
      text: translate("SingleChoiceQuestionOption"), key: SingleChoiceQuestionTypeId
      }, {
      text: translate("MultipleChoiceQuestionOption"), key: MultiChoiceQuestionTypeId
       }, {
     text: translate("FillInTheBlanksOption"), key: FillInTheBlanksQuestionTypeId
      },{
        text: translate("TrueOrFalseOption"), key: TrueOrFalseQuestionTypeId
      });
  }

  updateOptionCheck = (checked, OptionIndex, questionindex) => {
    const updatedQuestions = [ ...this.state.questions ];
    const answers = updatedQuestions[questionindex-1] ? updatedQuestions[questionindex-1].Answer.correctAnswers : [];
    const correctAnswers = checked ? answers.push(OptionIndex + 1) : answers.filter(answer => answer != (OptionIndex + 1));
    updatedQuestions[questionindex-1] = {
      ...this.state.questions[questionindex-1],
      Answer: {
        correctAnswers: checked ? answers : correctAnswers
      }
    }
    this.setState({
      questions : [ ...updatedQuestions ],
      disablesavebutton: false
    });
  }

  updateQuestionType = (questionType, questionindex) => {
    const updatedQuestions = [ ...this.state.questions ];

    updatedQuestions[questionindex-1] = {
      ...this.state.questions[questionindex-1],
      QuestionTypeId: questionType,
      AnswerOptions: this.getAnswerOptions(questionType),
      Answer: {
        correctAnswers: []
      },
      AnswerIndex: -1,
      blankValues: [],
      answerBlanks: []
    };

    this.setState({
      questions: updatedQuestions
    });
  }

  openUploadPanel() {
    this.setState({ uploadPanel: true, csvfiles: [] })
  }

  openUploadPanelDismiss() {
    this.setState({ uploadPanel: false, csvfiles: [], disablesavebutton: false })
  }

  uploadCsv() {
    var fileRef = this.state.csvfiles[0];
    PostQuestionsFromCsv(fileRef, this);
  }

  handlelessonTitleChange(event, value) {
    this.setState({
      lessonTitle: value,
      disablesavebutton: false
    });
  }

  handleExternalTextChange(event, value) {
    this.setState({
      externalText: value, files: [], contenturl: '', disablesavebutton: false, isSCORMZipFile: false, showIsScormZipFile: false,
    });

    if ($.trim(value) != "") {
      $(".coursecontenterrormsg").addClass("hide");
    }
    else {
      $(".coursecontenterrormsg").removeClass("hide");
    }
  }

  handleQuizTitleChange(event, value) {
    this.setState({
      quiztitle: value,
      disablesavebutton: false
    });
  }

  childClick(e) {
    e.stopPropagation();
  }

  setCorrectAnswers = (value, question) => {
    question.Answer.correctAnswers = value;
  }

  cancelclick() {
    ResetState(this, false);
    this.UpdateVideoProgress(this.state.courseId);
  }

  SortCourseItems(coursecontent) {
    coursecontent.sort(function (a, b) { return (a.DisplayOrder > b.DisplayOrder) ? 1 : ((b.DisplayOrder > a.DisplayOrder) ? -1 : 0); });
  }

  CheckExamShuffle(examItem) {
    let currentCourseItems = this.props.coursecontent;
    currentCourseItems.forEach((courseItem) => {
      if (courseItem.CourseItemId === examItem.CourseItemId) {
        courseItem.Data.QuizData.IsShuffleQuestions = !examItem.Data.QuizData.IsShuffleQuestions;
      }
    });
    this.setState({ disablesavebutton: false });
    this.props.state.setState({ coursecontent: currentCourseItems });
  }

  CheckAnswerShuffle(examItem, value) {
    let currentCourseItems = this.props.coursecontent;
    currentCourseItems.forEach((courseItem) => {
      if (courseItem.CourseItemId === examItem.CourseItemId) {
        courseItem.Data.Questions.forEach((item, index) => {
            item.IsShuffleAnswers = !examItem.Data.Questions[index].IsShuffleAnswers;
        });
      }
    });
    this.setState({ disablesavebutton: false, isShuffleAnswers: value });
    this.props.state.setState({ coursecontent: currentCourseItems });
  }

  CheckShowAnswer(examItem, value) {
    let {coursecontent} = this.props;
    coursecontent.forEach((courseItem) => {
      if (courseItem.CourseItemId === examItem.CourseItemId) {
        courseItem.Data.QuizData.IsAnswerCorrectnessHidden = !examItem.Data.QuizData.IsAnswerCorrectnessHidden;
      }
    });
    this.setState({ disablesavebutton: false, isShowAnswers: value});
    this.props.state.setState({ coursecontent: coursecontent });
  }


  InitializeState(showlessoncard, courseId) {
    ResetState(this, false);
    this.setState({
      showAddCard: showlessoncard,
      courseId: courseId
    });
  }

  panelHeader(title, itemName) {
    return (
      <div id="custom-upload-panel" className="panel-header ms-fontColor-white">
        <h2 className="ms-fontSize-xl ms-fontWeight-semilight">{title}</h2>
        <span className="ms-fontSize-m ms-fontWeight-light">{itemName}</span>
      </div>
    )
  }
  panelFooter(dismiss, uploadCsv) {
    const { translate } = this.props;
    return (
      <div className="ms-textAlignRight btn-custom-bgcolor">
        <DefaultButton onClick={dismiss}>{translate('CancelSmall')}</DefaultButton>
        <PrimaryButton className="ms-button-yellow" onClick={uploadCsv}>{translate('CEDone')}</PrimaryButton>
      </div>
    )
  }

  onDragStart = (index) => {
    this.draggedItemIndex = index;
  };

  onDragOver = (event) => {
    event.preventDefault();
  }

  onDropItem = index => {
    let { coursecontent } = this.props;
    if (this.draggedItemIndex === index) {
      return false;
    }
    if (coursecontent[index].ItemType === "Quiz" && coursecontent[index].Data.QuizData.QuizType === "Exam") {
      return false;
    }
    const draggedItem = coursecontent.splice(this.draggedItemIndex, 1);
    coursecontent.splice(index, 0, draggedItem[0]);
    let reOrderedIds = coursecontent.map(x => x.CourseItemId);
    ChangeItemsOrder(this.state.courseId, reOrderedIds);
    this.props.state.setState({
      coursecontent
    })
  }
  UniqueIcon = (type) => {
    switch (type.toLowerCase()) {
      case 'doc':
      case 'docx':
        return "/Content/images/word_icon.svg";
      case 'ppt':
      case 'pptx':
        return "/Content/images/ppt_icon.svg";
      case 'xlsx':
      case 'xls':
        return "/Content/images/xl_icon.svg";
      case 'pdf':
        return "/Content/images/pdf_icon.svg";
      case 'epub':
        return "/Content/images/epub_icon.svg";
      case 'externallink':
        return "/Content/images/link_icon.svg";
      case 'html':
        return "/Content/images/html_icon.svg";
      case 'scorm1_2':
        return "/Content/images/Package.svg";
      default:
        return "/Content/images/default_icon.svg";
    }
  }

  updateScormFlag = () => {
    this.setState({ isSCORMZipFile: !this.state.isSCORMZipFile });
  }

  render() {
    const {
      hideprogress,
      showEditCard,
      showAddCard,
      showQuizCard,
      showExamCard,
      showEditQuizCard,
      progressValue,
      kcData,
      lessonTitle,
      externalText,
      contenturl,
      disablesavebutton,
      quiztitle,
      files,
      noOfAttempts,
      lessonTags,
      percentComplete,
      isProcessing,
      isShuffleQuestions,
      isShuffleAnswers,
      isShowAnswers,
      questionTypes,
      showIsScormZipFile,
      isSCORMZipFile,
      percentCompleteDescription,
      activelessonId,
    } = this.state;
    const { coursecontent, translate, course } = this.props;
    const isNotAnImportedCourse = (course.ImportContentType === MctCourseContentId) && course.HasEditAccess;
    const _onResolveSuggestions = (filterText) => {
      let tags = []
      tags.splice(0, 0, { key: filterText, name: filterText, state: 'new' })
      return tags
    };
    const _onChange = (items) => {
      let temp = []
      pickerTags = '';
      for (var i = 0; i < items.length; i++) {
        temp.push(items[i].name);
        pickerTags = temp.toString();
      }
      this.tags = pickerTags;
      this.setState({
        disablesavebutton: false
      })
    };

    return (
      <div>
      <ul id="sortable-basic" ref={el => this.el = el}>
        {coursecontent.map((item, rootindex) => {
          if (item.ItemType == Lesson) {
            return (
              <li
                data-displayorder={item.DisplayOrder}
                className={`ms-listCard sortable ms-fontColor-black ${isNotAnImportedCourse ? '' : 'imported-lesson-card'}`}
                onClick={() => isNotAnImportedCourse && this.EditLesson(item)}
                style={{ width: this.state.width }}
                key={item.CourseItemId}
                data-prefix={LessonIdPrefix}
                data-itemid={item.Data.Id}
                data-activityid={item.CourseItemId}
                draggable={isNotAnImportedCourse}
                onDragStart={() => this.onDragStart(rootindex)}
                onDragOver={(event) => this.onDragOver(event)}
                onDrop={() => this.onDropItem(rootindex)}
              >
                <span className="index ms-font-mi ms-fontColor-white">{rootindex + 1}</span>
                <div className="list-image" aria-label={`${DOMPurify.sanitize(item.Data.Title)} ${item.ItemType}`} role="img" tabIndex={0} onKeyDown={(event) => (event.which === 13 || event.keyCode === 13) && this.EditLesson(item)}>
                  <img src={item.Data.ThumbnailUrl != "" ? item.Data.ThumbnailUrl : this.UniqueIcon(item.Data.LessonType)} alt={translate('ThumbnailUrl')} />
                  {item.Data.ThumbnailUrl &&
                    <img className="play-Icon" src="/Content/images/play_icon.svg" alt={translate('Play_url')} />
                  }
                </div>
                {(item.Data.Id != this.state.activelessonId) &&
                  <div className="list-content">
                    <div className="list-context"><h5 className="ms-font-m">{DOMPurify.sanitize(item.Data.Title)}</h5></div>
                    {isNotAnImportedCourse && <div className="list-right marginTop-0-imp">
                      {this.state.spinnerFlag[item.Data.Id] &&
                        <div className={`ms-loading ms-LessonLoading lessoncardspinner` + item.Data.Id}>
                          <Spinner size={SpinnerSize.large} ariaLive='assertive' />
                          <span className={`lessonProgress lessonId` + item.Data.Id}></span>
                        </div>
                      }
                      <IconButton
                        styles={iconStyles}
                        iconProps={{ iconName: 'Delete' }}
                        title={translate('DeleteLesson')}
                        ariaLabel="Delete lesson"
                        onClick={((e) => this.DeleteCourseItem(e, item))}
                        data-automation-id="course-lesson-delete-iconbtn"
                      />
                    </div>}
                  </div>
                }
                {showEditCard && (item.Data.Id == this.state.activelessonId) &&
                  <div className="list-content edit-lessoncontainer" onClick={(e) => this.childClick(e)}>
                    <CourseCardComponent
                      isEditCard={true}
                      lessonNameRef={this.txtLessonName}
                      titleChange={this.handlelessonTitleChange.bind(this)}
                      cancelCard={this.cancelclick}
                      getErrorMessage={this.getErrorMessage}
                      lessonTitle={lessonTitle}
                      imageUploadRef={this.ImageUploadRef}
                      fileInputChange={this.onFileUpload}
                      files={files}
                      externalLinkRef={this.txtExternalLink}
                      externalLinkChange={this.handleExternalTextChange.bind(this)}
                      externalText={externalText}
                      onResolveSuggestions={_onResolveSuggestions}
                      tagPickerChange={_onChange}
                      lessonTags={lessonTags}
                      percentCompleteDescription={percentCompleteDescription}
                      percentComplete={percentComplete}
                      activelessonId={activelessonId}
                      disablesavebutton={disablesavebutton}
                      handleSave={(e) => this.UpdateLesson(item)}
                      hideProgress={hideprogress}
                      contenturl={contenturl}
                      showIsScormZipFile={showIsScormZipFile}
                      isSCORMZipFile={isSCORMZipFile}
                      updateScormFlag={this.updateScormFlag}
                      isProcessing={isProcessing}
                      translate={translate}
                    />
                  </div>
                }
                {item.Data.LessonType === 'Video' && (item.Data.Id == this.state.activelessonId) &&
                  <SubTitleManager
                    lesson={item}
                    courseId={this.state.courseId}
                    UpdateComponentState={this.props.UpdateComponentState}
                    stateForUpdate={this.props.state}
                    translate={translate}
                  />
                }
              </li>
            );
          } else {
            return (
              <li
                data-displayorder={item.DisplayOrder}
                onClick={(e) => isNotAnImportedCourse && this.EditQuiz(item, translate, this.state.answerBlanks)}
                className={`ms-listCard ms-fontColor-black ${isNotAnImportedCourse ? '' : 'imported-lesson-card '}` + (showEditQuizCard ? "not-sortable" : "sortable")}
                style={{ width: this.state.width }}
                key={item.CourseItemId}
                data-prefix={QuizIdPrefix}
                data-itemid={item.Data.QuizData.Id}
                data-activityid={item.CourseItemId}
                draggable={isNotAnImportedCourse}
                onDragStart={() => this.onDragStart(rootindex)}
                onDragOver={(event) => this.onDragOver(event)}
                onDrop={() => this.onDropItem(rootindex)}
              >
                <span className="index ms-font-mi ms-fontColor-white">{rootindex + 1}</span>
                <div className="list-image" aria-label={`${DOMPurify.sanitize(item.Data.QuizData.Title)} ${item.ItemType}`} role="img" tabIndex={0} onKeyDown={(event) => (event.which === 13 || event.keyCode === 13) && this.EditLesson(item)}><img draggable={true} src={item.Data.QuizData.QuizType == "Exam" ? "/Content/images/exam_icon.svg" : "/Content/images/quiz-thumb.png"} alt={translate('QuizThumbnail')} /></div>
                {(item.Data.QuizData.Id != this.state.activekcId) &&
                  <div className="list-content">
                    <div className="list-context">
                      <h5 className="ms-font-m">{item.Data.QuizData.Title} </h5>
                      <span className="label-purple">{item.Data.QuizData.QuizType == "Exam" ? translate('ExamLabel') : translate('PracticeTest')}</span>
                    </div>
                    {isNotAnImportedCourse && <div className="list-right">
                      <IconButton styles={iconStyles} iconProps={{ iconName: 'Delete' }} title={translate('DeleteQuiz')} ariaLabel="Delete assessment" data-automation-id="course-assessment-delete-iconbtn" onClick={((e) => this.DeleteCourseItem(e, item))} />
                    </div>}
                  </div>
                }
                {showEditQuizCard && (item.Data.QuizData.Id == this.state.activekcId) &&
                  <div className="list-quiz-edit" onClick={(e) => this.childClick(e)}>
                    <IconButton className="btn-close" iconProps={{ iconName: 'Cancel' }} title={translate('CancelSmall')} ariaLabel="Cancel" onClick={(() => this.cancelclick())} />
                    <div className="list-assessment-edit">
                      <TextField className="hide" ref={this.StartTimeRef} value={kcData.StartTime} />
                      <TextField className="hide" ref={this.EndTimeRef} value={kcData.EndTime} />
                      {item.Data.QuizData.QuizType == "Exam" &&
                        <div className="ProgressBar">
                          <div className="ms-Grid shuffle-grid" dir="ltr">
                            <div className="ms-Grid-row">
                              <div className="ToggleShuffle ms-Grid-col ms-sm6 ms-md4">
                                <span className="ms-font-m label-progress">{translate('ShuffleQuestions')}</span>
                              </div>
                              <div className="ToggleBtn ms-Grid-col ms-sm6 ms-md8">
                                <Toggle ariaLabel="Shuffle Questions"
                                  checked={item.Data.QuizData.IsShuffleQuestions}
                                  onChange={() => this.CheckExamShuffle(item)}
                                  className="ms-custom-toggle margin-top-small"
                                />
                                <span className="ToggleText font-reset">{item.Data.QuizData.IsShuffleQuestions ? translate('Enabled') : translate('Disabled')}</span>
                              </div>
                              <div className="ms-Grid-col ms-sm3 ms-md3 ms-lg3">
                                <span className="ms-font-m label-max-attempt">{translate('CEMsgMaxNoOfAttempt')}</span>
                              </div>
                              <div className="ms-Grid-col ms-sm2 maxAttemptTxt">
                                <TextField
                                  ref="numOfAttempt"
                                  id="numOfAttempt"
                                  defaultValue={item.Data.QuizData.NumOfAttempts}
                                  validateOnLoad={false}
                                  onGetErrorMessage={this.getNoOfAttemptsErrorMessage}
                                  onChange={(e, value) => this.setState({ noOfAttempts: value, disablesavebutton: false })}
                                  ariaLabel="Maximum allowed attempts"
                                />
                              </div>
                            </div>                               
                          </div>
                          <div className="ms-Grid max-attempt-grid" dir="ltr" >
                            <div className="ms-Grid-row">
                                <div className="ToggleAnswer ms-Grid-col ms-sm6 ms-md4">
                                  <span className="ms-font-m label-progress">{translate('ShowAnswers')}</span>
                                </div>                        
                                <div className="ToggleBtn ms-Grid-col ms-sm6 ms-md4">
                                  <Toggle ariaLabel="Show Answers"
                                    checked={!item.Data.QuizData.IsAnswerCorrectnessHidden}
                                    onChange={(e, value) => this.CheckShowAnswer(item, value)}
                                    className="ms-custom-toggle margin-top-small"
                                  />
                                  <span className="ToggleText font-reset">{!item.Data.QuizData.IsAnswerCorrectnessHidden ? translate('Enabled') : translate('Disabled')}</span>
                                </div> 
                                <div className="ToggleShuffle ms-Grid-col ms-sm6 ms-md4">
                                <span className="ms-font-m label-progress">{translate('ShuffleAnswers')}</span>
                              </div>
                              <div className="ToggleBtn ms-Grid-col ms-sm6 ms-md8">
                                <Toggle
                                  ariaLabel="Shuffle"
                                  checked={isShuffleAnswers}
                                  onChange={(e, value) => this.setState({ isShuffleAnswers: value })}
                                  className=" ms-custom-toggle margin-top-small"
                                />
                                <span className="ToggleText font-reset">{isShuffleAnswers ? translate('Enabled') : translate('Disabled')}</span>
                              </div>                 
                          </div>
                            <div className="ms-Grid-row progressBarRow">
                            <div className="ToggleShuffle ms-Grid-col ms-sm6 ms-md4">
                                <span className="ms-font-m label-progress">{translate('PassingPercentage')}</span>
                              </div>
                              <div className="ToggleBtn ms-Grid-col ms-sm6 ms-md8">
                                <input id="dataValue" value={item.Data.QuizData.PassingPercent} style={{ 'display': 'none' }} />
                                <Slider
                                  min={1}
                                  max={100}
                                  step={1}
                                  defaultValue={item.Data.QuizData.PassingPercent}
                                  showValue={true}
                                  onChange={(value) => this.setState({ progressValue: value, progressCheck: true, disablesavebutton: false })}
                                  ariaLabel="Passing percentage"
                                />
                              </div>
                          </div>
                        </div>
                        </div>
                      }
                      <div className="exam-title-container">
                        <div className="exam-title">
                        <TextField
                          ref={this.txtQuizName}
                          id="txtQuizName"
                          ariaLabel={item.Data.QuizData.QuizType == "Practice"
                            ? "Assessment Title" : "Exam Title"}
                          onChange={this.handleQuizTitleChange.bind(this)}
                          placeholder={item.Data.QuizData.QuizType == "Practice"
                            ? translate('CEQuizTitle') : translate('CEExamTitle')}
                          validateOnFocusOut={true}
                          validateOnFocusIn={true}
                          validateOnLoad={false}
                          underlined
                          required={true}
                          onGetErrorMessage={item.Data.QuizData.QuizType == "Practice"
                            ? this.getQuizErrorMessage : this.getExamErrorMessage}
                          value={quiztitle}
                        />
                        </div>
                        <div className="list-assessment-right">
                          <IconButton onClick={this.openUploadPanel.bind(this)} iconProps={{ iconName: 'CloudUpload' }} title={translate('CEImportCSV')} ariaLabel="Import CSV" />
                          <IconButton
                          title={translate('CEUpdateQuiz')}
                          ariaLabel="Update Assessment"
                          onClick={() => this.SaveQuiz(item.Data.QuizData.QuizType == "Exam" ? 1 : 0)}
                          disabled={disablesavebutton}
                          iconProps={{ iconName: 'Save' }}
                          data-automation-id="update-quiz-btn"
                        />
                        </div>
                   </div>
                      <div className="EditQuestionsRootContainer">
                        {this.state.questions.map((question, index) => <Question updateQuestionType={this.updateQuestionType} updateOptionCheck={this.updateOptionCheck} answerBlanks={this.state.answerBlanks} key={index} questionindex={index + 1} self={this} question={question} setCorrectAnswers={this.setCorrectAnswers} updateSaveButton={this.UpdateSaveButtonStatus} updateExplanationBtnStatus={isShowAnswers} questionTypes = {questionTypes} translate={translate} />)}
                      </div>
                      <div>
                        <DefaultButton styles={addQuestionStyles} text={translate('CEAddAddQuestion')} onClick={this.addQuestionClick} />
                      </div>
                    </div>
                    <div className='quizcard ms-loading hide'>
                      <ClipLoader
                        color={'#0078d4'}
                        loading={true}
                      />
                    </div>
                  </div>
                }
              </li>
            );
          }
        })}
      </ul>
      {showQuizCard &&
        <div id="quizcontainer" className="addList edit ms-fontColor-black quizcontainer" style={{ width: this.state.width }}>
          <div className="assessmentType">
              <span>{translate("PracticeTest")}</span>
              <IconButton className="btn-close" iconProps={{ iconName: 'Cancel' }} title={translate('CancelSmall')} ariaLabel="Cancel" onClick={(() => this.cancelclick())} />
          </div>
          <div className="list-edit">
            <TextField
              ref={this.txtQuizName}
              id="txtQuizName"
              ariaLabel="Assessment Title"
              className="titleText"
              onChange={this.handleQuizTitleChange.bind(this)}
              value={quiztitle}
              placeholder={translate('AssessmentTitle')}
              validateOnFocusOut={true}
              validateOnFocusIn={true}
              validateOnLoad={false}
              underlined
              required={true}
              autoFocus={true}
              onGetErrorMessage={this.getQuizErrorMessage}
            />
            <TextField className="hide" ref="StartTime" />
            <TextField className="hide" ref="EndTime" />
            <div className="QuestionsRootContainer">
              {this.state.questions.map((question, index) => <Question updateQuestionType={this.updateQuestionType} updateOptionCheck={this.updateOptionCheck} key={index} ariaLabel={question} questionindex={index + 1} self={this} question={question} answerBlanks={this.state.answerBlanks} updateSaveButton={this.UpdateSaveButtonStatus} setCorrectAnswers={this.setCorrectAnswers} updateExplanationBtnStatus={true} questionTypes = {questionTypes} translate={translate} />)}
            </div>
            <div>
              <DefaultButton ariaLabel="Add Question" styles={addQuestionStyles} iconProps={{ iconName: "Add" }} text={translate('CEAddAddQuestion')} onClick={this.addQuestionClick} />
            </div>
          </div>
          <div className="list-right">
            <IconButton onClick={this.openUploadPanel.bind(this)} iconProps={{ iconName: 'CloudUpload' }} title={translate('CEImportCSV')} ariaLabel="Import CSV" />
            <IconButton onClick={() => this.SaveQuiz(0)} disabled={disablesavebutton} iconProps={{ iconName: 'Save' }} title={translate('CESaveQuiz')} ariaLabel="Save Assessment" data-automation-id="save-assessment-btn" />
          </div>
          <div className='quizcard ms-loading hide'>
            <ClipLoader
              color={'#0078d4'}
              loading={true}
            />
          </div>
        </div>
      }
      {showAddCard &&
        <div id="lessoncontainer" className="addList edit ms-fontColor-black lessoncontainer" style={{ width: this.state.width }}>
          <CourseCardComponent
            isEditCard={false}
            lessonNameRef={this.txtLessonName}
            titleChange={this.handlelessonTitleChange.bind(this)}
            cancelCard={this.cancelclick}
            getErrorMessage={this.getErrorMessage}
            lessonTitle={lessonTitle}
            imageUploadRef={this.ImageUploadRef2}
            fileInputChange={this.onFileUpload}
            files={files}
            externalLinkRef={this.txtExternalLink}
            externalLinkChange={this.handleExternalTextChange.bind(this)}
            externalText={externalText}
            onResolveSuggestions={_onResolveSuggestions}
            tagPickerChange={_onChange}
            lessonTags={lessonTags}
            percentCompleteDescription={percentCompleteDescription}
            percentComplete={percentComplete}
            activelessonId={activelessonId}
            disablesavebutton={disablesavebutton}
            handleSave={() => this.SaveLesson()}
            hideProgress={hideprogress}
            contenturl={contenturl}
            showIsScormZipFile={showIsScormZipFile}
            isSCORMZipFile={isSCORMZipFile}
            updateScormFlag={this.updateScormFlag}
            translate={translate}
          />
        </div>
      }
      {showExamCard &&
            <div id="quizcontainer" className="addList edit ms-fontColor-black examcontainer" style={{ width: this.state.width }}>
             <div className="assessmentType">
                <span>{translate("ExamLabel")}</span>
                <IconButton className="btn-close" iconProps={{ iconName: 'Cancel' }} title={translate('CancelSmall')} ariaLabel="Cancel" onClick={(() => this.cancelclick())} />
             </div>
              <div className="list-assessment-edit">
                <TextField className="hide" ref="StartTime" />
                <TextField className="hide" ref="EndTime" />
                <div className="ProgressBar">
                  <div className="ms-Grid shuffle-grid" dir="ltr" onClick={(e) => e.stopPropagation()}>
                    <div className="ms-Grid-row">
                      <div className="ToggleShuffle ms-Grid-col ms-sm6 ms-md4">
                        <span className="ms-font-m label-progress">{translate('ShuffleQuestions')}</span>
                      </div>
                      <div className="ToggleBtn ms-Grid-col ms-sm6 ms-md8">
                        <Toggle
                          ariaLabel="Shuffle"
                          checked={isShuffleQuestions}
                          onChange={(e, value) => this.setState({ isShuffleQuestions: value })}
                          className=" ms-custom-toggle margin-top-small"
                        />
                        <span className="ToggleText font-reset">{isShuffleQuestions ? translate('Enabled') : translate('Disabled')}</span>
                      </div>
                      <div className="ms-Grid-col ms-sm3 ms-md3 ms-lg3">
                        <span className="ms-font-m label-max-attempt">{translate('CEMsgMaxNoOfAttempt')}</span>
                      </div>
                      <div className="ms-Grid-col ms-sm4 maxAttemptTxt">
                        <TextField
                          ref="numOfAttempt"
                          id="numOfAttempt"
                          defaultValue={noOfAttempts}
                          validateOnLoad={false}
                          onGetErrorMessage={this.getNoOfAttemptsErrorMessage}
                          onChange={(e, value) => this.setState({ noOfAttempts: value })}
                          ariaLabel="Number of attempts"
                        />
                      </div>
                    </div>
                  </div>
                  <div className="ms-Grid max-attempt-grid" dir="ltr" >
                    <div className="ms-Grid-row">
                      <div className="ToggleAnswer ms-Grid-col ms-sm6 ms-md4">
                        <span className="ms-font-m label-progress">{translate('ShowAnswers')}</span>
                      </div>
                      <div className="ToggleBtn ms-Grid-col ms-sm6 ms-md4">
                        <Toggle
                          ariaLabel="Answers"
                          checked={isShowAnswers}
                          onChange={(e, value) => this.setState({ isShowAnswers: value })}
                          className="ms-custom-toggle margin-top-small"
                        />
                        <span className="ToggleText font-reset">{isShowAnswers ? translate('Enabled') : translate('Disabled')}</span>
                      </div>                   
                    <div className="ToggleShuffle ms-Grid-col ms-sm6 ms-md4">
                        <span className="ms-font-m label-progress">{translate('ShuffleAnswers')}</span>
                      </div>
                      <div className="ToggleBtn ms-Grid-col ms-sm6 ms-md8">
                        <Toggle
                          ariaLabel="Shuffle"
                          checked={isShuffleAnswers}
                          onChange={(e, value) => this.setState({ isShuffleAnswers: value })}
                          className=" ms-custom-toggle margin-top-small"
                        />
                        <span className="ToggleText font-reset">{isShuffleAnswers ? translate('Enabled') : translate('Disabled')}</span>
                      </div>
                    </div>
                    <div className="ms-Grid-row progressBarRow">
                    <div className="ToggleShuffle ms-Grid-col ms-sm6 ms-md4">
                        <span className="ms-font-m label-progress">{translate('PassingPercentage')}</span>
                      </div>
                      <div className="ToggleBtn ms-Grid-col ms-sm6 ms-md8">
                      <input id="dataValue" value={progressValue} style={{ 'display': 'none' }} />
                        <Slider
                          min={1}
                          max={100}
                          step={1}
                          defaultValue={progressValue}
                          showValue={true}
                          onChange={(value) => this.setState({ progressValue: value, progressCheck: true })}
                          ariaLabel="Progress slider bar"
                        />
                      </div>
                     </div>
                   </div>
                </div>
                <div className="exam-title-container">
                  <div className="exam-title">
                  <TextField
                    ref={this.txtQuizName}
                    id="txtQuizName"
                    ariaLabel="Exam Title"
                    className="titleText"
                    onChange={this.handleQuizTitleChange.bind(this)}
                    value={quiztitle}
                    placeholder={translate('AssessmentTitle')}
                    validateOnFocusOut={true}
                    validateOnFocusIn={true}
                    validateOnLoad={false}
                    underlined
                    required={true}
                    autoFocus={true}
                    onGetErrorMessage={this.getExamErrorMessage}
                  />
                  </div>
                  <div className="list-assessment-right">
                    <IconButton onClick={this.openUploadPanel.bind(this)} iconProps={{ iconName: 'CloudUpload' }} title={translate('CEImportCSV')} ariaLabel="Import CSV" />
                    <IconButton onClick={() => this.SaveQuiz(1)} disabled={disablesavebutton} iconProps={{ iconName: 'Save' }} title={translate('CESaveQuiz')} ariaLabel="Save Assessment" data-automation-id="save-exam-btn" />
                  </div>
                </div>
               
                <div className="QuestionsRootContainer">
                  {this.state.questions.map((question, index) => <Question updateQuestionType={this.updateQuestionType} key={index} updateOptionCheck={this.updateOptionCheck} answerBlanks={this.state.answerBlanks} questionindex={index + 1} self={this} question={question} updateSaveButton={this.UpdateSaveButtonStatus} setCorrectAnswers={this.setCorrectAnswers} updateExplanationBtnStatus={isShowAnswers} questionTypes = {questionTypes} translate={translate} />)}
                </div>
                <div>
                  <DefaultButton iconProps={{ iconName: "Add" }} text={translate('CEAddAddQuestion')} styles={addQuestionStyles} onClick={this.addQuestionClick} />
                </div>
              </div>
              <div className='quizcard ms-loading hide'>
                <ClipLoader color={'#0078d4'} loading={true} />
              </div>
            </div>
          }
          <Panel
            className="custom-panel"
            isFooterAtBottom={true}
            closeButtonAriaLabel="Close panel"
            isLightDismiss={true}
            onRenderHeader={this.panelHeader.bind(this, translate('CEBulkUploadQuestions'), translate('CEUploadQuestionsList'))}
            onRenderFooterContent={this.panelFooter.bind(this, this.openUploadPanelDismiss.bind(this), this.uploadCsv.bind(this))}
            isOpen={this.state.uploadPanel}
            onDismiss={this.openUploadPanelDismiss.bind(this)}
            type={PanelType.medium}
            headerTextId="custom-upload-panel"
          >
            <div className="panel-content-body">
              <Dropzone onDrop={this.onCsvDrop.bind(this)} accept=".csv" className="panel-upload-icon ms-table-middle ms-fontColor-neutralTertiary ms-textAlignCenter">
                <Icon iconName='CloudUpload' className='ms-IconExample ms-fontSize-su' />
                <span aria-describedby="uploadbtn">{translate('ClickBrowserButton')}</span>
                <span aria-describedby="uploadbtn" className="btn-custom-default ms-bgColor-neutralLighter ms-fontColor-neutralPrimary">{translate('Upload')}</span>
                <ul className="fileuploadlist">
                  {this.state.csvfiles.map((f, fileindex) => <li key={fileindex}>{f.name} </li>)}
                </ul>
              </Dropzone>
              <h5 className="panel-txtBottom ms-fontColor-neutralTertiary ms-font-m"> {translate('Click')} <a role={translate("button")} aria-label="Click here to download sample CSV" href={csvQuiz}> {translate('Here')} </a>{translate('DownloadSampleCsv')}</h5>
            </div>
          </Panel>
          <ConfirmDialog confirmDialogProp={this.state.confirmLessonDialog} title={translate('DeleteConfirmation')} dismissDialog={this.dismissLessonDialog.bind(this)} saveDialog={this.confirmLessonDialog.bind(this)} />
          <ConfirmDialog confirmDialogProp={this.state.confirmDialog} title={translate('WebUrlConfirm')} dismissDialog={this.dismissDialog.bind(this)} saveDialog={this.confirmDialog.bind(this)} />
        </div>
    )
  }
}

export default ListView;