import React, { useState } from 'react';
import { NavLink, useHistory } from 'react-router-dom';
import DOMPurify from 'dompurify';
import { Translation, Trans as Translate } from 'react-i18next';
import {
  ExamQuestionCount,
  ExamRule,
  ExamRuleText,
  ExamRulesList,
  ExamStartActions,
  ExamStartHeading,
  ExamStartImage,
  ExamStartSubHeading,
  PracticeQuizSubHeading,
  dialogBoxStyle,
} from './styles';
import { IQuizData, QuizType } from '../../redux/lesson/models';
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';

import {
  Dialog,
  DialogFooter,
  PrimaryButton
} from '@fluentui/react';
import { DialogContentHelper } from '../../utils/DialogContentHelper';
import { AppRuntimeContext, NetworkConnectivityStatus } from '../../redux/ui/models';
import { GetAppRuntimeContext } from '../../utils/AppRuntimeContextHelper';
import { CheckNetworkConnectivityStatus } from '../../utils/AppUtils';


interface IProps {
  quizData: IQuizData;
  count: number;
  notCertifiedCourse: boolean;
  courseId: number;
  lessonId: number;
}
const _RenderLastExamInfo = (quizData: IQuizData) => {
  const score = quizData.QuizData.Score;
  if (quizData.QuizData.QuizType === QuizType.Exam) {
    return (
      <ExamRule id="exam-start-card-rule">
        <ExamRuleText>
          <b>
            <Translate i18nKey="ExamLastScore" values={{ 0: score }} />
          </b>
        </ExamRuleText>
      </ExamRule>
    );
  } else {
    return null;
  }
};

const StartAssessmentCardContent = (props: IProps) => {

  const [hideDialogBox, setHideDialogBox] = useState(true);
  const { courseId, lessonId } = props;
  const history = useHistory();

  const closeDialogBox = () => {
    setHideDialogBox(true);
  }

  const startGradedAssessment = async () => {
    if (GetAppRuntimeContext() === AppRuntimeContext.PWA) {
      const currentNetworkStatus = await CheckNetworkConnectivityStatus();
      if (currentNetworkStatus === NetworkConnectivityStatus.Online) {
        history.push(`/quiz/c/${courseId}/l/${lessonId}/q/${props.quizData.QuizData.Id}`);
      } else {
        setHideDialogBox(false)
      }
    } else {
      history.push(`/quiz/c/${courseId}/l/${lessonId}/q/${props.quizData.QuizData.Id}`);
    }
  }


  return (
    <React.Fragment>
      <Translation ns={translateNameSpaces}>
        {(translate) => {
          const quizType = props.quizData.QuizData.QuizType === QuizType.Exam;
          return (
            <ExamStartImage
              src={quizType ? require('./../../assets/quiz_ready.svg') : require('./../../assets/practice_quiz_ready.svg')}
              alt={quizType ? translate('QuizReady') as string : translate('PracticeQuizReady') as string}
              aria-label={quizType ? translate('QuizReady', engTranslateOption) : translate('PracticeQuizReady', engTranslateOption)}
            />
          );
        }}
      </Translation>
      <ExamStartHeading id="exam-start-card-heading">
        {props.quizData.QuizData.QuizType === QuizType.Exam ? <Translate i18nKey="QuizReady" /> : <Translate i18nKey="PracticeQuizReady" />}
      </ExamStartHeading>
      {props.quizData.QuizData.QuizType === QuizType.Exam ? (
        <React.Fragment>
          <ExamQuestionCount id="exam-start-card-question-count">
            {props.count < 2 ? (
              <React.Fragment>
                <span>{props.count} </span>
                <Translate i18nKey="Question" />
              </React.Fragment>
            ) :
              <Translate i18nKey="QuestionCount" values={{ 0: props.count }} />
            }
          </ExamQuestionCount>
          <Translation ns={translateNameSpaces}>
            {(translate) => (
              <ExamRulesList id="exam-start-card-rules-list" aria-label={translate("ExamStartCardRulesList", engTranslateOption)}>
                <ExamRule id="exam-start-card-rule" aria-labelledby="exam-rule-text-1">
                  <ExamRuleText id="exam-rule-text-1">
                    <Translate i18nKey="OverallLearningCourse" />
                  </ExamRuleText>
                </ExamRule>
                {!props.notCertifiedCourse ? (
                  <ExamRule id="exam-start-card-rule" aria-labelledby="exam-rule-text-2">
                    <ExamRuleText
                      id="exam-rule-text-2"
                      dangerouslySetInnerHTML={{
                        __html: DOMPurify.sanitize(translate('ExamPassRule', { 0: props.quizData.QuizData.PassingPercent }) as string)
                      }}
                    />
                  </ExamRule>
                ) : (
                  <ExamRule id="exam-start-card-rule" aria-labelledby="exam-rule-text-3">
                    <ExamRuleText
                      id="exam-rule-text-3"
                      dangerouslySetInnerHTML={{
                        __html: DOMPurify.sanitize(translate('ExamPassRuleNoCertificate', { 0: props.quizData.QuizData.PassingPercent }) as string)
                      }}
                    />
                  </ExamRule>
                )}
                {props.quizData.QuizData.QuizType === QuizType.Exam &&
                  props.quizData.QuizData.NumOfUserAttempts > 0 &&
                  _RenderLastExamInfo(props.quizData)
                }
              </ExamRulesList>
            )}
          </Translation>
          <ExamStartActions id="exam-start-card-actions">
            <Translation ns={translateNameSpaces}>
              {(translate) => {
                const quizType = props.quizData.QuizData.QuizType === QuizType.Exam;
                return (
                  <React.Fragment>
                    <ExamStartSubHeading id="exam-start-card-audited-during-exam">{translate('AuditedDuringExam')}</ExamStartSubHeading>
                    <PrimaryButton
                      className="start-test-link"
                      onClick={startGradedAssessment}
                      onKeyPress={startGradedAssessment}
                      text={quizType ? translate('StartExam') as string : translate('StartTest') as string}
                    />
                    <Dialog
                      onDismiss={closeDialogBox}
                      hidden={hideDialogBox}
                      maxWidth={'md'}
                      dialogContentProps={
                        DialogContentHelper(translate('NoNetwork') as string, translate('CheckNetworkConnection') as string)
                      }
                      modalProps={{
                        isBlocking: true
                      }}
                      styles={dialogBoxStyle}
                    >
                      <DialogFooter>
                        <PrimaryButton
                          text={translate('Okay') as string}
                          onClick={closeDialogBox}
                          onKeyPress={closeDialogBox}
                          name={translate('Okay') as string}
                        />
                      </DialogFooter>
                    </Dialog>
                  </React.Fragment>
                );
              }}
            </Translation>
          </ExamStartActions>
        </React.Fragment>
      ) :
        <ExamStartActions id="practice-quiz-start-card-actions">
          <PracticeQuizSubHeading id="practice-quiz-subheading"><Translate i18nKey="TestReadySubheading" /></PracticeQuizSubHeading>
          <Translation>
            {(translate) => {
              const quizType = props.quizData.QuizData.QuizType === QuizType.Exam;
              const { courseId, lessonId } = props;
              return (
                <NavLink
                  to={`/quiz/c/${courseId}/l/${lessonId}/q/${props.quizData.QuizData.Id}`}
                  aria-label={quizType ? translate('StartExam') as string : translate('StartTest') as string}
                  className="start-test-link"
                >
                  {quizType ? translate('StartExam') as string : translate('StartTest') as string}
                </NavLink>
              );
            }}
          </Translation>
        </ExamStartActions>
      }
    </React.Fragment>
  )
};

export default StartAssessmentCardContent;