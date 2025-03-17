import { IQuizData, IQuestion } from '../lesson/models';
import { AjaxError } from 'rxjs/ajax';

export interface IAnswer {
  QuestionId: number;
  Answer: string;
  FillBlankAnswers: any;
  SelectedAnswersIndex: string;
}

export interface IBlankAnswer {
  blankId: string;
  answer: string;
}

export interface IQuizState {
  quizData?: IQuizData;
  showSummary: boolean;
  getRequest: {
    loading: boolean;
    completed: boolean;
    error?: AjaxError;
  };
  postRequest: {
    loading: boolean;
    completed: boolean;
    error?: AjaxError;
  };
  answers: {
    [key: string]: {
      answers: IAnswer[];
      isComplete: boolean;
    };
  };
  assessmentSummary: {
    bestScore?: number;
    score?: number;
    isCompleted?: boolean;
  };
}

export interface IQuestionSummary {
  question: IQuestion;
  userAnswer: IAnswer;
}

export interface IOption {
  optionName: string;
  optionId: string;
}

export interface IAssesment {
  percentage: number;
  correct: IQuestionSummary[];
  incorrect: IQuestionSummary[];
  skipped: IQuestionSummary[];
  passed: boolean;
}

export interface IAssessmentSummary {
  bestScore?: number;
  score?: number;
  isCompleted?: boolean ;
}