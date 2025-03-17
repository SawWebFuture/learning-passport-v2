import { cloneDeep } from 'lodash';
import { trackException } from '../../../utils/AppInsightHelper';
import { translate } from '../../../utils/TranslationsHelper';
import { apiConstants } from '../../../config/apiConstants';
class ActionProvider {
  createChatBotMessage: any;
  setState: any;
  constructor(createChatBotMessage: any, setStateFunc: any) {
    this.createChatBotMessage = createChatBotMessage;
    this.setState = setStateFunc;
  }

  greet() {
    const greetingMessage = this.createChatBotMessage(
      translate("StudyBuddyBotWelcomeText")
    );
    this.updateChatbotState(greetingMessage);
  }

  getQuestions = async (lowerCaseMessage: any) => {
    let question;
    const courseRegex = /\/course\/(\d+)/;
    const itemRegex = /\/item\/(\d+)/;

    const courseId = window.location.href.match(courseRegex)[1];
    const itemId = window.location.href.match(itemRegex)[1];

    const res = await fetch('/api/v1/qna', {
      method: 'POST',

      headers: {
        'Content-Type': 'application/json; charset=utf-8',
        RequestVerificationToken: GetUserInfo().authToken,
      },
      body: JSON.stringify({
        'courseItemId': itemId,
        'courseId': courseId
      }),
    });

    if(res.status == 200) {
      const { questions } = await res.json();
      sessionStorage.setItem("rightAnswer", JSON.stringify(questions[0].answer));
      question = `${questions[0].question}\n\nA. ${questions[0].distractors[0]}\n\nB. ${questions[0].answer}\n\nC. ${questions[0].distractors[1]}\n\nD. ${questions[0].distractors[2]}\n\nType the right answer option. E.g A`;
      const q = cloneDeep(question);
      const message = this.createChatBotMessage(q);
      this.updateChatbotState(message);
    }
    else {
      const message = this.createChatBotMessage(translate("AssessYourselfError"));
      this.updateChatbotState(message);
    }
  };
  getCorrectAnswer=()=>{
    const correctAnswer = JSON.parse(
      sessionStorage.getItem("rightAnswer") || ""
    );
    if(correctAnswer){
    const message = this.createChatBotMessage(translate("CorrectAnswer",{0 : correctAnswer}) as string);
    this.updateChatbotState(message);
    }
  }

  handleDefault = () => {
    const message = this.createChatBotMessage(
      translate("StudyBuddyInternalError"),
      {}
    );
    this.updateChatbotState(message);
  };

  updateChatbotState(message: any) {
    this.setState((prevState: { messages: any }) => ({
      ...prevState,
      messages: [...prevState.messages, cloneDeep(message)],
    }));
  
    // Retrieve the existing messages array from session storage and parse it into a JavaScript array
    const existingMessages = JSON.parse(
      sessionStorage.getItem("messages") || "[]"
    );

    // Append the new message to the existing messages array
    if (message.message != undefined)
    {
      existingMessages.push(message.message);
    }
    else if (message != undefined && message.toString() !== undefined) {

      existingMessages.push(message.toString());
    }

    // Store the updated messages array back into session storage
    sessionStorage.setItem("messages", JSON.stringify(existingMessages));
  }
  
  handleAskQuestion =async(query:any)=>{
    const message = this.createChatBotMessage(translate("AskQuestion"));
    this.updateChatbotState(message);
    this.resetQuestionAnswers()
  }

  resetQuestionAnswers=async()=>{
    const res = await fetch(apiConstants.resetChatBotQuestion(), {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json; charset=utf-8',
        RequestVerificationToken: GetUserInfo().authToken,
      },
    })
    .catch((error)=>{
      trackException(error.toString(), "UNABLE_TO_RESET_QUESTIONS");
    })
  }

  getAnswer = async (query: any) => {
    this.setState((state: any) => ({ ...state, askADoubtQuery: query}));
    const msg = this.createChatBotMessage(translate("StudyBuddyPleaseWaitMessage"), { widget: "askADoubtResponse" });
    this.updateChatbotState(msg);
  };
}

export default ActionProvider;
