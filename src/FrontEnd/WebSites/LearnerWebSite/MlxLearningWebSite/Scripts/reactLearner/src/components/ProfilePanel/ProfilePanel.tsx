import * as React from 'react';
import { Translation, Trans as Translate } from 'react-i18next';
import { IAppState } from '../../redux/models';
import {
  IProfileState,
  IProfileField,
  IProfileData,
  IProfileObject,
  FieldTypes,
  FieldMappingId,
  IGetProfileDetailsParam,
} from '../../redux/profile/models';
import { connect } from 'react-redux';
import {
  Panel,
  PanelType,
  IPanelProps
} from 'office-ui-fabric-react/lib/Panel';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react/lib/Spinner';
import { Dispatch } from 'redux';
import { AllowProfileEdit, HideProfilePanel, ShowAppMenuPanel, ShowProfilePanel } from '../../redux/ui/actions';
import { PanelContainer } from '../AppMenuPanel/styles';
import {
  GetProfileRequest,
  PutProfileRequest,
  PostProfilePicRequest
} from '../../redux/profile/actions';
import { PrimaryButton, IconButton, DefaultButton } from 'office-ui-fabric-react/lib/Button';
import ProfileForm from '../ProfileForm';
import { FormStateMap, isValid } from 'redux-form';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import {
  ProfilePanelStyle,
  PanelCaption,
  ProfilePicImg,
  FormWrapperDiv,
  FooterWrapperDiv,
  PhotoContainerDiv,
  PhotoTintDiv,
  PhotoIconStyle,
  ProfilePrimaryButton,
  ProfilePicHiddenInput,
  TermsAndConditions,
  CroppingSlider,
  CropContainer,
  HorizontalStackStyles,
  HorizontalStackContainerStyles,
  StackItemStyles,
  StackItemCentered,
  FullWidthStackItemStyles,
  PanelHeaderText,
  OptionsPanelBackButton
} from './styles';
import { ShimmerWrapper, IconButtonChromeClose, SpinnerStyles, PanelHeader, FlexCenterDiv } from '../../styles';
import {
  Shimmer,
  ShimmerElementsGroup,
  ShimmerElementType as ElemType
} from 'office-ui-fabric-react/lib/Shimmer';
import { toastHelper } from '../../utils/toastHelper';
import { INotificationType } from '../AppNotification/AppNotification';
import { AppConfig } from '../../config/appConfig';
import { IRenderFunction } from 'office-ui-fabric-react/lib/Utilities';
import { ObjectComparisonHelper } from '../../utils/ObjectComparisonHelper';
import GetWebpUrlForImage from '../../utils/GetWebpUrlForImage';
import GetCroppedImg from '../../utils/GetCroppedImg';
import Cropper from 'react-easy-crop';
import { Area, Point } from 'react-easy-crop/types';
import { Stack, StackItem } from 'office-ui-fabric-react/lib/Stack';
import { Slider } from 'office-ui-fabric-react/lib/Slider';
import { getProfileFieldTranslationIndex, isProfileIncomplete } from '../../utils/ProfileHelper';
import { IUser } from '../../redux/user/models';
import {
  IEventType,
  ITrackEventNames,
  trackEvent,
} from "../../utils/AppInsightHelper";
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';
import PictureSelector from '../ProfileForm/PictureSelector';

interface IProps {
  dispatch: Dispatch;
  validForm: boolean;
  profile: IProfileState;
  showPanel: boolean;
  formState: FormStateMap;
  currentLanguage?: string;
  userDetails: IUser;
  isProfileEditable?:boolean;
}

interface IState {
  profileFields: IProfileField[];
  profileDataObj: IProfileObject;
  terms: IProfileField | null;
  profilePicObj: IProfileField | null;
  profilePic: string | Blob | boolean | undefined;
  pastProfilePic: string | Blob | boolean | undefined;
  hideClose: boolean;
  firstName: string;
  lastName: string;
  multiSelectProfileFields: any;
  isCropperHidden: boolean;
  cropperImageSrc: string;
  cropperImageFile: any;
  crop: Point;
  aspect: number;
  zoom: any;
  croppedAreaPixels: any;
  isMobile: boolean;
  showMobileProfilePage:boolean;
}

class ProfilePanel extends React.Component<IProps, IState> {

  private _mqMobile = window.matchMedia('screen and (max-width: 480px)');

  public state: IState = {
    profileFields: [],
    profileDataObj: {},
    terms: null,
    profilePicObj: null,
    profilePic: '',
    pastProfilePic: '',
    hideClose: false,
    firstName: '',
    lastName: '',
    multiSelectProfileFields: {},
    isCropperHidden: true,
    cropperImageSrc: '',
    cropperImageFile: null,
    crop: { x: 0, y: 0 },
    aspect: 1 / 1,
    zoom: 1,
    croppedAreaPixels: {},
    isMobile: this._mqMobile.matches,
    showMobileProfilePage:false,
  };

  private formData = new FormData();
  // tslint:disable-next-line:no-any
  private fileInputRef = React.createRef<any>();
  private profilePicChanged = false;

  constructor(props: IProps) {
    super(props);
    this._GetResponsiveWidth = this._GetResponsiveWidth.bind(this);
    this._OnDismissPanel = this._OnDismissPanel.bind(this);
    this._OnSubmitForm = this._OnSubmitForm.bind(this);
    this._OpenFilePicker = this._OpenFilePicker.bind(this);
    this._OnSelectFile = this._OnSelectFile.bind(this);
    this._GetShimmerLayout = this._GetShimmerLayout.bind(this);
    this._GetDefaultImageOnSourceError = this._GetDefaultImageOnSourceError.bind(this);
    this._OnCropChange = this._OnCropChange.bind(this);
    this._OnCropComplete = this._OnCropComplete.bind(this);
    this._OnZoomChange = this._OnZoomChange.bind(this);
    this._CloseImageCropper = this._CloseImageCropper.bind(this);
    this._CloseProfileImageViewerMobile = this._CloseProfileImageViewerMobile.bind(this);
    this._CancelImageCropper = this._CancelImageCropper.bind(this);
    window.addEventListener('resize', this._HandleMediaQuery.bind(this));
  }

  public componentDidMount(): void {
    const { OrganizationId, Id } = this.props.userDetails;
    this.props.dispatch(GetProfileRequest.create({ OrganizationId, Id } as IGetProfileDetailsParam));
  }

  public componentWillUnmount(): void {
    window.removeEventListener("resize", this._HandleMediaQuery, false);
  }

  public isCompleteProfile(): boolean {
    let isComplete = true;
    const { profile } = this.props;
    if (profile && profile.profileData && isProfileIncomplete(profile.profileData)) {
      isComplete = false;
    }
    return isComplete;
  }

  public componentDidUpdate(prevProps: IProps): void {
    let { hideClose } = this.state;
    const { profileData, isProfilePicNotUploaded, errorProfilePic, putComplete, error } = this.props.profile;
    const isProfileDataChanged = prevProps.profile.profileData !== profileData;
    const profilePicErrorFlag = prevProps.profile.isProfilePicNotUploaded !== isProfilePicNotUploaded;
    const profileChanged = prevProps.profile.putComplete !== putComplete;
    const currentProfilePicField = this.props.profile.profileData.find((field: IProfileField) => field.MappingId === FieldMappingId.ProfilePic)
    const currentProfilePic = currentProfilePicField ? currentProfilePicField.Value : '';
    if ((isProfileDataChanged && profileData) || profilePicErrorFlag || profileChanged) {
      if (!this.isCompleteProfile()) {
        this.props.dispatch(ShowProfilePanel.create({}));
        hideClose = true;
      } else {
        hideClose = false;
      }
      if (isProfilePicNotUploaded && errorProfilePic !== undefined) {
        this.profilePicChanged = false;
        const hasValidInErrorResponse = errorProfilePic.response.Reason.includes('valid');
        const body = hasValidInErrorResponse ? 'Please_provde_valid_image' : 'Profile_Update_Failed';
        const message = hasValidInErrorResponse ? '' : errorProfilePic.response.Reason;
        toastHelper(body, 'Update_Failed', INotificationType.error, message);
      }

      const newState = profileData.reduce(
        (acc: IState, field: IProfileField) => {
          if (field.Type === FieldTypes.multiselect) {
            const defaultNameIndex = getProfileFieldTranslationIndex(field.Name);
            if (field.Values !== null) {
              acc.multiSelectProfileFields[field.Name[defaultNameIndex]?.Value] = field?.Values?.concat();
            } else {
              acc.multiSelectProfileFields[field.Name[defaultNameIndex]?.Value] = null;
            }
          }
          if (field.MappingId === FieldMappingId.ProfilePic) {
            acc.profilePic = field.Value! || this.props.userDetails.ProfilePicUrl;
            acc.profilePicObj = field;
          } else if (field.MappingId !== FieldMappingId.Terms) {
            const defaultNameIndex = getProfileFieldTranslationIndex(field.Name);
            acc.profileDataObj[field.Name[defaultNameIndex]?.Value] = (field.Type === FieldTypes.multiselect) ? field?.Values?.concat() : field?.Value;
            acc.profileFields.push(field);
          } else {
            acc.terms = field;
          }
          return acc;
        },
        {
          profileFields: [],
          profileDataObj: {},
          terms: null,
          profilePicObj: null,
          profilePic: '',
          pastProfilePic: currentProfilePic,
          hideClose,
          firstName: '',
          lastName: '',
          multiSelectProfileFields: {},
          isCropperHidden: this.state.isCropperHidden,
          cropperImageSrc: '',
          cropperImageFile: null,
          crop: { x: 0, y: 0 },
          aspect: 1 / 1,
          zoom: 1,
          croppedAreaPixels: {},
          isMobile: this._mqMobile.matches,
          showMobileProfilePage:false,
        }
      );
      if (putComplete) {
        if (error) {
          const errorReason = error.response ? error.response.Reason : '';
          toastHelper(
            'Profile_Update_Failed',
            'Update_Failed',
            INotificationType.error,
            errorReason
          );
        } else {
          toastHelper('Profile_updated_successfully', 'Update_Success', INotificationType.generic);
        }
      }
      this.setState({ ...newState });
    }
  }

  public render(): JSX.Element {
    const { profileDataObj, profilePic } = this.state;
    const { userDetails, formState } = this.props;
    const name = profileDataObj["First Name"] + " " + profileDataObj["Last Name"];
    const { loading } = this.props.profile;
    let { profileFields } = this.state;
    profileFields = this.reOrderProfileFields(profileFields);

    return (
      <Translation ns={translateNameSpaces}>
        {(translate) =>
          <Panel
            role="tabpanel"
            layerProps={{ eventBubblingEnabled: true }}
            styles={ProfilePanelStyle}
            type={PanelType.custom}
            isFooterAtBottom={true}
            customWidth={this._GetResponsiveWidth()}
            isOpen={this.props.showPanel}
            onRenderNavigation={this._RenderPanelHeader}
            onRenderFooterContent={!this.state.isMobile?this._RenderPanelFooter:undefined}
            dir={'right'}
            isLightDismiss={this.isCompleteProfile()}
            onLightDismissClick={this._OnDismissPanel}
            onOuterClick={this.isCompleteProfile() ? undefined : () => null}
            onDismiss={this.isCompleteProfile() ? this._OnDismissPanel : undefined}
            popupProps={{
              ariaLabelledBy: 'profile panel heading',
              tabIndex: -1
            }}
          >
            <PanelContainer>
              {loading ? (
                <Spinner
                  size={SpinnerSize.large}
                  styles={SpinnerStyles}
                />
              ) : (
                <Shimmer
                  width={'100%'}
                  customElementsGroup={this._GetShimmerLayout}
                  isDataLoaded={!loading}
                >
                  <FormWrapperDiv>
                    {
                      
                      !this.state.isCropperHidden && !this.state.isMobile &&
                      (
                        <React.Fragment>
                          <Stack horizontal wrap styles={HorizontalStackContainerStyles}>
                            <StackItem styles={!this.state.isMobile ? StackItemStyles : FullWidthStackItemStyles}>
                              <CropContainer>
                                <Cropper
                                  image={this.state.cropperImageSrc}
                                  crop={this.state.crop}
                                  zoom={this.state.zoom}
                                  aspect={this.state.aspect}
                                  onCropChange={this._OnCropChange}
                                  onCropComplete={this._OnCropComplete}
                                  onZoomChange={this._OnZoomChange}
                                  showGrid={false}
                                />
                              </CropContainer>
                            </StackItem>
                            <StackItem styles={!this.state.isMobile ? StackItemStyles : FullWidthStackItemStyles}>
                              <Stack styles={HorizontalStackStyles} tokens={{ childrenGap: 15 }}>
                                <StackItem align="center" styles={FullWidthStackItemStyles}>
                                  <div>{translate('DragToAdjust') as string}</div>
                                </StackItem>
                                <StackItem align="center" styles={FullWidthStackItemStyles}>
                                  <Stack horizontal styles={HorizontalStackStyles}>
                                    <StackItem grow={1} styles={StackItemCentered}>
                                      <Icon iconName='CalculatorSubtract' style={{ fontSize: 12 }} />
                                    </StackItem>
                                    <StackItem grow={10} styles={StackItemCentered}>
                                      <Slider
                                        value={this.state.zoom}
                                        min={1}
                                        max={3}
                                        step={0.1}
                                        ariaLabel={translate('Zoom', engTranslateOption)}
                                        showValue={false}
                                        styles={CroppingSlider}
                                        onChange={(zoom) => this._OnZoomChange(zoom)}
                                      />
                                    </StackItem>
                                    <StackItem grow={1} styles={StackItemCentered}>
                                      <Icon iconName='Add' style={{ fontSize: 12 }} />
                                    </StackItem>
                                  </Stack>
                                </StackItem>
                                <StackItem>
                                  <Stack horizontal horizontalAlign="center" styles={HorizontalStackStyles} tokens={{ childrenGap: 10 }}>
                                    <StackItem>
                                      <DefaultButton text={translate('Cancel') as string} onClick={this._CancelImageCropper} ariaLabel={translate('Cancel', engTranslateOption)} />
                                    </StackItem>
                                    <StackItem>
                                      <PrimaryButton text={translate('DoneButton') as string} onClick={this._CloseImageCropper} ariaLabel={translate('DoneButton', engTranslateOption)} />
                                    </StackItem>
                                  </Stack>
                                </StackItem>
                              </Stack>
                            </StackItem>
                          </Stack>
                        </React.Fragment>
                      )
                    }

                    {this.state.isCropperHidden && (
                      <FlexCenterDiv className={this.state.isMobile?(`color-back-ground ${!this.props.isProfileEditable? 'disabled-photo':''}`):''}>
                      <PhotoContainerDiv tabIndex={0} role="img" aria-label={translate('ProfilePicImage', { 0: name, ...engTranslateOption })} onKeyDown={(event) => (event.which === 13 || event.keyCode === 13) && this.fileInputRef.current!.click()} onClick={this._OpenFilePicker}>
                        <React.Fragment>
                          <ProfilePicImg
                            src={
                              profilePic
                                ? GetWebpUrlForImage(profilePic)
                                : require('../../assets/default_profile.svg')
                            }
                            onError={this._GetDefaultImageOnSourceError}
                            alt={name}
                          />
                          {!this.state.isMobile && <PhotoTintDiv className="tint">
                            <Icon iconName="Edit" styles={PhotoIconStyle} />
                          </PhotoTintDiv>}
                          <ProfilePicHiddenInput
                            ref={this.fileInputRef}
                            type="file"
                            accept={AppConfig.profilePicExt}
                            onChange={this._OnSelectFile}
                            name="edit"
                            role="button"
                          />
                        </React.Fragment>
                      </PhotoContainerDiv>
                      </FlexCenterDiv>)}
                      {this.state.showMobileProfilePage &&
                        <PictureSelector 
                          profilePic={this.state.cropperImageSrc?this.state.cropperImageSrc:profilePic}
                          crop={this.state.crop}
                          zoom={this.state.zoom}
                          aspect={this.state.aspect}
                          onCropChange={this._OnCropChange}
                          onCropComplete={this._OnCropComplete}
                          onZoomChange={this._OnZoomChange}
                          showGrid={false}
                          closeImageCropper={this._CloseImageCropper}
                          onSelectFile={this._OnSelectFile}
                          croppedImg={this.state.cropperImageSrc}
                          closeProfileImageViewerMobile = {this._CloseProfileImageViewerMobile}
                        />}
                    <ProfileForm
                      initialValues={profileDataObj}
                      profileData={profileDataObj}
                      profileFields={profileFields}
                      userDetails={userDetails}
                      currentLanguage={this.props.currentLanguage}
                      profileFormState={formState}
                      translate={translate}
                      isProfileFieldsEditable={this.state.isMobile?this.props.isProfileEditable:true}
                    />
                  </FormWrapperDiv>
                </Shimmer>
              )}
            </PanelContainer>
          </Panel>
        }
      </Translation>
    );
  }

  private reOrderProfileFields(profileFields: IProfileField[]) {
    let newProfileFields: IProfileField[] = [];
    let nonEditableIndex = 3;
    profileFields.forEach((field, index) => {
      if (index > 2) {
        if (!field.Editable) {
          newProfileFields.splice(nonEditableIndex, 0, field);
          nonEditableIndex++;
        } else {
          newProfileFields.push(field);
        }
      } else {
        newProfileFields.push(field);
      }
    });
    return newProfileFields;
  }

  private _RenderTerms(terms: string | boolean): JSX.Element {
    return (
      <TermsAndConditions>
        <span>
          {this.isCompleteProfile() ?
            (<Translate i18nKey="PrivacyTermsDoneProfile" />) :
            (<Translate i18nKey="PrivacyTermsGetStartedProfile" />)
          }
          &nbsp;
          <a href={terms.toString()} target="blank">
            <Translate i18nKey="TermsAndConditionsProfile" />
          </a>
        </span>
      </TermsAndConditions>
    );
  }

  /**
  * Media query change listner
  *
  * @private
  * @memberof ProfilePanel
  */
  private _HandleMediaQuery(): void {
    this.setState({
      isMobile: this._mqMobile.matches
    });
  }

  /**
   * Render Shimmer Layout
   *
   * @private
   * @returns {JSX.Element}
   * @memberof ProfilePanel
   */
  private _GetShimmerLayout(): JSX.Element {
    return (
      <ShimmerWrapper>
        <ShimmerElementsGroup
          shimmerElements={[{ type: ElemType.line, height: 86, width: '100%' }]}
        />
      </ShimmerWrapper>
    );
  }

  /**
   * Get Default Image On Source Error
   *
   * @private
   * @param {React.ChangeEvent<HTMLImageElement>} event
   * @memberof ProfilePanel
   */
  private _GetDefaultImageOnSourceError(event: React.ChangeEvent<HTMLImageElement>): void {
    event.preventDefault();
    event.target.src = event.target.src === GetWebpUrlForImage(this.state.profilePic)
      ? this.state.profilePic
      : require('../../assets/default_profile.svg');
  }

  /**
   * File Click Handler
   *
   * @private
   * @param {React.MouseEvent<HTMLDivElement>} event
   * @memberof ProfilePanel
   */
  private _OpenFilePicker(event: React.MouseEvent<HTMLDivElement>): void {
    this.fileInputRef.current!.click();
  }

  /**
   * OnFile Change handler
   *
   * @private
   * @param {React.ChangeEvent<HTMLInputElement>} event
   * @memberof ProfilePanel
   */
  private _OnSelectFile(event: React.ChangeEvent<HTMLInputElement>): void {
    event.preventDefault();
    const { profilePic } = this.state;
    let isPerfectFile = true;
    if (event.target.files && event.target.files.length) {
      const selectedPicSize = event.target.files[0].size / (1000 * 1000);
      const selectedPicType = event.target.files[0].type;
      const validIndex = AppConfig.acceptedProfilePicTypes.findIndex((type: string) => {
        return type.includes(selectedPicType);
      });
      const validType = validIndex === -1 ? false : true;
      if (selectedPicSize >= AppConfig.MaxSize) {
        toastHelper('ProfileImageSizeMessage', 'Update_Failed', INotificationType.error, '', AppConfig.MaxSize.toString());
        this.setState({
          pastProfilePic: profilePic
        });
        isPerfectFile = false;
      } else if (!validType) {
        toastHelper('Please_provde_valid_image', 'Update_Failed', INotificationType.error);
        this.setState({
          pastProfilePic: profilePic
        });
        isPerfectFile = false;
      } else {
        this.setState({
          cropperImageSrc: URL.createObjectURL(event.target.files[0]),
          isCropperHidden: false,
          cropperImageFile: event.target.files[0],
          showMobileProfilePage:this.state.isMobile?true:false
        })
      }
      if (!isPerfectFile) {
        this.formData.append('profilePicImageKey', '');
      }
    }
  }

  /**
    * Image crop completion handler
    *
    * @private
    * @memberof ProfilePanel
    */
  private async _CloseImageCropper(): Promise<void> {

    const { profilePic } = this.state;
    const croppedImage = await GetCroppedImg(this.state.cropperImageSrc, this.state.cropperImageFile, this.state.croppedAreaPixels);

    this.profilePicChanged = true;
    if (this.formData.has('profileImageKey')) {
      this.formData.delete('profileImageKey');
      this.formData.append('profileImageKey', croppedImage);
    }
    else {
      this.formData.append('profileImageKey', croppedImage);
    }

    this.setState({
      showMobileProfilePage:false,
      pastProfilePic: profilePic,
      profilePic: URL.createObjectURL(croppedImage),
      isCropperHidden: true,
      cropperImageSrc: "",
      cropperImageFile: null,
      crop: { x: 0, y: 0 },
      zoom: 1,
      croppedAreaPixels: {},
    });
  }

  private _CloseProfileImageViewerMobile = () => {
    this.setState({ showMobileProfilePage:false,isCropperHidden:true })
  }

  /**
   * Cancel Image cropping handler
   *
   * @private
   * @memberof ProfilePanel
   */
  private _CancelImageCropper(): void {
    this.setState({
      isCropperHidden: true,
      crop: { x: 0, y: 0 },
      zoom: 1,
      croppedAreaPixels: {}
    });
  }

  /**
   * On crop area change handler
   *
   * @private
   * @param {Point} crop
   * @memberof ProfilePanel
   */
  private _OnCropChange(crop: Point): void {
    this.setState({ crop: crop });
  }

  /**
   * On completion of crop area change handler
   *
   * @private
   * @param {Area} croppedArea
   * @param {Area} croppedAreaPixels
   * @memberof ProfilePanel
   */
  private _OnCropComplete(croppedArea: Area, croppedAreaPixels: Area): void {
    this.setState({ croppedAreaPixels: croppedAreaPixels });
  }

  /**
   * On zoom of crop area handler
   *
   * @private
   * @param {Area} croppedArea
   * @param {Area} croppedAreaPixels
   * @memberof ProfilePanel
   */
  private _OnZoomChange(zoom: number | number[]): void {
    this.setState({ zoom: zoom });
  }

  /**
   * Render Panel Footer
   *
   * @private
   * @type {IRenderFunction<IPanelProps>}
   * @memberof ProfilePanel
   */
  private _RenderPanelFooter: IRenderFunction<IPanelProps> = () => {
    const { terms } = this.state;
    return (
      <Translation>
        {(translate) => (
          <FooterWrapperDiv>
            {terms?.Value && this._RenderTerms(terms?.Value)}
            <PrimaryButton
              styles={ProfilePrimaryButton}
              disabled={this._DisableDoneButton()}
              text={translate(this.isCompleteProfile() ? 'DoneButton' : 'GetStarted') as string}
              onClick={this._OnSubmitForm}
              data-automation-id="profile-done-button"
            />
          </FooterWrapperDiv>
        )}
      </Translation>
    );
  };

  /**
   *
   *
   * @private
   * @memberof ProfilePanel
   */
  private _RenderPanelHeader = (): JSX.Element => {
    return (
      <Translation ns={translateNameSpaces}>
        {(translate) => (
          <PanelHeader>
            <PanelHeaderText id="panel-heading">
              {this.state.isMobile && (
                <IconButton
                  styles={OptionsPanelBackButton}
                  iconProps={{ iconName: "Back" }}
                  disabled={this.state.hideClose}
                  ariaLabel={translate("Back", engTranslateOption)}
                  onClick={() => {
                    this._OnDismissPanel();
                    this.props.dispatch(ShowAppMenuPanel.create({}));
                  }}
                  data-automation-id="options-panel-back-btn"
                />
              )}
              <PanelCaption id="panel-heading">
                {this.props.isProfileEditable
                  ? translate("EditProfileText")
                  : translate("Generic_Profile")}
              </PanelCaption>
            </PanelHeaderText>
            {!this.state.hideClose && !this.state.isMobile && (
              <IconButton
                styles={IconButtonChromeClose}
                iconProps={{ iconName: "ChromeClose" }}
                onClick={this._OnDismissPanel}
                role="button"
                ariaLabel={translate("Close", engTranslateOption)}
              />
            )}
            {!this.props.isProfileEditable && this.state.isMobile && (
              <IconButton
                styles={IconButtonChromeClose}
                iconProps={{ iconName: "Edit" }}
                onClick={() => this.props.dispatch(AllowProfileEdit.create({}))}
                role="button"
                ariaLabel={"Edit Profile"}
              />
            )}
            {this.props.isProfileEditable && this.state.isMobile && (
              <IconButton
              disabled={this._DisableDoneButton()}
              styles={IconButtonChromeClose}
          iconProps={{ iconName: "Accept" }}
          onClick={this._OnSubmitForm}
          ariaLabel={"close"}
          data-automation-id="profile-options-done-button"
        />
            )}
          </PanelHeader>
        )}
      </Translation>
    );
  };

  /**
   *Enable Done Button on input change
   *
   * @private
   * @returns {(boolean | undefined)}
   * @memberof ProfilePanel
   */
  private _DisableDoneButton(): boolean | undefined {
    const { validForm } = this.props;
    const { profileForm } = this.props.formState;
    if (this.profilePicChanged && validForm) {
      return false;
    } else if (profileForm) {
      // @ts-ignore
      const { initial, values } = profileForm;
      let flag = false;
      let currValues = JSON.parse(JSON.stringify(values));
      let currInitialValues = JSON.parse(JSON.stringify(initial));

      for (const p of Object.keys(this.state.multiSelectProfileFields!)) {
        if (currValues[p] && currValues[p] !== undefined &&
          JSON.stringify(this.state.multiSelectProfileFields[p]) !== JSON.stringify(currValues[p])) {
          flag = true;
        }
      }
      for (const prop in this.state.multiSelectProfileFields) {
        if (this.state.multiSelectProfileFields.hasOwnProperty(prop)) {
          if (currValues && currValues.hasOwnProperty(prop)) {
            delete currValues[prop];
          }
          if (currInitialValues.hasOwnProperty(prop)) {
            delete currInitialValues[prop];
          }
        }
      }
      if (flag && validForm) {
        return false;
      } else {
        const changeFromDisabled = ObjectComparisonHelper(currInitialValues, currValues);
        if (!changeFromDisabled && validForm) {
          return false;
        } else {
          return true;
        }
      }
    } else {
      return true;
    }
  }

  /**
   * Form Submit Handler
   *
   * @private
   * @param {React.MouseEvent<HTMLButtonElement>} event
   * @memberof ProfilePanel
   */
  private _OnSubmitForm(event: React.MouseEvent<HTMLButtonElement>): void {
    const { profileFields, terms, profilePic, profilePicObj } = this.state;
    let updatedProfileFields = terms ? [...profileFields, { ...terms }] : [...profileFields];
    updatedProfileFields = (profilePicObj) ? [...updatedProfileFields, { ...profilePicObj, Value: (profilePic as string || '') }] : [...updatedProfileFields];
    const { formState, validForm, userDetails } = this.props;
    const { values } = formState.profileForm;
    trackEvent(ITrackEventNames.learnerProfileUpdateClick, {
      type: IEventType.click,
    });
    const updatedData = updatedProfileFields.map(field => {
      const defaultNameIndex = getProfileFieldTranslationIndex(field.Name);
      const fieldName = field.Name[defaultNameIndex].Value;
      if (field.Type === FieldTypes.multiselect) {
        return ({
          ...field,
          Values: values?.[fieldName] || [],
        });
      }
      return ({
        ...field,
        Value: values?.[fieldName] || '',
      });
    });

    if (formState.profileForm && validForm && formState.profileForm.values) {
      const { OrganizationId, Id } = userDetails;
      if (this.profilePicChanged === true) {
        this.props.dispatch(PostProfilePicRequest.create({ data: this.formData, profileData: updatedData }, { OrganizationId, Id } as IGetProfileDetailsParam));
      } else {
        this.props.dispatch(PutProfileRequest.create({ ProfileFields: updatedData } as IProfileData, { OrganizationId, Id } as IGetProfileDetailsParam));
      }
    }
    this.formData.delete('profileImageKey');
    this.profilePicChanged = false;
  }

  /**
   * Panel Dismiss Handler
   *
   * @private
   * @memberof ProfilePanel
   */
  private _OnDismissPanel(): void {
    const { pastProfilePic } = this.state;
    this.profilePicChanged = false;
    this.formData.delete('profileImageKey');
    this.props.dispatch(HideProfilePanel.create({}));
    this.setState({ profilePic: pastProfilePic ? pastProfilePic : require('../../assets/default_profile.svg') });
    if (!this.state.isCropperHidden) {
      this._CancelImageCropper();
    }
  }

  /**
   * Compute Panel responsive width
   *
   * @private
   * @returns {string}
   * @memberof ProfilePanel
   */
  private _GetResponsiveWidth(): string {
    const isLargeScreen = window.matchMedia('(min-width: 520px)');
    if (isLargeScreen.matches) {
      return '520px';
    } else {
      return '100%';
    }
  }
}

const mapStateToProps = (state: IAppState) => ({
  validForm: isValid('profileForm')(state),
  profile: state.profile,
  formState: state.form,
  currentLanguage: state.user.currentLanguage,
  userDetails: state.user.userDetails,
  isProfileEditable:state.ui.isProfileEditable
});

export default connect(mapStateToProps)(ProfilePanel);
