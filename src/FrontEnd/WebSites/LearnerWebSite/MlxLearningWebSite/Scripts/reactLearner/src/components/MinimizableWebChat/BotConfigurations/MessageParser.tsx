class MessageParser {
  actionProvider: any;
  constructor(actionProvider: any) {
    this.actionProvider = actionProvider;
  }

  parse(message: any) {
    const lowerCaseMessage = message.toLowerCase();
    const greetings = new Set(["hi", "hey", "hello", "hello there", "hey there", "hi there"]);
    const letters = new Set(["a", "b", "c", "d"]);
  
    if (greetings.has(lowerCaseMessage)) {
      this.actionProvider.greet();
    } 
    else if (letters.has(lowerCaseMessage)) {
      this.actionProvider.getCorrectAnswer()
      this.actionProvider.getQuestions();
    } 
    else {
      this.actionProvider.getAnswer(message);
    }
  }  
}

export default MessageParser;