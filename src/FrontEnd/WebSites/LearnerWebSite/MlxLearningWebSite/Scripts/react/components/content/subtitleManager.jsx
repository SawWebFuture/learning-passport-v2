import React from 'react';
import { IconButton, ComboBox, PrimaryButton, DefaultButton } from 'office-ui-fabric-react';
import langList from '../common/langList.js';
import ParseLangList from '../utilities/ParseLangList.js';
import { AddTextTrack, DeleteTextTracks } from '../utilities/courseHelper.jsx';
import Alert from 'react-s-alert';
import { trackException } from '../utilities/AppInsighthelper';

const langOptions = ParseLangList(langList);
const PrimaryButtonStyles = {
  root: {
    background: '#52197c'
  },
  rootDisabled: {
    background: '#F5F5F5'
  },
  rootHovered: {
    background: '#371152'
  },
  rootPressed: {
    background: '#371152'
  }
};

class SubtitleManager extends React.Component {

  constructor(props) {
    super();
    this.fileInputRef = React.createRef();
    this.state = {
      trackList: this._parseLessonData(props.lesson),
      selectedFile: null,
      selectedLang: {
        key: ''
      },
      showSubTitleCreator: true
    };
    this._stopPropgation = this._stopPropgation.bind(this);
    this._onFileSelect = this._onFileSelect.bind(this);
    this._OpenFilePicker = this._OpenFilePicker.bind(this);
    this._HandleLanguageSelect = this._HandleLanguageSelect.bind(this);
    this._uploadTextTrack = this._uploadTextTrack.bind(this);
    this._toggleSubtiteCreator = this._toggleSubtiteCreator.bind(this);
  }

  _parseLessonData(lesson) {
    const textTrackData = JSON.parse(lesson.Data.VideoTextTracks);
    return (textTrackData && textTrackData.textTracks) ? textTrackData.textTracks : [];
  }

  _parseFilename(trackSrc) {
    const index = trackSrc.lastIndexOf('/');
    const paramIndex = trackSrc.lastIndexOf('?') ? trackSrc.lastIndexOf('?') : trackSrc.length;
    return trackSrc.slice(index + 1, paramIndex);
  }

  _stopPropgation(event) {
    event.stopPropagation();
  }

  _onFileSelect(event) {
    if (event.target.files.length > 0) {
      this.setState({
        selectedFile: event.target.files[0]
      })
    }
  }

  _OpenFilePicker() {
    this.fileInputRef.current.click();
  }

  _HandleLanguageSelect(event, option) {
    this.setState({
      selectedLang: option ? option : {
        key: ''
      },
    })
  }

  _uploadTextTrack() {
    const { lesson, courseId, translate } = this.props;
    const { selectedLang, selectedFile } = this.state;
    AddTextTrack(
      courseId,
      lesson.Data.Id,
      selectedFile,
      selectedLang.text,
      translate,
      () => {
        const notifString = translate('SubTitleAddSuccess', { 0: this.state.selectedLang.text });
        Alert.success(notifString);
        this.setState({
          selectedFile: null,
          selectedLang: {
            key: null
          }
        })
        this.fileInputRef.current.value = null;
        this.props.UpdateComponentState(this.props.stateForUpdate);
      },
      (error) => {
        Alert.error(error);
        trackException(error, 'addSubTitleAjax');
      })
  }

  _deleteTextTrack(lang) {
    const { lesson, courseId, translate } = this.props;
    DeleteTextTracks(
      courseId,
      lesson.Data.Id,
      lang.label,
      translate,
      () => {
        const notifString = translate('SubtitleDeleteSucess', { 0: lang.label });
        Alert.success(notifString);
        this.props.UpdateComponentState(this.props.stateForUpdate);
      },
      (error) => {
        Alert.error(error)
        trackException(error, 'deleteSubTitleAjax');
      }
    )
  }

  _toggleSubtiteCreator() {
    this.setState({
      showSubTitleCreator: !this.state.showSubTitleCreator,
      selectedFile: null,
      selectedLang: {
        key: ''
      }
    });
  }

  render() {
    const { translate } = this.props;
    const { trackList, selectedFile, selectedLang, showSubTitleCreator } = this.state;
    const disabled = (selectedFile && selectedLang.key) ? false : true;
    return (
      <div className="subtitles-root" onClick={this._stopPropgation}>
        {trackList.length > 0 && (
          <p className="subtitles-heading">{translate('Subtitles')} ({trackList.length})</p>
        )}
        <div className="subtitles-list-container">
          <DefaultButton
            text={translate('AddSubtitle')}
            iconProps={{ iconName: 'Add' }}
            styles={{
              root: {
                color: '#52197c',
                border: '1px solid #52197c',
                borderRadius: 2,
                maxWidth: 160,
                background: '#fff',
                marginBottom: 16
              },
              rootDisabled: {
                border: '1px solid #dedede',
              }
            }}
            data-automation-id="add-subtitle-btn"
            onClick={this._toggleSubtiteCreator}
            disabled={!showSubTitleCreator}
          />
          {trackList.map((track, index) =>
            <div key={index} className="subtitles-track-item">
              <p>{track.label} ({this._parseFilename(track.src)})</p>
              <IconButton iconProps={{ iconName: 'Delete' }} onClick={() => this._deleteTextTrack(track)} />
            </div>
          )}
          {!showSubTitleCreator && (
            <div className="subtitles-track-item">
              <div className="subtitle-add-inputs">
                <ComboBox
                  styles={{
                    root: {
                      minWidth: 220
                    }
                  }}
                  selectedKey={selectedLang.key}
                  onChange={this._HandleLanguageSelect}
                  allowFreeform={true}
                  autocomplete={true}
                  placeholder={translate('ChooseLanguage')}
                  data-automation-id="subtitle-choose-language-select"
                  options={langOptions}
                />
                {selectedFile ? (
                  <div className="subtitle-selected-file" onClick={this._OpenFilePicker}>
                    {selectedFile.name}
                  </div>
                ) : (
                  <PrimaryButton
                    text={selectedFile ? selectedFile.name : translate('SelectSubtitleFile')}
                    onClick={this._OpenFilePicker}
                    styles={PrimaryButtonStyles}
                  />
                )}
              </div>
              <div className="subtitle-add-inputs">
                <PrimaryButton
                  disabled={disabled}
                  text={translate('CEDone')}
                  styles={PrimaryButtonStyles}
                  onClick={this._uploadTextTrack}
                  ariaLabel="Done"
                />
                <IconButton ariaLabel="Cancel" iconProps={{ iconName: 'Cancel' }} onClick={this._toggleSubtiteCreator} />
              </div>

              <input className="hidden-input" ref={this.fileInputRef} type="file" onChange={this._onFileSelect} accept=".vtt" />
            </div>
          )}

        </div>
      </div>
    )
  }
}

export default SubtitleManager;
