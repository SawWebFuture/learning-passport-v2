
import { IPostQuizAnswerResponse } from "../api/models";
import { AppConfig } from "../config/appConfig";
import { IQuestion, IQuizItem, QuizType } from "../redux/lesson/models";
import { IAnswer } from "../redux/quiz/model";

export const arrayCompare = (_arr1: any, _arr2: any) => {
  if (
    !Array.isArray(_arr1)
    || !Array.isArray(_arr2)
    || _arr1.length !== _arr2.length
    ) {
      return false;
    }

  const arr1 = _arr1.concat().sort();
  const arr2 = _arr2.concat().sort();
  
  for (let i = 0; i < arr1.length; i++) {
      if (arr1[i] !== arr2[i]) {
          return false;
       }
  }
  
  return true;
};


export const enum QuestionTypes {
  MultiChoiceQuestionTypeId = 1,
  SingleChoiceQuestionTypeId = 2,
  FillInTheBlanksQuestionTypeId = 3,
  TrueOrFalseQuestionTypeId = 4
}

export const _isUserAnswerCorrect = (answer: any, userAnswer: string, matchCriterion: number) : boolean => {
  const correctAnswer = answer.answers[0];
   if(matchCriterion === 0) {
     return correctAnswer === userAnswer;
   } else {
     const currentCorrectAnswer = correctAnswer.toLowerCase().split(';').map((answer: string) => answer.trim()).filter((ele: string) => ele !== "");
     return currentCorrectAnswer.includes((userAnswer !== "" && userAnswer !== undefined) ? userAnswer.trim().toLowerCase() : "");
   }
}

export const getAssessmentResult = (quiz: IQuizItem, submittedAnswers: IAnswer[], quizResponse?: IPostQuizAnswerResponse) => {
  let isComplete = true;
  let score = 0;
  let bestScore = 0;
  
  if (!quiz.Data.QuizData.IsAnswerCorrectnessHidden) {
    const questionMap = quiz.Data.Questions.reduce((acc: { [key: string]: IQuestion }, curr: IQuestion) => {
      return {
        ...acc,
        [curr.Id]: curr
        };
    }, {});
    
    score = submittedAnswers.reduce((acc: number, answer: IAnswer) => {
      if (questionMap[answer.QuestionId] && questionMap[answer.QuestionId].Answer) {
        let correctAnswer: number[] = [];
        if(questionMap[answer.QuestionId].QuestionTypeId === QuestionTypes.TrueOrFalseQuestionTypeId) {
          correctAnswer.push(JSON.parse(questionMap[answer.QuestionId].Answer).correctAnswers);
        } else{
          correctAnswer = JSON.parse(questionMap[answer.QuestionId].Answer).correctAnswers;
        }

        if (questionMap[answer.QuestionId].QuestionTypeId !== QuestionTypes.FillInTheBlanksQuestionTypeId) {
          if(questionMap[answer.QuestionId].QuestionTypeId !== QuestionTypes.TrueOrFalseQuestionTypeId) {
            if(arrayCompare(correctAnswer, answer.SelectedAnswersIndex.split(',').map(Number))) {
              score += 1;
            } 
          } else{
              if(correctAnswer[0] === JSON.parse(questionMap[answer.QuestionId].AnswerOptions).answerOptions[parseInt(answer.SelectedAnswersIndex, 10)-1]) {
                score += 1;
            }
          }
         
        } else {
          const correctAnswers: string[] = JSON.parse(questionMap[answer.QuestionId].Answer).correctAnswers;
            const isCorrect = correctAnswers.map((item: any, count: number) => {
               const matchCriterion = JSON.parse(questionMap[answer.QuestionId].AdditionalInfo).fillBlankInfo[count].matchCriterion;  
               //Checks if all the blanks have been filled by the user for a fill in the blanks question
               return _isUserAnswerCorrect(item, answer.Answer !== AppConfig.skippedAnswer ? answer.Answer.split(',')[count] : "", matchCriterion);
            });        
           const _isCorrectAnswer = isCorrect.every((x: boolean) => x === true);
           if(_isCorrectAnswer) {
             score += 1;
           }
        } 
      }
      return score;
    }, 0);
  }

  if (quiz.Data.QuizData.QuizType === QuizType.Practice) {
    isComplete = true;           
    score = (score / submittedAnswers.length) * 100;    
  } else {  
    if (quizResponse) {
      score = (quizResponse.TotalCorrectAnswers / submittedAnswers.length) * 100;
      bestScore= parseFloat(quizResponse.BestScore);
    }
    else {
      score = (score / submittedAnswers.length) * 100;
      bestScore = Math.max(quiz.Data.QuizData.Score, score);
    }
    isComplete = score >= quiz.Data.QuizData.PassingPercent;
  }
 
  return {
    isComplete,
    score,
    bestScore
  }
}