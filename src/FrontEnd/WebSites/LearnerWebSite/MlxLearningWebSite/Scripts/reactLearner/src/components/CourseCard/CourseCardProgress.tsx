import * as React from 'react';
import { ProgressIndicator, IProgressIndicatorProps, IRenderFunction } from '@fluentui/react';
import { Trans as Translate } from 'react-i18next';
import { ProgressStyle, ProgressText, EntityProgressWrapper, CardEntityText } from './styles';

interface IProps {
  progressValue: number;
  completed?: boolean;
  entityType?: string;
  isSmallMobile: boolean;
}

/**
   * Converts to percentage value
   *
   * @param {number} progress
   * @returns
   */
const _ParseProgressInt = (progress: number): number => Math.round(progress);

const CourseCardProgress = ({ progressValue, completed, entityType, isSmallMobile }: IProps): JSX.Element => {
  const onRenderProgress: IRenderFunction<IProgressIndicatorProps> = (props, defaultRenderer) => {
    return <div aria-hidden="true">
      {defaultRenderer && defaultRenderer(props)}
    </div>
  };

  return (
    <ProgressIndicator
      styles={ProgressStyle}
      percentComplete={progressValue / 100}
      ariaValueText={_ParseProgressInt(progressValue).toString()}
      aria-hidden="true"
      onRenderProgress={onRenderProgress}
      label={
        <>
          <EntityProgressWrapper aria-hidden="true">
            {/* Hidden as per new mocks */}
            {/* {completed && entityType &&
              <CardEntityText>
                <Translate i18nKey={entityType === 'Course' ? 'CourseEntity' : 'LearningPathEntity'} />
              </CardEntityText>
            } */}
            <ProgressText>
              {_ParseProgressInt(progressValue)}%{' '}
              {<Translate i18nKey="ModuleComplete" />}
            </ProgressText>
          </EntityProgressWrapper>
        </>
      }
    />
  )
};

export default CourseCardProgress;
