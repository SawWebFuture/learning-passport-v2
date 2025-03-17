import * as React from 'react';
import { ProgressIndicator, IProgressIndicatorProps, IRenderFunction } from '@fluentui/react';
import { Trans as Translate } from 'react-i18next';
import { ProgressStyle, ProgressText } from './styles';

interface IProps {
  progressValue: number;
}

/**
   * Converts to percentage value
   *
   * @param {number} progress
   * @returns
   */
const _ParseProgressInt = (progress: number): number => Math.round(progress);

const LearningPathCardProgress = ({ progressValue }: IProps): JSX.Element => {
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
    onRenderProgress={onRenderProgress}
    label={
      <ProgressText aria-hidden="true">
        {_ParseProgressInt(progressValue)}%{' '}
        <Translate i18nKey="ModuleComplete" />
      </ProgressText>
    }
  />
);
}
export default LearningPathCardProgress;
