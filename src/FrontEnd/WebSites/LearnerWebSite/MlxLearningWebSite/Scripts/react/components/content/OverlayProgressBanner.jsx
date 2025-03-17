import React from 'react';
import { Translate } from 'react-localize-redux';

var maxPercentage = 100;

const ProgressBar = (props) => {
  var percentage = parseInt(props.percentComplete * maxPercentage);
  return (
    <Translate>
      {({ translate }) => (
        <div>
          <p aria-live="assertive" className="bg-Overlap-text bg-Overlap-text-above">{props.percentComplete < 1 ? translate('Uploading') : translate('UploadComplete')}</p>
          <div className="bg-Overlap-progress-bar">
            <Filler percentage={percentage} />
          </div>
          <p className="bg-Overlap-text bg-Overlap-text-below">{percentage}{translate('UploadPercentCompleted')}</p>
        </div>
      )}
    </Translate>
  );
};

const Filler = (props) => {
  return <div className="bg-Overlap-filler" style={{ width: `${props.percentage}%` }} />;
};

export const OverlayProgressBanner = (props) => {
  return (
    <div className="bg-Overlap" style={props.uploadDivStyle}>
      <div className="centered">
        <Translate>
          {({ translate }) => (
            <img className={props.overlayImgCSS} src={props.overlayImgSrc} alt={translate('OverlayImage')} />
          )}
        </Translate>
        <ProgressBar percentComplete={props.percentComplete} />
      </div>
    </div>
  );
};
