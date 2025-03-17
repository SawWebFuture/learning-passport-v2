import React from 'react';
import { DefaultButton, IconButton } from '@fluentui/react';
import { Image, ImageFit } from '@fluentui/react/lib/Image';
import { Label } from '@fluentui/react/lib/Label';

class FileUpload extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      selectedImage: null,
      imagePreview: this.props.imageurlprop,
      buttonText: this.props.imageurlprop ? this.props.translate('ReplaceString') : this.props.translate('Upload'),
      error: null
    }
  }

  onImageSelect = event => {
    const { files } = event.target;
    const { maxSize, changeDisabledButton, isEdit, isCategory, translate } = this.props;
    if (!files[0].type.startsWith("image/")) {
      this.setState({
        selectedImage: null,
        imagePreview: null,
        buttonText: translate('Upload'),
        error: translate('ImageTypeError')
      });
    } else if (files[0].size > maxSize) {
      this.setState({
        selectedImage: null,
        imagePreview: null,
        buttonText: translate('Upload'),
        error: `${translate('ImageSizeError')} ${maxSize / 1000} ${translate('UnitKB')}.`
      });
    } else {
      isEdit && changeDisabledButton(isCategory, false);
      this.setState({
        selectedImage: files[0],
        imagePreview: URL.createObjectURL(files[0]),
        buttonText: translate('ReplaceString'),
        error: null
      });
    }
    event.target.value = null;

  }

  clearSelectedImage = () => {
    const { changeDisabledButton, isCategory } = this.props;
    changeDisabledButton(isCategory, true);
    this.setState({
      selectedImage: null,
      imagePreview: null,
      buttonText: this.props.translate('Upload')
    })
  }

  render() {
    const { labelprop, ariaLabelText = '', data_automation_id, translate } = this.props;
    const { selectedImage, imagePreview, buttonText, error } = this.state;

    return (
      <div id="fileuploaddiv" className="from-group-xs label-text-field">
        <input data-automation-id={data_automation_id} className="hidden-input" ref="ImageUploadRef" type="file" onChange={this.onImageSelect} accept="image/*" />
        <Label id="labelfilepath" className="label-file-path ms-Label" styles={{
          root: {
            '&.label-file-path': {
              padding: 0,
              marginBottom: 5
            }
          }
        }} aria-label={labelprop}>{labelprop}</Label>
        <div className="file-upload">
          <div className={selectedImage ? "image-card" : "image-thumbnail"}>
            {imagePreview && <Image alt={translate('UploadedImageSmall')} src={imagePreview} height={37} width={61} imageFit={ImageFit.centerCover} />}
            {selectedImage &&
              <React.Fragment>
                <div className="image-details">
                  <div className="image-name">{selectedImage.name}</div>
                  <div className="image-size">{`${selectedImage.size / 1000} ${translate('UnitKB')}`}</div>
                </div>
                <IconButton className="image-cancel" iconProps={{ iconName: 'Cancel' }} title={translate('CancelSmall')} ariaLabel="Cancel" onClick={this.clearSelectedImage} />
              </React.Fragment>
            }
          </div>
          <DefaultButton text={buttonText} role="button" aria-label={this.props?.isCategory&&this.props?.isEdit?`Replace ${ariaLabelText}`:`Upload ${ariaLabelText}`} className="upload-button" onClick={() => { this.refs.ImageUploadRef.click() }} />
          <div className="image-error">{error}</div>
        </div>
      </div>
    );
  }
}

export default FileUpload;