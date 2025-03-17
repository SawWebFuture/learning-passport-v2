import React from 'react';
import { PrimaryButton, DefaultButton, IconButton } from 'office-ui-fabric-react/lib/Button';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import { withLocalize } from 'react-localize-redux';
import { styles, CroppingSlider, CroppingDialog, CroppingDialogTitle, HorizontalStackStyles, StackItemStyles, StackItemCentered } from './../utilities/styles.jsx';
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
import { defaultLogoImage, defaultBannerImage } from '../utilities/constants';

const divStyle = {
  background: styles.background,
}
const { isMultiOrgDeployment } = window;

const {
  logoheight,
  logowidth,
  bannerheight,
  maxLogoImageFileSizeInMb,
} = window;

class Branding extends React.Component {
  constructor(props) {
    super(props)
    this.state = {
      logo: [],
      banner: [],
      bannerTitle: '',
      footerText: '',
      footerTitle: '',
      primaryColourTheme: '',
      OrgData: {},
      disabled: true,
      refreshcontent: false,
      hideDialog: true,
      whiteList: false,
      showModal: false,
      previewFile: "",
      hideImageCropper: true,
      logoImageCrop: false,
      bannerImageCrop: false,
      cropperImageSrc: '',
      cropperImageFile: null,
      crop: { x: 0, y: 0 },
      zoom: 1,
      aspect: 16 / 9,
      croppedAreaPixels: {},
    }
    this.LogoUploadRef = React.createRef();
    this.BannerUploadRef = React.createRef();
    this.BannertitleRef = React.createRef();
    this.FooterTextRef = React.createRef();
    this.FooterTitleRef = React.createRef();

    this.ApplyChanges = this.ApplyChanges.bind(this);
    this.handlecolourthemeChange = this.handlecolourthemeChange.bind(this);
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
      banner: [],
      bannerTitle: '',
      footerText: '',
      footerTitle: '',
      primaryColourTheme: '',
      OrgData: {},
      disabled: true,
      refreshcontent: false,
      hideDialog: true,
      whiteList: false,
      showModal: false,
      previewFile: "",
      hideImageCropper: true,
      logoImageCrop: false,
      bannerImageCrop: false,
      cropperImageSrc: '',
      cropperImageFile: null,
      crop: { x: 0, y: 0 },
      zoom: 1,
      aspect: 16 / 9,
      croppedAreaPixels: {},
    },()=>GetOrganizationConfig(this, this.props?.selectedOrganizationId))
  }
  getBrandingPayload = () => {
    const orgUpdatePayload = {
      OrganizationId: this.state.OrgData.OrganizationId,
      Idp: this.state.OrgData.Idp,
      OrganizationCode: this.state.OrgData.OrganizationCode,
      OrganizationSetting: {
        ...this.state.OrgData.OrganizationSetting,
        BannerTitle: this.BannertitleRef.current.value,
        FooterText: this.FooterTextRef.current.value,
        FooterTitle: this.FooterTitleRef.current.value,
        PrimaryColourTheme: this.state.primaryColourTheme,
      },
    };
    return orgUpdatePayload;
  };


  ApplyChanges() {
    var logo = this.state.logo[0];
    var banner = this.state.banner[0];
    const updatedData = {
      newBannerTitle: this.BannertitleRef.current.value,
      newFooterText: this.FooterTextRef.current.value,
      newFooterTitle: this.FooterTitleRef.current.value,
      newMobileAppShortName: this.state.OrgData["OrganizationSetting"]["MobileAppShortName"],
      newMobileAppName: this.state.OrgData["OrganizationSetting"]["MobileAppName"],
      PrimaryColourTheme: this.state.primaryColourTheme
    };
    trackEvent({
      name: IEventNames.brandSettingsSaveClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.brandSettings,
      metadata: { ...updatedData, PrimaryColourTheme: this.state.primaryColourTheme }
    });
   const orgSettingsPayload =  this.getBrandingPayload()
    this.setState({ ...updatedData }, () => {
      UpdateOrganizationConfig(logo, banner, null, this, this.props?.selectedOrganizationId,orgSettingsPayload);
    });
  }

  onLogoDrop(acceptedFiles, rejectedFiles) {

    if (rejectedFiles.length) {
      Alert.warning(this.props.translate('SettingsLogoImageFileSizeAlert', { 0: maxLogoImageFileSizeInMb }));
      return;
    }

    let file = acceptedFiles[0];
    var image = new Image();
    image.addEventListener("load", () => {
      if (image.height > logoheight) {
        Alert.warning(this.props.translate('SettingsLogoHeightAlert', { 0: logoheight }));
        return;
      }

      if (image.width > logowidth) {
        Alert.warning(this.props.translate('SettingsLogoWidthAlert', { 0: logowidth }));
        return;
      }

      this.setState({
        logoImageCrop: true,
        cropperImageSrc: image.src,
        cropperImageFile: file,
        hideImageCropper: false,
        aspect: 5 / 2
      });
    });
    image.src = window.URL.createObjectURL(file);
  }

  onBannerDrop(acceptedFiles, rejectedFiles) {

    if (rejectedFiles.length > 0) {
      Alert.warning(this.props.translate('SettingsBannerImageFileSizeAlert', { 0: maxBannerImageFileSizeInMb }));
      return;
    }

    let file = acceptedFiles[0];
    var image = new Image();
    image.addEventListener("load", () => {
      if (image.height > bannerheight) {
        Alert.warning(this.props.translate('bannerheight', { 0: bannerheight }));
        return;
      }

      this.setState({
        bannerImageCrop: true,
        cropperImageSrc: image.src,
        cropperImageFile: file,
        hideImageCropper: false,
        aspect: 16 / 9,
      });
    });
    image.src = window.URL.createObjectURL(file);
  }

  cancelImageCropper() {
    this.setState({
      hideImageCropper: true,
      logoImageCrop: false,
      bannerImageCrop: false,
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

      if (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.LogoUrl) {
        this.state.OrgData.OrganizationSetting.LogoUrl = '';
      }

      this.setState({
        logo: [croppedImage],
        disabled: false
      });
    }
    else if (this.state.bannerImageCrop) {

      if (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.BannerBgImage) {
        this.state.OrgData.OrganizationSetting.BannerBgImage = '';
      }

      this.setState({
        banner: [croppedImage],
        disabled: false
      });
    }

    this.setState({
      hideImageCropper: true,
      logoImageCrop: false,
      bannerImageCrop: false,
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

  handletitleChange(event, value) {
    if (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.BannerTitle) {
      this.state.OrgData.OrganizationSetting.BannerTitle = '';
    }
    this.setState({
      disabled: false, bannerTitle: value
    });
  }

  handlefootertextChange(event, value) {
    if (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.FooterText) {
      this.state.OrgData.OrganizationSetting.FooterText = '';
    }
    this.setState({
      disabled: false, footerText: value
    });
  }

  handlefootertitleChange(event, value) {
    if (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.FooterTitle) {
      this.state.OrgData.OrganizationSetting.FooterTitle = '';
    }
    this.setState({
      disabled: false, footerTitle: value
    });
  }

  handlecolourthemeChange(id, color) {
    this.setState({
      disabled: false,
      primaryColourTheme: color
    });
  }

  colorPickerChange(event, colorObj) {
    this.setState({
      primaryColourTheme: colorObj.str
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
    trackEvent({
      name: IEventNames.showColorPickerClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.brandSettings,
    });
    this.setState({ hideDialog: false });
  }

  logoReplace = (event) => {
    (event.which === 13 || event.keyCode === 13) && this.LogoUploadRef.current.click();
    trackEvent({
      name: IEventNames.brandLogoReplaceClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.brandSettings,
    });
  }

  bannerImageReplace = (event) => {
    (event.which === 13 || event.keyCode === 13) && this.BannerUploadRef.current.click();
    trackEvent({
      name: IEventNames.bannerImageReplaceClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.brandSettings,
    });
  }

  render() {
    if(!this.props?.selectedOrganizationId && isMultiOrgDeployment)return <div></div>;
    const { logo, banner, bannerTitle, footerText, footerTitle, primaryColourTheme, appTitle, disabled } = this.state;
    const logoUrl = (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.LogoUrl && this.state.OrgData.OrganizationSetting.LogoUrl.length > 0) ? this.state.OrgData.OrganizationSetting.LogoUrl : defaultLogoImage;
    const bannerImageUrl = (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.BannerBgImage && this.state.OrgData.OrganizationSetting.BannerBgImage.length > 0) ? this.state.OrgData.OrganizationSetting.BannerBgImage : defaultBannerImage;
    const { translate } = this.props;
    return (
      <div className="main-wrapper-small ms-bgColor-white">
        <div className="main-top-head-sticky main-top-head-sticky-small">
          <div className="head-title-top ms-fontColor-white" style={divStyle}>
            <div className="ms-container ms-clearfix">
              <div className="pull-left">
                <div className="captionTitle">
                  <h4 className="ms-fontSize-xl ms-fontWeight-regular text-trucate" aria-label="SettingsCustomizeBranding">{translate('SettingsCustomizeBranding')}</h4>
                </div>
              </div>
              <div className="pull-right btn-custom-bgcolor">
                <IconButton className="ms-hiddenLgUp" iconProps={{ iconName: 'Save' }} disabled={true} title="button" ariaLabel="Save" role="button" />
                <PrimaryButton role="button" data-automation-id="brand-settings-apply-btn" onClick={((e) => this.ApplyChanges())} iconProps={{ iconName: 'Save' }} disabled={disabled} className="ms-button-yellow ms-hiddenMdDown" text={translate('SettingsApplyChanges')} ariaLabel="Apply Changes" />
              </div>
            </div>
          </div>
        </div>
        <div className="main-body-content top-padding-OrgMenu ms-bgColor-white">
          <div className="ms-container">
            <div className="list-column-group">
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralPrimary marginTop-0">{translate('SettingsLogo')}</h2>
              <span className="ms-fontSize-m ms-fontWeight-regular">{translate('SettingsLogoApplicableToWeb')}</span>
              <div className="list-form-group">
                {logo.length > 0 && <div className="img-box">
                  {logo.map(f => <img src={f.preview} alt={translate('SettingsLogo')} key={f.name} />)}
                </div>}
                {logo.length == 0 && <div className="img-box">
                  <img id="imglogo" data-automation-id="brand-logo-img" src={logoUrl  === defaultLogoImage ? logoUrl : GetWebpUrlForImage(logoUrl)} onError={(event) => { event.target.src = event.target.src === GetWebpUrlForImage(logoUrl) ? logoUrl : defaultLogoImage }} alt={translate('LogoAltText')} />
                </div>}
                <div>
                  <TooltipHost
                    tooltipProps={{
                      onRenderContent: () => {
                        return (
                          <div className="custom-Tooltip">
                            <Icon iconName="Info" className="Icon-Info" ariaLabel="Information" />
                            <span>{translate('LogoImageSize')}</span>
                          </div>
                        );
                      }
                    }}
                    directionalHint={DirectionalHint.bottomCenter}
                    closeDelay={5000}
                    calloutProps={{ gapSpace: 0 }}>
                    <Dropzone tabIndex={0} role="button" alt={translate('ReplaceString')} onDrop={this.onLogoDrop.bind(this)} accept="image/jpeg, image/png" maxSize={(maxLogoImageFileSizeInMb * 1024 * 1024)} className="btn-default-upload ms-bgColor-neutralLighter ms-fontColor-neutralPrimary" onKeyDown={(event) => this.logoReplace(event)} data-automation-id="logo-replace-btn">
                      <span ref={this.LogoUploadRef} className="ms-fontSize-m ms-fontWeight-semibold">{translate('ReplaceString')}</span>
                    </Dropzone>  </TooltipHost>
                </div>
              </div>
            </div>
            <div className="list-column-group">
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralPrimary marginTop-0">{translate('SettingsWebsiteBannerImage')}</h2>
              <span className="ms-fontSize-m ms-fontWeight-regular">{translate('SettingsBannerWillApplicableToWeb')}</span>
              <div className="list-form-group">
                {banner.length > 0 && <div className="img-box">
                  {banner.map(f => <img data-automation-id="brand-banner-img" src={f.preview} alt={translate('BannerImage')} key={f.name} width={600} />)}
                </div>}
                {banner.length == 0 && <div className="img-box">
                  <img data-automation-id="brand-banner-img" src={bannerImageUrl === defaultBannerImage ? bannerImageUrl : GetWebpUrlForImage(bannerImageUrl)} onError={(event) => { event.target.src = event.target.src === GetWebpUrlForImage(bannerImageUrl) ? bannerImageUrl : defaultBannerImage }} alt={translate('SettingsWebsiteBannerImage')} />
                </div>}
                <div>
                  <TooltipHost tooltipProps={{
                    onRenderContent: () => {
                      return (
                        <div className="custom-Tooltip">
                          <Icon iconName="Info" className="Icon-Info" ariaLabel="Information" />
                          <span>{translate('BannerImageSize')}</span>
                        </div>
                      );
                    }
                  }}
                    directionalHint={DirectionalHint.bottomCenter}
                    closeDelay={5000}
                    calloutProps={{ gapSpace: 0 }}>
                    <Dropzone tabIndex={0} role="button" onDrop={this.onBannerDrop.bind(this)} accept="image/jpeg, image/png" maxSize={(maxBannerImageFileSizeInMb * 1024 * 1024)} className="btn-default-upload ms-bgColor-neutralLighter ms-fontColor-neutralPrimary" onKeyDown={(event) => this.bannerImageReplace(event)} data-automation-id="banner-replace-btn">
                      <span ref={this.BannerUploadRef} className="ms-fontSize-m ms-fontWeight-semibold">{translate('ReplaceString')}</span>
                    </Dropzone>
                  </TooltipHost>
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

            <div className="list-column-group">
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralPrimary marginTop-0">{translate('SettingsWelcomeText')}</h2>
              <span className="ms-fontSize-m ms-fontWeight-regular">{translate('SettingsTextWillApplicableToWeb')}</span>
              <div className="list-form-group ms-clearfix">
                <div className="pull-left ">
                  <TextField ariaLabel="Banner Title" ref={this.BannertitleRef} maxLength={100} onChange={this.handletitleChange.bind(this)} value={bannerTitle != '' ? bannerTitle : ((this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.BannerTitle != null) ? this.state.OrgData.OrganizationSetting.BannerTitle : '')} data-automation-id="banner-title-input" />
                  <label aria-label="Max 100 characters" className="ms-fontSize-mi ms-fontWeight-semibold">{translate('SettingsWelcomeTextMaxLength')}</label>
                </div>
              </div>
            </div>

            <div className="list-column-group">
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralPrimary marginTop-0">{translate('SettingsColourPickerTitle')}</h2>
              <span className="ms-fontSize-m ms-fontWeight-regular">{translate('SettingsBrandColourTextWillApplicableToWeb')}</span>
              <div className="list-form-group ms-clearfix BrandColour">
                <div className="swatchColor">
                  <SwatchColorPicker
                    selectedId='g'
                    onColorChanged={this.handlecolourthemeChange}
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
                <div className="selected-color" style={{ backgroundColor: this.state.primaryColourTheme }} />
                <DefaultButton
                  role="button"
                  ariaLabel="More Colours"
                  iconProps={{ iconName: 'Add' }}
                  data-automation-id="moreColour"
                  allowDisabledFocus={true}
                  text={translate('MoreColours')}
                  onClick={this.showColourPicker}
                />
                {!this.state.hideDialog && this.state.primaryColourTheme &&
                  <Dialog
                    hidden={this.state.hideDialog}
                    onDismiss={this.closeColourPicker}
                    dialogContentProps={{ type: DialogType.normal }}
                    modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMainOverride' }} >
                    <ColorPicker
                      ref="primaryColourTheme"
                      alphaType='alpha'
                      showPreview={true}
                      color={this.state.primaryColourTheme}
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
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralPrimary marginTop-0">{translate('SettingsFooterTitle')}</h2>
              <span className="ms-fontSize-m ms-fontWeight-regular">{translate('SettingsTextWillApplicableToWeb')}</span>
              <div className="list-form-group ms-clearfix">
                <div className="pull-left ">
                  <TextField ariaLabel="Footer Title" ref={this.FooterTitleRef} onChange={this.handlefootertitleChange.bind(this)} value={footerTitle != '' ? footerTitle : ((this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.FooterTitle != null) ? this.state.OrgData.OrganizationSetting.FooterTitle : '')} data-automation-id="footer-title-input" />
                </div>
              </div>
            </div>

            <div className="list-column-group">
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralPrimary marginTop-0">{translate('SettingsFooterMessage')}</h2>
              <span className="ms-fontSize-m ms-fontWeight-regular">{translate('SettingsTextWillApplicableToWeb')}</span>
              <div className="list-form-group ms-clearfix">
                <div className="pull-left">
                  <TextField ariaLabel="Footer Text" ref={this.FooterTextRef} onChange={this.handlefootertextChange.bind(this)} value={footerText != '' ? footerText : ((this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.FooterText != null) ? this.state.OrgData.OrganizationSetting.FooterText : '')} multiline rows={10} data-automation-id="footer-message-input" />
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    );
  }
}

export default withLocalize(Branding);
