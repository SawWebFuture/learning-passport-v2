import React from "react";
import {
  TextField,
  Panel,
  PanelType,
  PrimaryButton,
  DefaultButton,
  Dialog,
  DialogFooter,
  DialogType,
  Spinner,
  SpinnerSize,
  Shimmer,
  ShimmerElementsGroup,
  ShimmerElementType as ElemType,
  Text,
} from '@fluentui/react';
import {
  getUserProfileAjax,
  putUserProfileAjax,
  updateUserPassword,
} from "../../../utilities/ProfileHelper.jsx";
import {
  ProfilePanelStyle,
  ProfilePicImg,
  FormWrapperDiv,
  FooterWrapperDiv,
  PhotoContainerDiv,
  ProfilePrimaryButton,
  ShimmerWrapper,
  SpinnerStyles,
  PanelContainer,
  PanelHeader,
  PanelLabelContainer,
  ButtonWrapperDiv,
} from "./styles.jsx";
import Alert from "react-s-alert";
import { ProfileConfig } from "../../../utilities/constants.jsx";
import ProfileForm from "../ProfileForm/ProfileForm.jsx";
import { FieldTypes, FieldMappingId } from "./ProfileModels.jsx";
import { getProfileFieldTranslationIndex } from '../../../utilities/settingshelper';
import { ProfileFieldItem } from '../ProfileForm/styles';
import { isValidPassword } from '../../../utilities/commonhelper';
import { Dropdown } from '@fluentui/react/lib/Dropdown';
import { Label } from '@fluentui/react/lib/Label';
import ConfirmDialog from "../../../common/ConfirmDialog.jsx";
import { addUserAjax, GetByContact } from "../../../utilities/allUsershelper.jsx";
import { toastHelper, toastType } from "../../../utilities/toastHelper.jsx";

const { isHubDevice, isMultiOrgDeployment } = window;
let currentOrganizationId;

class ProfilePanel extends React.Component {
  state = {
    profileFields: [],
    profileDataObj: {},
    termsObj: null,
    profilePic: null,
    firstName: "",
    lastName: "",
    updatePassword: "",
    multiSelectProfileFields: {},
    initial: {},
    profileChanged: false,
    validForm: true,
    selectedItem: {},
    loading: true,
    hideDialog: true,
    showOrganizationChangeDialog: false,
    selectedOrganization: null,
  };

  constructor(props) {
    super(props);
    this.state.selectedItem = this.props.selectedItem[0];
    this._GetResponsiveWidth = this._GetResponsiveWidth.bind(this);
    this._GetDefaultImageOnSourceError = this._GetDefaultImageOnSourceError.bind(this);
    this._changeState = this._changeState.bind(this);
    this._OnSubmitForm = this._OnSubmitForm.bind(this);
    this._updatePassword = this._updatePassword.bind(this);
  }

  componentDidMount() {
    this.getUserProfileData();
    currentOrganizationId = this.props?.selectedItem[0]?.OrganizationId;
    this.setState({selectedOrganization: currentOrganizationId});
  }

  getUserProfileData = async () => {
    const userId = this.state.selectedItem.Id;
    const profileFields = await getUserProfileAjax(userId);
    const firstNameKey = ProfileConfig.FirstNameKey;
    const lastNameKey = ProfileConfig.LastNameKey;
    const newState = profileFields.reduce(
      (acc, field) => {
        if (field.Type === FieldTypes.multiselect) {
          const defaultNameIndex = getProfileFieldTranslationIndex(field.Name);
          if (field.Values !== null) {
            acc.multiSelectProfileFields[field.Name[defaultNameIndex]?.Value] = field?.Values?.concat();
          } else {
            acc.multiSelectProfileFields[field.Name[defaultNameIndex]?.Value] = null;
          }
        }
        if (field.MappingId === FieldMappingId.ProfilePic) {
          acc.profilePic = field;
        } else if (field.MappingId !== FieldMappingId.Terms) {
          if (field.MappingId === ProfileConfig.FirstNameMappingId) {
            acc.profileDataObj[firstNameKey] = field.Value;
          } else if (field.MappingId === ProfileConfig.LastNameMappingId) {
            acc.profileDataObj[lastNameKey] = field.Value;
          } else {
            const defaultNameIndex = getProfileFieldTranslationIndex(field.Name);
            acc.profileDataObj[field.Name[defaultNameIndex]?.Value] = (field.Type === FieldTypes.multiselect) ? field.Values : field.Value;
          }
          acc.profileFields.push(field);
        } else {
          acc.termsObj = field;
        }
        acc.initial = {
          ...acc.profileDataObj,
        };
        acc.loading = false;
        return acc;
      },
      {
        profileFields: [],
        profileDataObj: {},
        termsObj: null,
        profilePic: null,
        firstName: "",
        lastName: "",
        updatePassword: "",
        multiSelectProfileFields: {},
      }
    );
    this.setState({ ...newState });
  };

  _closeProfilePanel = () => {
    this.props.closeProfilePanel();
  };

  _checkIncomplete(userProfileDataObj) {
    const mandatoryFieldsInComplete = this.state.profileFields.some((field) => {
      const defaultNameIndex = getProfileFieldTranslationIndex(field.Name);
      const fieldKey = field.Name[defaultNameIndex]?.Value;
      return (
        field.Mandatory &&
        (userProfileDataObj[fieldKey] === null ||
          userProfileDataObj[fieldKey] === undefined ||
          userProfileDataObj[fieldKey].length === 0)
      );
    });
    return mandatoryFieldsInComplete;
  }

  _changeState(userProfileDataObj, mappingId, validFlag = true) {
    const mandatoryFieldsInComplete = this._checkIncomplete(userProfileDataObj);
    const updatedProfileData = this.state.profileFields.map(item => {
      const defaultNameIndex = getProfileFieldTranslationIndex(item.Name);
      const fieldKey = (item.Type === FieldTypes.multiselect) ? 'Values' : 'Value';
      if (item.MappingId === mappingId || userProfileDataObj.hasOwnProperty(item.Name[defaultNameIndex].Value)) {
        return ({ ...item, [fieldKey]: userProfileDataObj[item.Name[defaultNameIndex].Value] });
      }
      return ({ ...item });
    });
    this.setState({
      profileDataObj: userProfileDataObj,
      profileChanged: true,
      validForm: !mandatoryFieldsInComplete && validFlag,
      profileFields: updatedProfileData,
    });
  }

  _updatePassword = (e, value) => {
    this.setState({ updatePassword: value, profileChanged: true });
  };

  _GetResponsiveWidth = () => {
    const isLargeScreen = window.matchMedia("(min-width: 520px)");
    if (isLargeScreen.matches) {
      return "520px";
    } else {
      return "100%";
    }
  };

  _GetDefaultImageOnSourceError = (event) => {
    event.preventDefault();
    event.target.src = require("../../../../assets/default_profile.svg").default;
  };

  reOrderProfileFields(profileFields) {
    let newProfileFields = [];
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

  _RenderPanelFooter = () => {
    const { isEditable = true, translate } = this.props;
    return (
      <FooterWrapperDiv className="btn-custom-bgcolor">
        {isEditable ?
          <>
            <ButtonWrapperDiv>
              <DefaultButton
                onClick={this._closeProfilePanel}
                text={translate('CancelSmall')}
                data-automation-id="profile-panel-close-btn"
              />
            </ButtonWrapperDiv>
            <ButtonWrapperDiv>
              <PrimaryButton
                className="ms-button-yellow"
                styles={ProfilePrimaryButton}
                disabled={this._DisableDoneButton()}
                text={translate('SaveSmall')}
                onClick={this.DialogAppear}
                data-automation-id="profile-panel-save-btn"
              />
            </ButtonWrapperDiv>
          </> :
          <ButtonWrapperDiv>
            <PrimaryButton
              className="custom-btn-blue"
              styles={ProfilePrimaryButton}
              text={translate('Done')}
              onClick={this._closeProfilePanel}
              data-automation-id="profile-panel-close-btn"
            />
          </ButtonWrapperDiv>}
      </FooterWrapperDiv>
    );
  };

  _RenderPanelHeader = () => {
    const { initial, profilePic } = this.state;
    let name = "";

    if (
      initial !== null &&
      Object.keys(initial).length !== 0 &&
      initial.constructor === Object
    )
      if (
        initial[ProfileConfig.FirstNameKey] !== null &&
        initial[ProfileConfig.LastNameKey] !== null
      )
        name =
          initial[ProfileConfig.FirstNameKey] +
          " " +
          initial[ProfileConfig.LastNameKey];

    return (
      <PanelHeader>
        <PhotoContainerDiv>
          <React.Fragment>
            <ProfilePicImg
              src={
                (profilePic?.Value)
                  ? profilePic.Value
                  : require("../../../../assets/default_profile.svg").default
              }
              onError={this._GetDefaultImageOnSourceError}
              aria-label={name}
              alt={name}
            />
          </React.Fragment>
        </PhotoContainerDiv>
        <PanelLabelContainer>
          {name.trim() && <h2>{name}</h2>}
          <span>{this.props.translate('ProfileDetails')}</span>
        </PanelLabelContainer>
      </PanelHeader>
    );
  };

  _DisableDoneButton() {
    const { validForm, profileChanged, updatePassword } = this.state;

    if (profileChanged) {
      const { initial, profileDataObj } = this.state;
      let flag = false;
      let currValues = Object.assign({}, profileDataObj);
      let currInitialValues = { ...initial };

      if (
        this.state.multiSelectProfileFields !== null &&
        this.state.multiSelectProfileFields !== undefined
      ) {
        for (const p of Object.keys(this.state.multiSelectProfileFields)) {
          if (
            (currValues[p] === null &&
              this.state.multiSelectProfileFields[p] !== null) ||
            (currValues[p] !== null &&
              this.state.multiSelectProfileFields[p] === null)
          ) {
            flag = true;
            break;
          }

          if (
            currValues[p] &&
            currValues[p] !== undefined &&
            JSON.stringify(
              [...this.state.multiSelectProfileFields[p]].sort()
            ) !== JSON.stringify([...currValues[p]].sort())
          ) {
            flag = true;
            break;
          }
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

      if (updatePassword.trim() !== "") {
        flag = true;
      }

      if (flag && validForm) {
        return false;
      } else {
        const changeFromDisabled = _.isEqual(currInitialValues, currValues);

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

  _OnSubmitForm = async () => {
    const { validForm, profileFields, profileDataObj, selectedItem, termsObj, profilePic, updatePassword } = this.state;
    const { translate, updateItem } = this.props;
    if (isHubDevice && updatePassword) {
      const updateStatus = await updateUserPassword({ "Username": profileDataObj.OfflineUniqueId, "NewPassword": updatePassword });
      if(updateStatus !== 204) {
        this.DialogDismiss();
        return false;
      }
    }
    if (validForm) {
      let updatedFields = [...profileFields];
      if (profilePic) {
        updatedFields = [...updatedFields, { ...profilePic }];
      }
      if (termsObj) {
        updatedFields = [...updatedFields, { ...termsObj }];
      }
      const userId = selectedItem.Id;
      const response = await putUserProfileAjax(userId, updatedFields);
      if (response) {
        Alert.success(translate('ProfileFieldsUpdatedSuccessfully'));
      }
      this._closeProfilePanel();
      updateItem(userId, profileDataObj);
    }
  }

  _GetShimmerLayout() {
    return (
      <ShimmerWrapper>
        <ShimmerElementsGroup
          shimmerElements={[{ type: ElemType.line, height: 86, width: "100%" }]}
        />
      </ShimmerWrapper>
    );
  }

  DialogDismiss = () => {
    this.setState({ hideDialog: true });
  };

  DialogAppear = () => {
    this.setState({ hideDialog: false });
  };
  
  onOrganizationChange = (event,option) => {
    this.setState({ selectedOrganization:option.key })
    if(currentOrganizationId !== option.key)
    this.setState({ showOrganizationChangeDialog: true })
  }

  onConfirmOrganizationChange = async () => {
    addUserAjax(
      this,
      this.state.selectedItem.EmailAddress,
      this.state.selectedOrganization,
      1000,
      async () => {
        const res = await GetByContact(this.state.selectedItem.EmailAddress);
        if(res && res.OrganizationId){
          currentOrganizationId = res.OrganizationId;
          this.props?.setEditedUserOrganizationId(this.state.selectedOrganization);
          this.setState({
          showOrganizationChangeDialog: false,
          selectedOrganization: res.OrganizationId,
          });
        }
        else{
          toastHelper(translate('ErrorUpdating'),toastType.error);
        }
      },
      true
    );
  };

  onCancelOrganizationChange = () => {
    this.setState({
      showOrganizationChangeDialog: !this.state.showOrganizationChangeDialog,
      selectedOrganization: currentOrganizationId,
    });
  };


  render() {
    const { translate, isEditable = true, activeLanguage } = this.props;
    const dialogContentProps = {
      type: DialogType.normal,
      title: translate('SaveQuestion'),
      subText: translate('EditProfileWarning'),
    };
    const { profileDataObj, loading, updatePassword } = this.state;
    let { profileFields } = this.state;
    profileFields = this.reOrderProfileFields(profileFields);
    return (
      <div>
        <Panel
          role="tabpanel"
          styles={ProfilePanelStyle}
          type={PanelType.custom}
          isFooterAtBottom={true}
          customWidth={this._GetResponsiveWidth()}
          isOpen={true}
          onRenderNavigation={this._RenderPanelHeader}
          onRenderFooterContent={this._RenderPanelFooter}
          isLightDismiss={this._closeProfilePanel.bind(this)}
          onDismiss={this._closeProfilePanel.bind(this)}
          tabIndex={-1}
        >
          <PanelContainer>
            {loading ? (
              <Spinner size={SpinnerSize.large} styles={SpinnerStyles} />
            ) : (
              <Shimmer
                width={"100%"}
                customElementsGroup={this._GetShimmerLayout}
                isDataLoaded={!loading}
              >
                 {this.props.organizationsForAdmin && isMultiOrgDeployment &&  <div className="organizationChange-profile">
                  <div className="flex space-between">
                    <div>
                      <Label>{translate("Organization")}</Label>
                    </div>
                    <div>
                      <Dropdown
                        placeholder={translate("SelectOrganization")}
                        options={this.props.organizationsForAdmin}
                        selectedKey={this.state.selectedOrganization}
                        onChange={this.onOrganizationChange}
                        data-automation-id="organization-dropdown"
                        aria-label="Organization Combo-box control"
                        dropdownWidth="auto"
                      />
                    </div>
                  </div>
                  <div className="organization-warning-label">
                    {translate('changeOrganizationLabel')}
                  </div>
                </div>}
                {this.state.showOrganizationChangeDialog && (
                  <ConfirmDialog
                    primaryActionText={"Proceed"}
                    headerTitle={"Organization change"}
                    title={translate("DifferentOrganizationUpdateWarn")}
                    confirmDialogProp={!this.state.showOrganizationChangeDialog}
                    saveDialog={this.onConfirmOrganizationChange}
                    dismissDialog={this.onCancelOrganizationChange}
                  />
                )}
                <FormWrapperDiv>
                  <ProfileForm
                    profileData={profileDataObj}
                    profileFields={profileFields}
                    changeState={this._changeState.bind(this)}
                    translate={translate}
                    activeLanguage={activeLanguage}
                    isEditable={isEditable}
                  />
                  {isHubDevice && (
                    <ProfileFieldItem isBlockItem>
                      <hr className="full-width-item" />
                      <TextField
                        type="password"
                        label={translate("UpdatePassword")}
                        autoComplete="new-password"
                        placeholder={translate("UpdatePassword")}
                        description={translate("UpdatePasswordHelperText")}
                        data-automation-id="update-password-input"
                        value={updatePassword}
                        onChange={this._updatePassword}
                        maxLength={20}
                        onGetErrorMessage={val => val ? (!isValidPassword(val) ? <Text aria-live="assertive">{translate('PasswordInputErrorMessage')}</Text> : '') : ''}
                        styles={{ description:{ fontSize: 12 }}}
                        revealPasswordAriaLabel="Show password"
                        canRevealPassword
                      />
                    </ProfileFieldItem>
                  )}
                </FormWrapperDiv>
              </Shimmer>
            )}
          </PanelContainer>
          <Dialog
            hidden={this.state.hideDialog}
            onDismiss={this.DialogDismiss}
            dialogContentProps={dialogContentProps}
          >
            <DialogFooter className="btn-custom-bgcolor">
              <DefaultButton onClick={this.DialogDismiss} text={translate('CancelSmall')} />
              <PrimaryButton
                className="ms-button-yellow"
                styles={ProfilePrimaryButton}
                text={translate('SaveSmall')}
                onClick={this._OnSubmitForm}
              />
            </DialogFooter>
          </Dialog>
        </Panel>
      </div>
    );
  }
}

export default ProfilePanel;
