import { IQuizState } from './model';
import { AppActions } from '../models';
import { ActionTypes } from '../actionTypes';
import { IQuizInfo } from '../lesson/models';

const inital: IQuizState = {
  quizData: undefined,
  showSummary: false,
  getRequest: {
    loading: false,
    completed: false,
    error: undefined
  },
  postRequest: {
    loading: false,
    completed: false,
    error: undefined
  },
  answers: {},
  assessmentSummary: {
    bestScore : undefined,
    score : undefined,
    isCompleted: undefined
  }
};

const quizReducer = (state: IQuizState = inital, action: AppActions): IQuizState => {
  switch(action.type) {
    case ActionTypes['@quiz/SET_QUIZ_DATA']:
      return {
        ...state,
        showSummary: false,
      };
    case ActionTypes['@quiz/GET_QUIZ_DATA_REQUEST']:
      return {
        ...state,
        getRequest: {
          loading: true,
          completed: false,
          error: undefined
        },
        quizData: undefined,
        showSummary: false
      };
    case ActionTypes['@quiz/GET_QUIZ_DATA_RECIEVE']:
      return {
        ...state,
        getRequest: {
          loading: false,
          completed: true,
          error: undefined
        },
        quizData: {
          QuizData: action.payload.response.m_Item1 as IQuizInfo,
          Questions: action.payload.response.m_Item2
        }
      };
    case ActionTypes['@quiz/GET_QUIZ_DATA_ERROR']:
      return {
        ...state,
        getRequest: {
          loading: false,
          completed: true,
          error: action.payload.error
        },
        quizData: undefined
      };
    case ActionTypes['@quiz/POST_QUIZ_ANSWERS_REQUEST']:
      return {
        ...state,
        postRequest: {
          loading: true,
          completed: false,
          error: undefined
        }
      };
    case ActionTypes['@quiz/POST_QUIZ_ANSWERS_RECIEVE']:
      return {
        ...state,
        showSummary: true,
        postRequest: {
          loading: false,
          completed: true,
          error: undefined
        },
        assessmentSummary: {
          bestScore : action.payload.bestScore,
          score : action.payload.score,
          isCompleted: action.payload.isCompleted
        }
      };
    case ActionTypes['@quiz/POST_QUIZ_ANSWERS_ERROR']:
      return {
        ...state,
        showSummary: false,
        postRequest: {
          loading: false,
          completed: true,
          error: action.payload.error
        }
      };
    case ActionTypes['@quiz/UPDATE_QUIZ_ANSWERS']:
      return {
        ...state,
        answers: {
          ...state.answers,
          [action.payload.quizId]: {
            answers: action.payload.answers,
            isComplete: action.payload.isComplete
          }
        }
      };
    default:
      return state;
  }
};

export default quizReducer;