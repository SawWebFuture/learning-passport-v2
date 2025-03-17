import Alert from 'react-s-alert';
import { trackException } from './AppInsighthelper.jsx';
import { CheckHtmlEmpty, SetQuestionContentAnchorTarget } from "./HtmlHelper.jsx";
import { Html5Entities as Entities } from 'html-entities';
import { optionImageUploader } from '../utilities/imageUploader.jsx';
import { AppConfig, TrueOrFalseQuestionTypeId , FillInTheBlanksQuestionTypeId, ExactAnswer, ContainsAnswer, OpenEntry, True, False } from '../utilities/constants';
import { toastHelper, toastType} from './toastHelper.jsx';
const entities = new Entities();

export function AddQuestionToBank(courseId, self, QuizType, passingValue, isShuffleQuestions, isShowAnswers, isShuffleAnswers) {
    var questionIds = [];
    var quiztitle = $.trim(self.txtQuizName.current.props.value);
    var quizNoOfAttempts = $.trim(self.state.noOfAttempts);
    if (quiztitle.trim() == "") {
        $("#txtQuizName").focus();
        return false;
    }
    if (quizNoOfAttempts.trim() == "" || quizNoOfAttempts.trim() < 1) {
        $("#numOfAttempts").focus();
        return false;
    }
    var questionslist = [];    
    var questionsCont = $(".QuestionsContaniner");
    for (var i = 0; i < questionsCont.length; i++) {
        self.state.questions[i].AnswerOptions.map(option => {            
            !option.imgUrl && option.text === "" ?
                option.isValid = false
                : option.isValid = true;        
            return option;
        });      
                 
        self.setState({ questions: self.state.questions });
        var questionindex = i;
        var currentquestion = questionsCont[i];
        var currentQuesRef = $(currentquestion);
        var questionobject = currentQuesRef.find(".html-editor");
        var questionId = currentQuesRef.find('.questionId').find('input[type=text]').val();
        let questionText = "";
        let fillBlankContent = currentQuesRef.find('.lean-rooster')[0].innerText;

        if(self.state.questions[i].QuestionTypeId === FillInTheBlanksQuestionTypeId) {
            const blankLength = currentQuesRef.find('.fillBlankOuterDiv').length;
            for(var blank=0; blank< blankLength; blank++){
                fillBlankContent = fillBlankContent.replace(self.props.translate('BlankFieldNumber', {0 : blank + 1}), '|');
            }
           questionText = fillBlankContent;
           if(!questionText.includes('|')) {
               return false;
           }          
        } else {
           questionText = self.state.questions[i].QuestionContent; 
        }
        
        let questionmodel = {};     
        let fillBlankCorrectAnswers = [];   
        let fillBlankInfo = []; 
        if (CheckHtmlEmpty(questionText)) {
            questionobject[0].firstElementChild.scrollIntoView();                                 
            return;
        }
        questionText = SetQuestionContentAnchorTarget(questionText);        
        var answerOptions = [];
        var answerExplanations = [];
        
        var correctAnswers = self.state.questions[i].QuestionTypeId === 1 ? self.state.questions[i].Answer.correctAnswers : [];
        var fillInTheBlanksList = currentQuesRef.find('.blankFieldValuesContainer .fill-blank-text').find('input[type=text]');
        var matchType = currentQuesRef.find('.blankFieldValuesContainer .match-criterion-dropdown').find('.ms-Dropdown-title');
        var optionslist = currentQuesRef.find('.option-container .quizoptiontext').find('input[type=text]');      
        if(self.state.questions[i].QuestionTypeId != FillInTheBlanksQuestionTypeId){
            for (var option = 0; option < optionslist.length; option++) {
                var optionindex = option;
                const optionImgUrl = self.state.questions[i].AnswerOptions[optionindex].imgUrl ? self.state.questions[i].AnswerOptions[optionindex].imgUrl : '';
                const optionBlobUrl = optionImgUrl.startsWith('blob:') ? optionImageUploader(self.state.questions[i].AnswerOptions[optionindex].file) : optionImgUrl;
                const optionImgFileName = self.state.questions[i].AnswerOptions[optionindex].imgFileName ? 
                    self.state.questions[i].AnswerOptions[optionindex].imgFileName.lastIndexOf('.') !== -1 ?
                        self.state.questions[i].AnswerOptions[optionindex].imgFileName.substring(0, self.state.questions[i].AnswerOptions[optionindex].imgFileName.lastIndexOf('.')) :
                        self.state.questions[i].AnswerOptions[optionindex].imgFileName : '';
                if ($(optionslist[option]).val().trim() == "" && !optionImgUrl) {
                    $(optionslist[option]).focus();
                    return false;
                }
                else {
                    const formattedOption = optionBlobUrl !== '' 
                        ? AppConfig.optionHtmlWrapper(optionBlobUrl, optionImgFileName, entities.encode($(optionslist[option]).val()))
                        : $(optionslist[option]).val();
                    answerOptions.push(formattedOption);               
                }
    
                
                if($("#answerExp" + (questionindex + 1) + optionindex).length > 0){
                    answerExplanations.push($("#answerExp"+ (questionindex + 1) + optionindex).val());
                } else{
                    answerExplanations.push("");
                }

                
                if (answerOptions.length === 0) {
                    return false;
                }

                const isOptionSelected = $("input[name='quizoption" + parseInt(questionindex + 1) + "']:checked").length;
                if(isOptionSelected === 0) {
                    $(".lblmarkcorrectanswer" + (questionindex)).removeClass('hide');
                    return false;
                }

                if (correctAnswers.length == 0 && $(optionslist[option]).parents(".option-container").find("input[name='quizoption" + (questionindex + 1) + "']:checked").length > 0) {
                   if(self.state.questions[i].QuestionTypeId !== 4) {
                     correctAnswers.push(optionindex + 1);
                   } else {
                     correctAnswers.push($(optionslist[option]).val());
                   }
                } 
                
             

                  questionmodel = {
                    questionId: questionId,
                    questionTitle: questionText,
                    answerOptions: answerOptions,
                    answerExplanations : answerExplanations,
                    correctAnswers: correctAnswers,
                    QuestionTypeId: self.state.questions[i].QuestionTypeId,
                    fillBlankInfo: null
                }
            }          
        } else {
           for(var blankField = 0; blankField < fillInTheBlanksList.length; blankField++ ) {
            
            const matchCriterion =  self.props.translate("ExactAnswers") == $(matchType[blankField])[0].innerText ? ExactAnswer : ContainsAnswer;
            const answers = $(fillInTheBlanksList[blankField]).val();           
            if(matchCriterion === ExactAnswer && answers.includes(';')) {
                return false;
            } 

            if(answers === ''){
                $('#label-missing-answer' + parseInt(blankField + 1, 10)).removeClass('hide');
                return false;
            }
            
            const fillBlankAnswers = [];
            fillBlankAnswers.push(answers);

                 fillBlankCorrectAnswers.push({
                     "blankId": blankField + 1,
                     "answers": fillBlankAnswers
                 });
   
                 fillBlankInfo.push({
                    "blankId": blankField + 1,
                    "blankType": OpenEntry,
                    "matchCriterion":  matchCriterion
                 });

                 if($("#blankExp" + (questionindex + 1) + blankField).length > 0){
                    answerExplanations.push({
                       "blankId": blankField + 1,
                       "explanation": $("#blankExp"+ (questionindex + 1) + blankField).val()}
                    );
                } 
                
                  questionmodel = {
                      questionId: questionId,
                      questionTitle: questionText,
                      answerOptions: "",
                      answerExplanations : answerExplanations,  
                      correctAnswers: fillBlankCorrectAnswers,
                      fillBlankInfo: fillBlankInfo,
                      QuestionTypeId: self.state.questions[i].QuestionTypeId,
                  }
           }
        }
        questionslist.push(questionmodel);
    }

    if (questionslist.length > 0) {
        $(".quizcard.ms-loading").removeClass('hide');
        self.setState({ disablesavebutton: true });
        self.props.disablepublishbutton(true);
        var ErrorResult = false;
        $.each(questionslist, function (i, question) {
            var quizPrivateCheckBox = false;
            var shuffleAnswersCheckBox = isShuffleAnswers;

            if (!ErrorResult) {
                $.ajax({
                    type: "POST",
                    url: "/api/v1/EditCourse/" + courseId + "/Question/" + question.questionId,
                    contentType: 'application/json',
                    async: false,
                    dataType: 'json',
                    data: JSON.stringify({
                        type: question.QuestionTypeId,
                        content: question.questionTitle.split("\n").join("<br />"),
                        answerOptions: question.QuestionTypeId !== FillInTheBlanksQuestionTypeId ? JSON.stringify({ answerOptions: question.answerOptions }): "",
                        answer:  self.state.questions[i].QuestionTypeId === 4 ? JSON.stringify({ correctAnswers: question.correctAnswers.toString() }) : JSON.stringify({ correctAnswers: question.correctAnswers }),
                        comments: question.QuestionTypeId !== TrueOrFalseQuestionTypeId ? JSON.stringify({ answerExplanations: question.answerExplanations }) : "",
                        additionalInfo: question.QuestionTypeId === FillInTheBlanksQuestionTypeId ? {fillBlankInfo : question.fillBlankInfo}: null,
                        isShuffleAnswers: shuffleAnswersCheckBox,
                        IsAnswerCorrectnessHidden: !isShowAnswers,
                        isPrivate: quizPrivateCheckBox,
                        weightage: 1,
                        tags: ''
                    }),
                    headers: window.AntiforgeryHeader,
                    success: function (data) {
                        var questionId = data;
                        questionIds.push(questionId);
                    },
                    error: function (err) {
                        trackException(err, 'AddQuestionToBank');
                        ErrorResult = true;
                        $(".quizcard.ms-loading").addClass('hide');
                        self.setState({ disablesavebutton: false });
                        self.UpdatePublishButtonStatus();
                        toastHelper(self.props.translate('CEErrorSavingQuestion'),toastType.error);
                    }
                });
            }
        });

        if (questionIds.length > 0) {
            AddCourseQuizItems(courseId, self, questionIds, quiztitle, QuizType, passingValue, isShuffleQuestions, isShowAnswers);
        }
    }
    else {
        Alert.error(self.props.translate('CEAddQuestionsToQuiz'));
        return;
    }
};

export function AddCourseQuizItems(courseId, self, questionIds, quiztitle, QuizType, passingValue, isShuffleQuestions, isShowAnswers) {
    var startTime = "";
    var endTime = "";
    if (self.state.activekcId && self.state.activekcId > 0) {
        startTime = new Date(self.StartTimeRef.current.props.value).toISOString();;
        endTime = new Date(self.EndTimeRef.current.props.value).toISOString();
    }
    else {
        startTime = new Date().toISOString();
        var currentDate = new Date();
        currentDate.setFullYear(currentDate.getFullYear() + 1);
        endTime = currentDate.toISOString();
    }
    var isCertificationKc = false;   
    $.ajax({
        type: "POST",
        url: "/api/v1/EditCourse/" + courseId + "/KC",
        contentType: 'application/json',
        data: JSON.stringify({
            Id: self.state.activekcId,
            Title: quiztitle,
            TotalScore: 100,
            StartTime: startTime,
            EndTime: endTime,
            IsCertificationKc: isCertificationKc,
            IsShuffleQuestions: isShuffleQuestions,
            IsAnswerCorrectnessHidden: !isShowAnswers,
            QuizType: QuizType,
            PassingPercent: QuizType == 1 ? passingValue : 0,
            NumOfAttempts: QuizType == 1 ? self.state.noOfAttempts : 2147483647
        }),
        headers: window.AntiforgeryHeader,
        success: function (postResult) {
            $.ajax({
                type: "POST",
                url: "/api/v1/EditCourse/" + courseId + "/KC/" + parseInt(postResult).toString().substring(1) + "/Questions",
                contentType: 'application/json',
                data: JSON.stringify({ questionIdsString: questionIds.join(','), removeOldQuestions: true }),
                headers: window.AntiforgeryHeader,
                success: function (postResult) {
                    $(".quizcard.ms-loading").addClass('hide');                    
                    self.props.UpdateComponentState(self.props.state);
                    toastHelper(self.props.translate('CEQuizSaved'),toastType.success);
                },
                error: function (err) {
                    $(".quizcard.ms-loading").addClass('hide');
                    self.setState({ disablesavebutton: false });
                    self.UpdatePublishButtonStatus();
                    toastHelper(self.props.translate('CEErrorSavingQuiz'),toastType.error);
                }
            });
        },
        error: function (err, msg) {
            trackException(err, 'AddCourseQuizItems');
            $(".quizcard.ms-loading").addClass('hide');
            self.setState({ disablesavebutton: false });
            self.UpdatePublishButtonStatus();
            toastHelper(self.props.translate('CEErrorSavingQuiz'),toastType.error);
        }
    });
}

export function PostQuestionsFromCsv(fileRef, self) {
    if (fileRef) {
        var fileUpload = fileRef.name;
        if (fileUpload.toLowerCase().lastIndexOf(".csv") == -1) {
            Alert.error(self.props.translate('CEUploadFileWithCSV'));
            return false;
        }

        var uploadFile = new FormData();

        //This condition is to avoid crashing the browser by uploading large files.
        if (parseInt(fileRef.size) / 1024 / 1024 > 50) {
            Alert.error(self.props.translate('CEErrorCSVUpload'));
            return false;
        }

        uploadFile.append("CsvDoc", fileRef);
        $.ajax({
            url: "/api/v1/EditCourse/Questions?source=CSV",
            contentType: false,
            processData: false,
            data: uploadFile,
            type: 'POST',
            headers: window.AntiforgeryHeader,
            success: function (data, textStatus, jqXHR) {
                if (data && data.Error) {
                    self.openUploadPanelDismiss();
                    Alert.error(data.Error);
                    return false;
                }

                if (data.Count > 0 && data.Questions.length > 0) {
                    var csvquestions = self.state.questions.filter(i => ((i.Id != -1) && (i.AnswerIndex != -1)));
                    $.each(data.Questions, function (index, question) {
                        try{
                            JSON.parse(question.AnswerOptions);
                        }catch(ex){
                            question.AnswerOptions = JSON.parse(JSON.stringify(question.AnswerOptions).replace(/\\t/g, "\\\\t"));
                        }
                        try{
                           JSON.parse(question.Answer);                
                        }catch(ex){
                            question.Answer = JSON.parse(JSON.stringify(question.Answer).replace(/\\t/g, "\\\\t"));
                        }
                        
                        try{
                            JSON.parse(question.AnswerComments);
                        }catch(ex){
                            question.AnswerComments = JSON.parse(JSON.stringify(question.AnswerComments).replace(/\\t/g, "\\\\t"));
                        }
                      
                        // Only textual content can be uploaded via CSV file for option
                        const optionsList = question.AnswerOptions.length > 0 ? JSON.parse(question.AnswerOptions).answerOptions : [];
                        const answerExplanation = question.AnswerComments.length > 0 ? JSON.parse(question.AnswerComments).answerExplanations : [];
                        const answerIndex = (question.Answer.length > 0 ? JSON.parse(question.Answer).correctAnswers[0] : -1);
                        let options = optionsList.map((option, index) => {
                            const answerObject = {
                                imgUrl: null,
                                file: null,
                                isValid: true,
                                imgFileName: null,
                                text: option,
                                answerExplanations: answerExplanation[index],
                                showExplanation: answerExplanation[index] ? true :false                             
                            }
                            return Object.assign({}, answerObject);
                        });
                                         
                        
                        var object = {
                            QuestionTypeId: question.QuestionTypeId,
                            Answer: JSON.parse(question.Answer),
                            Id: question.QuestionId,
                            QuestionContent: question.QuestionContent,
                            AnswerOptions: options,
                            AnswerIndex: answerIndex,
                            blankValues: [],
                            answerBlanks: [],
                            AdditionalInfo: question.QuestionTypeId === 3 ? JSON.parse(question.AdditionalInfo).fillBlankInfo : "",
                            AnswerExplanation: question.AnswerComments.length > 0 ? JSON.parse(question.AnswerComments).answerExplanations : []
                        }

                        if(question.QuestionTypeId === 3){
                            const questionBlank = question.QuestionContent.split('|');
                            if(object.AdditionalInfo.length > 0){
                            for(var blank = 0; blank < object.AdditionalInfo.length; blank++){                            
                                 object.blankValues.push(self.props.translate("BlankFieldNumber", {0 : blank + 1}));
                                 object.answerBlanks.push({ 
                                     text: "", 
                                     imgUrl: null, 
                                     file: null, 
                                     isValid: true, 
                                     imgFileName: null, 
                                     answerExplanations: (blank + 1) <= object.AnswerExplanation.length ? object.AnswerExplanation[blank].explanation : [], 
                                     showExplanation: (blank + 1) <= object.AnswerExplanation.length ? object.AnswerExplanation[blank].explanation !== "" : false, 
                                     matchCriterion : object.AdditionalInfo[blank].matchCriterion, answers: object.Answer.correctAnswers[blank].answers.join(';') });                              
                               }
                            }       
                        }   
                        csvquestions.push(object);
                    });
                    self.setState({ questions: csvquestions.sort((a,b) => a.Id - b.Id)});
                    self.openUploadPanelDismiss();
                    Alert.success(self.props.translate('QuestionsImportedSuccessfully'));
                }
                else {
                    self.openUploadPanelDismiss();
                }
            },
            error: function (jqXHR, textStatus, error) {
                trackException(error, 'PostQuestionsFromCsv');
                if (jqXHR && jqXHR.responseJSON) {
                    Alert.error(jqXHR.responseJSON.Reason);
                }
            }
        });
        return false;
    }
    Alert.error(self.props.translate('CEUploadFileWithCSV'));
    return false;
}

export const addQuestionStyles = {
    root: {
        backgroundColor: '#51197B',
        color: "#FFF",
        '&.ms-Button:hover': {
            backgroundColor: '#51197B',
            color: "#FFF",
        }
    }
};

export const toggleStyles = {
    root: {
      backgroundColor: "#ECECEC",
      "&.question-type-toggle": {
        margin: "5px -15px 15px -15px",
        "padding": "0px 15px",
        ".ms-Toggle-label": {
          "font-weight": 400,
          color: "#444"
        },
        ".ms-Toggle-background": {
          "border-color": "#444",
        },
        '.ms-Toggle-stateText': {
          display: 'none',
        }
      },
      "&.is-checked": {
        ".ms-Toggle-background": {
          "border-color": "#3793DC"
        }
      }
    }
  };

  export const deleteIconStyles = {
      root: {
        position: "absolute",
        top: "20px",
        right:"17px",
        width: "20px",
        height: "22px",
        color: "#4A2378",
        "&.deleteIcon": {
          '.ms-Icon': {
              "font-size":"20px"
          }
        }
      }
  }

  export const dropDownStyles = {
    root: {
      "display": "inline-block",
      position: "absolute",
      right: "56px",
      top: "16px",
      marginBottom: "16px",
      "&.question-type-dropdown": {
        ".ms-Dropdown-label": {
          "display": "inline-block",
          "font-weight": 400,
          "position": "absolute",
          "top": "1px",
          "width": "199px",
          "right": "153px"
        },
        '.ms-Dropdown': {
          display: "inline-block",
          width: "252px",
          height: "31px"
        }
      }
    }
  };

  export const blankFieldStyles = {
    display: "inline-block",
    width: "168px",
    position: "absolute",
    bottom: "0px",
    left: "136px",
    float: "left",
     '&.match-criterion-dropdown':{
       '.ms-Dropdown' : { 
           display: "inline-block",
            width: "168px",
            position: "absolute",
            bottom: "0px",
            left: "136px",
            float: "left"
      }
    }
};

export const fillBlankToolTip = {
    root: {
        cursor: 'pointer'
    }
};