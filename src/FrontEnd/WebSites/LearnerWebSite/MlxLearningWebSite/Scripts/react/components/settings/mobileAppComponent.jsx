import React from 'react';
import { PrimaryButton, DefaultButton, IconButton } from 'office-ui-fabric-react/lib/Button';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import { withLocalize } from 'react-localize-redux';
import { styles, CroppingSlider, CroppingDialog, CroppingDialogTitle, HorizontalStackStyles, StackItemStyles, StackItemCentered } from '../utilities/styles.jsx';
import Dropzone from 'react-dropzone';
import Alert from 'react-s-alert';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/Tooltip';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { ColorPicker } from '@fluentui/react/lib/ColorPicker';
import { SwatchColorPicker } from '@fluentui/react/lib/SwatchColorPicker';
import { Dialog, DialogType, DialogFooter } from 'office-ui-fabric-react/lib/Dialog';
import { Slider } from 'office-ui-fabric-react/lib/Slider';
import { GetWebpUrlForImage, getCroppedImg } from '../utilities/commonhelper';
import { UpdateOrganizationConfig, GetOrganizationConfig } from '../utilities/settingshelper.jsx';
import { Stack, StackItem } from 'office-ui-fabric-react/lib/Stack';
import Cropper from 'react-easy-crop';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';
import { TWADocumentationLink } from '../utilities/constants';

const divStyle = {
  background: styles.background,
}
const { isMultiOrgDeployment } = window;

const {
  mobileLogoHeight,
  mobileLogoWidth,
  maxLogoImageFileSizeInMb,
} = window;

class MobileApplication extends React.Component {
  constructor(props) {
    super(props)
    this.state = {
      logo: [],
      mobileAppShortName: '',
      mobileAppName: '',
      mobileColourTheme: '',
      OrgData: {},
      disabled: true,
      refreshcontent: false,
      hideDialog: true,
      whiteList: false,
      showModal: false,
      previewFile: "",
      hideImageCropper: true,
      logoImageCrop: false,
      cropperImageSrc: '',
      cropperImageFile: null,
      crop: { x: 0, y: 0 },
      zoom: 1,
      aspect: 1 / 1,
      croppedAreaPixels: {},
      showBuildInstruction: false
    }

    this.txtMobileAppName = React.createRef();
    this.txtMobileAppShortName = React.createRef();

    this.mobileLogoUploadRef = React.createRef();
    this.applyChanges = this.applyChanges.bind(this);
    this.handleColourThemeChange = this.handleColourThemeChange.bind(this);
    this.colorPickerChange = this.colorPickerChange.bind(this);
    this.showColourPicker = this.showColourPicker.bind(this);
    this.closeColourPicker = this.closeColourPicker.bind(this);
    this.cancelColourPicker = this.cancelColourPicker.bind(this);
    this.onCropChange = this.onCropChange.bind(this);
    this.onCropComplete = this.onCropComplete.bind(this);
    this.onZoomChange = this.onZoomChange.bind(this);
    this.closeImageCropper = this.closeImageCropper.bind(this);
    this.cancelImageCropper = this.cancelImageCropper.bind(this);
  }

  componentDidMount() {
    GetOrganizationConfig(this, this.props?.selectedOrganizationId);
  }

  componentDidUpdate(previousProps, previousState) {
    if (this.state.refreshcontent === true || previousProps?.selectedOrganizationId !== this.props?.selectedOrganizationId) {
      this.resetComponentStates();
    }
  }
  resetComponentStates = () => {
    this.setState({
        logo: [],
        mobileAppShortName: '',
        mobileAppName: '',
        mobileColourTheme: '',
        OrgData: {},
        disabled: true,
        refreshcontent: false,
        hideDialog: true,
        whiteList: false,
        showModal: false,
        previewFile: "",
        hideImageCropper: true,
        logoImageCrop: false,
        cropperImageSrc: '',
        cropperImageFile: null,
        crop: { x: 0, y: 0 },
        zoom: 1,
        aspect: 1 / 1,
        croppedAreaPixels: {},
        showBuildInstruction: false
    },()=>GetOrganizationConfig(this, this.props?.selectedOrganizationId))
  }

  getSettingsUpdatePayload = () => {
    const orgUpdatePayload = {
      OrganizationId: this.state.OrgData.OrganizationId,
      Idp: this.state.OrgData.Idp,
      OrganizationCode: this.state.OrgData.OrganizationCode,
      OrganizationSetting: {
        ...this.state.OrgData.OrganizationSetting,
        MobileAppName: this.txtMobileAppName.current.props.value,
        MobileAppShortName: this.txtMobileAppShortName.current.props.value,
        MobileBackgroundColour: this.state.mobileColourTheme,
      },
    };
    return orgUpdatePayload;
  };
  
  applyChanges() {
    let logo = this.state.logo[0];

    this.setState({
      newBannerTitle: this.state.OrgData["OrganizationSetting"]["BannerTitle"],
      newFooterText: this.state.OrgData["OrganizationSetting"]["FooterText"],
      newFooterTitle: this.state.OrgData["OrganizationSetting"]["FooterTitle"]
    });
    trackEvent({
      name: IEventNames.applyMobileAppChangesClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.mobileAppSettings,
      metadata: {
        newBannerTitle: this.state.OrgData["OrganizationSetting"]["BannerTitle"],
        newFooterText: this.state.OrgData["OrganizationSetting"]["FooterText"],
        newFooterTitle: this.state.OrgData["OrganizationSetting"]["FooterTitle"],
        MobileBackgroundColour: this.state.mobileColourTheme,
      }
    });
    const orgSettingsPayload = this.getSettingsUpdatePayload();
    UpdateOrganizationConfig(null, null, logo, this, this.props?.selectedOrganizationId,orgSettingsPayload);
  }

  onLogoDrop(acceptedFiles, rejectedFiles) {

    if (rejectedFiles.length) {
      Alert.warning(this.props.translate('SettingsLogoImageFileSizeAlert', { 0: maxLogoImageFileSizeInMb }));
      return;
    }

    let file = acceptedFiles[0];
    var image = new Image();
    image.addEventListener("load", () => {
      if (image.height > mobileLogoHeight) {
        Alert.warning(this.props.translate('SettingsLogoHeightAlert', { 0: mobileLogoHeight }));
        return;
      }

      if (image.width > mobileLogoWidth) {
        Alert.warning(this.props.translate('SettingsLogoWidthAlert', { 0: mobileLogoWidth }));
        return;
      }

      this.setState({
        logoImageCrop: true,
        cropperImageSrc: image.src,
        cropperImageFile: file,
        hideImageCropper: false,
        aspect: 1 / 1
      });
    });
    image.src = window.URL.createObjectURL(file);
  }

  cancelImageCropper() {
    this.setState({
      hideImageCropper: true,
      logoImageCrop: false,
      crop: { x: 0, y: 0 },
      zoom: 1,
      croppedAreaPixels: {}
    });
  }

  async closeImageCropper() {
    const croppedImage = await getCroppedImg(
      this.state.cropperImageSrc,
      this.state.cropperImageFile,
      this.state.croppedAreaPixels
    )

    if (this.state.logoImageCrop) {

      if (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.MobileLogoUrl) {
        this.state.OrgData.OrganizationSetting.MobileLogoUrl = '';
      }

      this.setState({
        logo: [croppedImage],
        disabled: false
      });
    }

    this.setState({
      hideImageCropper: true,
      logoImageCrop: false,
      cropperImageSrc: "",
      cropperImageFile: null,
      crop: { x: 0, y: 0 },
      zoom: 1,
      croppedAreaPixels: {}
    });
  }

  onCropChange(crop) {
    this.setState({ crop: crop })
  }

  onCropComplete(croppedArea, croppedAreaPixels) {
    this.setState({ croppedAreaPixels: croppedAreaPixels })
  }

  onZoomChange(zoom) {
    this.setState({ zoom: zoom })
  }

  handleMobileAppNameChange(event, value) {
    if (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.MobileAppName) {
      this.state.OrgData.OrganizationSetting.MobileAppName = '';
    }
    this.setState({
      disabled: false, mobileAppName: value, newMobileAppName: value
    });
  }

  handleMobileAppShortNameChange(event, value) {
    if (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.MobileAppShortName) {
      this.state.OrgData.OrganizationSetting.MobileAppShortName = '';
    }
    this.setState({
      disabled: false, mobileAppShortName: value, newMobileAppShortName: value
    });
  }

  handleColourThemeChange(id, color) {
    trackEvent({
      name: IEventNames.mobileAppThemeColorChange, 
      eventType: IEventTypes.click,
      pageName: IEventPages.mobileAppSettings,
    });
    this.setState({
      disabled: false,
      mobileColourTheme: color
    });
  }

  colorPickerChange(event, colorObj) {
    trackEvent({
      name: IEventNames.mobileAppColorObjChange, 
      eventType: IEventTypes.click,
      pageName: IEventPages.mobileAppSettings,
    });
    this.setState({
      mobileColourTheme: colorObj.str
    });
  }

  closeColourPicker() {
    this.setState({
      disabled: false, hideDialog: true
    });
  }

  cancelColourPicker() {
    this.setState({ hideDialog: true });
  }

  showColourPicker() {
    this.setState({ hideDialog: false });
  }

  replaceLogo = (event) => {
    trackEvent({
      name: IEventNames.mobileAppLogoChange, 
      eventType: IEventTypes.click,
      pageName: IEventPages.mobileAppSettings,
    });
    (event.which === 13 || event.keyCode === 13) && this.mobileLogoUploadRef.current.click();
  };

  render() {
    if(!this.props?.selectedOrganizationId && isMultiOrgDeployment)return <React.Fragment/>;
    const { logo, mobileAppName, mobileAppShortName, disabled, showBuildInstruction } = this.state;
    const { translate } = this.props;
    let savedMobileAppName = '', savedMobileAppShortName = '';

    if (this.state.OrgData && this.state.OrgData.OrganizationSetting) {
      if (this.state.OrgData.OrganizationSetting.MobileAppName !== null) {
        savedMobileAppName = this.state.OrgData.OrganizationSetting.MobileAppName;
      }
      if (this.state.OrgData.OrganizationSetting.MobileAppShortName !== null) {
        savedMobileAppShortName = this.state.OrgData.OrganizationSetting.MobileAppShortName;
      }
    }

    return (
      <div className="main-wrapper-small ms-bgColor-white">
        <div className="main-top-head-sticky main-top-head-sticky-small">
          <div className="head-title-top ms-fontColor-white" style={divStyle}>
            <div className="ms-container ms-clearfix">
              <div className="pull-left">
                <div className="captionTitle">
                  <h4 className="ms-fontSize-xl ms-fontWeight-regular text-trucate" aria-label="Mobile application">{translate('MobileApplication')}</h4>
                </div>
              </div>
              <div className="pull-right btn-custom-bgcolor">
                <IconButton className="ms-hiddenLgUp" iconProps={{ iconName: 'Save' }} disabled={true} title="button" ariaLabel="Save" role="button" />
                <PrimaryButton role="button" data-automation-id="mobile-settings-apply-btn" onClick={((e) => this.applyChanges())} iconProps={{ iconName: 'Save' }} disabled={disabled} className="ms-button-yellow ms-hiddenMdDown" text={translate('SettingsApplyChanges')} ariaLabel="Apply Changes" />
              </div>
            </div>
          </div>
        </div>
        {showBuildInstruction &&
          <div className="build-instruction-strip">
            <div>
              <Icon iconName="ShieldAlert" className="build-instruction-icon" />
            </div>
            <div>
              <p className="ms-fontSize-mPlus build-instruction-text" aria-label="Show Build Instruction">
                {translate('MobileAppBuildReference')}
              </p>
              <a href={TWADocumentationLink} target="_blank" className="text-ftcolor-regular" data-automation-id="twa-documentation-link">{translate('TWABuildLinkText')} </a>
            </div>
          </div>
        }
        <div className="main-body-content top-padding-OrgMenu ms-bgColor-white">
          <div className="ms-container">
            <div className="list-column-group">
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralPrimary marginTop-0">{translate('SettingsMobileApplicationName')}</h2>
              <span className="ms-fontSize-m ms-fontWeight-regular">{translate('SettingsTextMobileApplicationName')}</span>
              <div className="list-form-group ms-clearfix">
                <div className="pull-left ">
                  <TextField
                    ariaLabel="Mobile Application Name"
                    ref={this.txtMobileAppName}
                    maxLength={45}
                    onChange={this.handleMobileAppNameChange.bind(this)}
                    value={mobileAppName !== '' ? mobileAppName : savedMobileAppName}
                    data-automation-id="mobile-app-name-input"
                  />
                  <label aria-label="Max 45 characters" className="ms-fontSize-mi ms-fontWeight-semibold">{translate('SettingsMobileAppNameTextMaxLength')}</label>
                </div>
              </div>
            </div>

            <div className="list-column-group">
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralPrimary marginTop-0">{translate('SettingsMobileApplicationShortName')}</h2>
              <span className="ms-fontSize-m ms-fontWeight-regular">{translate('SettingsTextMobileApplicationShortName')}</span>
              <div className="list-form-group ms-clearfix">
                <div className="pull-left ">
                  <TextField
                    ariaLabel="Mobile Application Short Name"
                    ref={this.txtMobileAppShortName}
                    maxLength={12}
                    onChange={this.handleMobileAppShortNameChange.bind(this)}
                    value={mobileAppShortName ? mobileAppShortName : savedMobileAppShortName}
                    data-automation-id="mobile-app-short-name-input"
                  />
                  <label aria-label="Max 12 characters" className="ms-fontSize-mi ms-fontWeight-semibold">{translate('SettingsMobileAppShortNameTextMaxLength')}</label>
                </div>
              </div>
            </div>

            <div className="list-column-group">
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralPrimary marginTop-0">{translate('SettingsMobileAppColourPickerTitle')}</h2>
              <span className="ms-fontSize-m ms-fontWeight-regular">{translate('SettingsBrandColourTextWillApplicableToMobile')}</span>
              <div className="list-form-group ms-clearfix BrandColour">
                <div className="swatchColor">
                  <SwatchColorPicker
                    selectedId='g'
                    onColorChanged={this.handleColourThemeChange}
                    columnCount={6}
                    cellShape={'circle'}
                    cellHeight={35}
                    cellWidth={35}
                    cellBorderWidth={3}
                    colorCells={[
                      { id: 'd', label: 'red', color: '#ff0000' },
                      { id: 'b', label: 'orange', color: '#ffa500' },
                      { id: 'a', label: 'green', color: '#00ff00' },
                      { id: 'c', label: 'blue', color: '#0000ff' },
                      { id: 'm', label: 'purple', color: 'purple' },
                    ]}
                  />
                </div>
                <div className="selected-color" style={{ backgroundColor: this.state.mobileColourTheme }} />
                <DefaultButton
                  role="button"
                  ariaLabel="More Colours"
                  iconProps={{ iconName: 'Add' }}
                  data-automation-id="moreColour"
                  allowDisabledFocus={true}
                  text={translate('MoreColours')}
                  onClick={this.showColourPicker}
                />
                {!this.state.hideDialog && this.state.mobileColourTheme &&
                  <Dialog
                    hidden={this.state.hideDialog}
                    onDismiss={this.closeColourPicker}
                    dialogContentProps={{ type: DialogType.normal }}
                    modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMainOverride' }} >
                    <ColorPicker
                      ref="mobileColourTheme"
                      alphaType='alpha'
                      showPreview={true}
                      color={this.state.mobileColourTheme}
                      onChange={this.colorPickerChange}
                    />
                    <DialogFooter className="btn-custom-bgcolor">
                      <DefaultButton role="button" onClick={this.cancelColourPicker} text={translate('CancelSmall')} ariaLabel="Cancel" data-automation-id="color-cancel-btn" />
                      <PrimaryButton role="button" className="ms-button-yellow" text={translate('Ok')} onClick={this.closeColourPicker} ariaLabel="Ok" data-automation-id="color-add-btn" />
                    </DialogFooter>
                  </Dialog>
                }
              </div>
            </div>

            <div className="list-column-group">
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralPrimary marginTop-0">{translate('MobileLogo')}</h2>
              <span className="ms-fontSize-m ms-fontWeight-regular">{translate('SettingsMobileLogoApplicableToSplashScreen')}</span>
              <div className="list-form-group">
                {logo.length > 0 && <div className="img-box">
                  {logo.map(f => <img data-automation-id="mobile-app-logo-img" src={f.preview} alt={translate('MobileLogo')} key={f.name} />)}
                </div>}
                {logo.length == 0 && (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.MobileLogoUrl && this.state.OrgData.OrganizationSetting.MobileLogoUrl.length > 0) && <div className="img-box">
                  <img id="imglogo" data-automation-id="mobile-app-logo-img" src={GetWebpUrlForImage(this.state.OrgData.OrganizationSetting.MobileLogoUrl)} onError={(event) => { event.target.src = event.target.src === GetWebpUrlForImage(this.state.OrgData.OrganizationSetting.MobileLogoUrl) ? this.state.OrgData.OrganizationSetting.MobileLogoUrl : '' }} alt={translate('LogoAltText')} />
                </div>}
                <div>
                  <TooltipHost
                    tooltipProps={{
                      onRenderContent: () => {
                        return (
                          <div className="custom-Tooltip">
                            <Icon iconName="Info" className="Icon-Info" ariaLabel="Information" />
                            <span>{translate('MobileLogoSize')}</span>
                          </div>
                        );
                      }
                    }}
                    directionalHint={DirectionalHint.bottomCenter}
                    closeDelay={5000}
                    calloutProps={{ gapSpace: 0 }}>
                    <Dropzone tabIndex={0} role="button" alt={translate('ReplaceString')} onDrop={this.onLogoDrop.bind(this)} accept="image/png" maxSize={(maxLogoImageFileSizeInMb * 1024 * 1024)} className="btn-default-upload ms-bgColor-neutralLighter ms-fontColor-neutralPrimary" onKeyDown={(event) => this.replaceLogo(event)} data-automation-id="logo-replace-btn">
                      <span ref={this.mobileLogoUploadRef} className="ms-fontSize-m ms-fontWeight-semibold">{translate('ReplaceString')}</span>
                    </Dropzone>  </TooltipHost>
                </div>
              </div>
            </div>

            {!this.state.hideImageCropper &&
              <Dialog
                hidden={this.state.hideImageCropper}
                onDismiss={this.cancelImageCropper}
                dialogContentProps={{ type: DialogType.normal, showCloseButton: false, titleProps: { style: CroppingDialogTitle }, styles: CroppingDialog }}
                modalProps={{ isBlocking: true, containerClassName: 'ms-dialogMainOverride' + ' crop-Dialog' }} >
                <div className="crop-container">
                  <Cropper
                    image={this.state.cropperImageSrc}
                    crop={this.state.crop}
                    zoom={this.state.zoom}
                    aspect={this.state.aspect}
                    onCropChange={this.onCropChange}
                    onCropComplete={this.onCropComplete}
                    onZoomChange={this.onZoomChange}
                    showGrid={false}
                  />
                </div>
                <div className="controls">
                  <Stack styles={HorizontalStackStyles} tokens={{ childrenGap: 15, padding: 10 }}>
                    <StackItem align="center" styles={StackItemStyles}>
                      <div className="ms-fontSize-m ms-fontWeight-regular ms-fontColor-neutralSecondary" justify="center">{translate('DragToAdjust')}</div>
                    </StackItem>
                    <StackItem align="center" styles={StackItemStyles}>
                      <Stack horizontal styles={HorizontalStackStyles}>
                        <StackItem grow={1} styles={StackItemCentered}>
                          <Icon iconName='CalculatorSubtract' style={{ fontSize: 14 }} />
                        </StackItem>
                        <StackItem grow={10} styles={StackItemCentered}>
                          <Slider
                            value={this.state.zoom}
                            min={1}
                            max={3}
                            step={0.1}
                            ariaLabel="Zoom"
                            showValue={false}
                            styles={CroppingSlider}
                            onChange={(zoom) => this.onZoomChange(zoom)}
                          />
                        </StackItem>
                        <StackItem grow={1} styles={StackItemCentered}>
                          <Icon iconName='Add' style={{ fontSize: 14 }} />
                        </StackItem>
                      </Stack>
                    </StackItem>
                  </Stack>
                </div>
                <DialogFooter className="btn-custom-bgcolor">
                  <DefaultButton role="button" onClick={this.cancelImageCropper} text={translate('CancelSmall')} ariaLabel="Cancel" data-automation-id="cancel-crop-image-btn" />
                  <PrimaryButton role="button" className="ms-button-yellow" text={translate('Upload')} onClick={this.closeImageCropper} ariaLabel="Image Cropper" data-automation-id="upload-crop-image-btn" />
                </DialogFooter>
              </Dialog>
            }

          </div>
        </div>
      </div>
    );
  }
}

export default withLocalize(MobileApplication);
