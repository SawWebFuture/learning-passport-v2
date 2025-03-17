import React from 'react';
import { Callout } from 'office-ui-fabric-react/lib/Callout';
import { PrimaryButton, DefaultButton } from 'office-ui-fabric-react/lib/Button';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { setSampleCSV, contactString, contactOnChange, processContact } from '../utilities/commonhelper.jsx';
import Alert from 'react-s-alert';
import { IdentityInput } from '../utilities/IdentityInput.jsx';
import * as constants from './../utilities/constants.jsx';
import AddSingleUser from './../users/AddSingleUser.jsx';
import BulkUploadUsers from './../users/BulkUploadUsers.jsx';

class CalloutCommandBar extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      isOpenfisrtCallout: false,
      isOpensecondCallout: false,
      isOpenthirdCallout: false,
      isOpenFourthCallout: false,
      sampleCsvFilePath: '',
      userfiles: [],
      contact: '',
      csvUploadError: undefined,
      csvUploadLoading: false,
      csvUploadSuccess: undefined
    }
    this._ClearUploadError = this._ClearUploadError.bind(this);
    this.createNewUser = this.createNewUser.bind(this);
    this.createNewAdmin = this.createNewAdmin.bind(this);
    this.firstCallOut = this.firstCallOut.bind(this);
    this.firstCalloutDismiss = this.firstCalloutDismiss.bind(this);
    this.firstCalloutDismissKeyPress = this.firstCalloutDismissKeyPress.bind(this);
    this.secondCallOut = this.secondCallOut.bind(this);
    this.secondCalloutDismiss = this.secondCalloutDismiss.bind(this);
    this.thirdCallOut = this.thirdCallOut.bind(this);
    this.thirdCalloutDismiss = this.thirdCalloutDismiss.bind(this);
    this.SaveUsers = this.SaveUsers.bind(this);
    this.updateTextField = this.updateTextField.bind(this);
    this.fourthCallOut = this.fourthCallOut.bind(this);
    this.fourthCallOutDismiss = this.fourthCallOutDismiss.bind(this);
  }

  updateTextField(value) {
    this.setState({ contact: value });
    if (value) {
      contactOnChange(value, this);
    }
  }

  createNewUser() {
    let contact = processContact(this.state.contact, this.props.translate);
    if(!contact) return;
    this.props.userData(contact, this);
  }

  createNewGroupUser() {
    let contact = processContact(this.state.contact, this.props.translate);
    if(!contact) return;
    this.props.groupUserData(contact, this);
  }

  createNewAdmin() {
    let contact = processContact(this.state.contact, this.props.translate);
    if(!contact) return;
    this.props.adminData(contact, this);
  }

  SaveUsers() {
    this.props.saveUserData(this.state.userfiles, this);
  }

  componentDidMount() {
    let sampleCsvPath = '';
    sampleCsvPath = setSampleCSV();
    this.setState({
      sampleCsvFilePath: sampleCsvPath
    });
  }

  firstCallOut() {
    this.setState({
      isOpenfisrtCallout: !this.state.isOpenfisrtCallout
    });
  }
  firstCalloutDismiss() {
    this.setState({
      isOpenfisrtCallout: false,
      contact: ''
    });

  }
  firstCalloutDismissKeyPress(event) {
    if (event.keyCode === 27) {
      this.setState({
        isOpenfisrtCallout: false,
        contact: ''
      });
    }
  }

  secondCallOut() {
    this.setState({
      isOpensecondCallout: !this.state.isOpensecondCallout
    });
  }

  secondCalloutDismiss() {
    this.setState({
      isOpensecondCallout: false,
      contact: ''

    });
  }

  thirdCallOut() {
    this.setState({
      isOpenthirdCallout: !this.state.isOpenthirdCallout
    });
  }

  thirdCalloutDismiss() {
    this.setState({
      isOpenthirdCallout: false,
      userfiles: [],
      csvUploadLoading: false,
      csvUploadSuccess: undefined,
      csvUploadError: undefined
    });

  }

  fourthCallOut() {
    this.setState({
      isOpenFourthCallout: !this.state.isOpenFourthCallout
    });
  }

  fourthCallOutDismiss() {
    this.setState({
      isOpenFourthCallout: false,
      userfiles: []
    });

  }

  onImport(userfiles) {
    if (userfiles.length != 0) {
      this.setState({ userfiles });
    } else {
      Alert.error(this.props.translate('Upload'));
    }
  }

  panelHeader(title, itemName) {
    return (
      <div className="panel-header ms-fontColor-white">
        <h2 className="ms-fontSize-xl ms-fontWeight-semilight">{title}</h2>
        <span className="ms-fontSize-l ms-fontWeight-semibold">{itemName}</span>
      </div>
    )
  }

  _ClearUploadError() {
    this.setState({ csvUploadError: undefined });
  }

  handleSaveUserData = (...allParams) => {
    this.BulkUploadUsers.setState({
      csvUploadLoading: true
    }, () => {
      if (this.props.saveUserData) {
        this.props.saveUserData.apply(null, allParams);
      }
      setTimeout(() => {
        this.thirdCalloutDismiss();
      }, 2000);
    });
  }

  render() {
    const { isAutoEnrolled, showDownload, showBulkUpload, firstTab, secondTab, fourthTab, createNewUser, groupUserData, userData, adminData, adminContactErrorMessage, LastNameErrorMessage, FirstNameErrorMessage, downloadUsers, saveUserData, isDownloadDisabled, translate } = this.props;
    const { isOpenfisrtCallout, isOpensecondCallout, isOpenthirdCallout, isOpenFourthCallout } = this.state;
    const isMsTeams = (window.deploymentType === constants.MicrosoftTeams);
    return (
      <div className="ms-command-bar ms-bgColor-neutralLighter callout-bar-parent">
        { firstTab == true && <div ref={(firstCallout) => this.firstCalloutTarget = firstCallout} className="calloutbar-parentWrapper" tabIndex={0} onKeyDown={(e) => (e.keyCode === 13) && this.firstCallOut()} role="button" aria-label="Add administrator">
          <div data-automation-id={'add-admin-btn'} id={translate('AddAdmin')} onClick={this.firstCallOut} className="ms-fontColor-black ms-fontColor-black--hover calloutbar-actionWrapper">
            <Icon iconName="Badge" className='ms-IconExample ms-fontSize-xl calloutbar-actionIcon' />
            {translate('AddAdmin')}
          </div>
        </div>
        }
        { fourthTab == true && !isMsTeams && <div ref={(fourthCallOut) => this.fourthCallOutTarget = fourthCallOut} className="calloutbar-parentWrapper" tabIndex={0} onKeyDown={(e) => (e.keyCode === 13) && this.fourthCallOut()} role="button" aria-label="Add User">
          <div onClick={this.fourthCallOut} className="ms-fontColor-black ms-fontColor-black--hover  calloutbar-actionWrapper"><Icon iconName="Badge" className='ms-IconExample ms-fontSize-xl calloutbar-actionIcon' />{translate('AddUser')}</div>
        </div>
        }
        { secondTab == true && <div className="ms-second-tab">
          {fourthTab != true && !isAutoEnrolled  && <div ref={(secondCallout) => this.secondCalloutTarget = secondCallout} data-automation-id="learningpath-add-user-btn" className="calloutbar-parentWrapper" tabIndex={0} onKeyDown={(e) => (e.keyCode === 13) && this.secondCallOut()} role="button" aria-label="Add User">
            <div onClick={this.secondCallOut} className="ms-fontColor-black ms-fontColor-black--hover  calloutbar-actionWrapper"><Icon iconName="UserFollowed" className='ms-IconExample ms-fontSize-xl calloutbar-actionIcon' />{translate('EnrollUser')}</div>
          </div>}
          {!isAutoEnrolled && showBulkUpload && <div ref={(thirdCallout) => this.thirdCalloutTarget = thirdCallout} className="calloutbar-parentWrapper" tabIndex={0} onKeyDown={(e) => (e.keyCode === 13) && this.thirdCallOut()} role="button" aria-label="Bulk Upload Users">
            <div onClick={this.thirdCallOut} className="ms-fontColor-black ms-fontColor-black--hover  calloutbar-actionWrapper"><Icon iconName="CloudUpload" className='ms-IconExample ms-fontSize-xl calloutbar-actionIcon' /> {translate('BulkEnroll')} </div>
          </div>}
          {!showDownload == false && <div className="calloutbar-parentWrapper"tabIndex={0} onKeyDown={(e) => (e.keyCode === 13) && downloadUsers()} role="button" aria-label="Download Users">
            <div onClick={downloadUsers} className={`calloutbar-actionWrapper ${isDownloadDisabled ? "disable-command-bar-item" : "ms-fontColor-black ms-fontColor-black--hover"}`}><Icon iconName="Download" className='ms-IconExample ms-fontSize-xl calloutbar-actionIcon' />{translate('DownloadUsers')}</div>
          </div>
          }

        </div>
        }

        {isOpenfisrtCallout &&
          <Callout
            className='ms-custom-callout'
            role="alertdialog"
            gapSpace={15}
            isBeakVisible={false}
            target={this.firstCalloutTarget}
            onDismiss={this.firstCalloutDismiss}
            setInitialFocus={true}
            onLayerMounted={() => {
              let selectElement = document.querySelector('[aria-label="Country"]');
              selectElement && selectElement.focus();
              selectElement && selectElement.setAttribute('tabindex', '0');
            }}
          >
            <div className='ms-CalloutExample-header'>
              <h4 className='ms-custom-Callout-title ms-font-xl'>{translate('AddAdmin')}</h4>
            </div>
            <div className='ms-custom-Callout-inner'>
              <IdentityInput
                className="padding-top-med"
                label={`${translate('Admin')} ${contactString(translate)}`}
                contact={this.state.contact} errorMessage={adminContactErrorMessage}
                updateTextField={this.updateTextField}
              />
              <div className="ms-textAlignRight btm-button btn-custom-bgcolor flt-right">
                <DefaultButton data-automation-id="add-admin-lp-cancel-btn" onClick={this.firstCalloutDismiss} onKeyPress={this.firstCalloutDismissKeyPress} text={translate('CancelSmall')} name={translate('CancelSmall')} />
                <PrimaryButton data-automation-id="add-admin-lp-add-btn" className="ms-button-yellow" text={translate('Add')} onClick={this.createNewAdmin} name={translate('Add')} />
              </div>
            </div>
          </Callout>
        }
        {isOpensecondCallout &&
          <AddSingleUser
            enrollUser={true}
            hideUserDialog={!isOpensecondCallout}
            groupId={''}
            AddUser={this.createNewUser}
            _closeUserDialog={this.secondCalloutDismiss}
            updateTextField={this.updateTextField}
            getAdminContactErrorMessage={adminContactErrorMessage}
            contact={this.state.contact}
            translate={translate}
            selectedOrganization={this.props.currentCourse?this.props.currentCourse.OrganizationId:undefined}
            organizationsForAdmin={this.props.currentCourse?[{key:this.props.currentCourse.OrganizationId,text:[this.props.currentCourse.OrganizationId ===1?(window.isGlobalContentEnabled&&window.isMultiOrgDeployment? constants.AppConfig.commonOrganization.text:constants.AppConfig.defaultOrganization.text):this.props.currentCourse.OrganizationName]}]:undefined}
            disableOrganization={true}
            isActionDiabled={false}
          />
        }
        {isOpenthirdCallout &&
          <BulkUploadUsers
            ref={(element) => { this.BulkUploadUsers = element; }}
            onUploadDrop={this.onImport.bind(this)}
            panelHeader={this.panelHeader}
            BulkUploadUserType={translate('CourseUser')}
            files={this.state.userfiles}
            SaveUserData={this.handleSaveUserData}
            showUploadPanel={isOpenthirdCallout}
            courseId={this.state.courseId}
            closeUploadPanel={this.thirdCalloutDismiss}
            sampleCsvFilePath={this.state.sampleCsvFilePath}
            _ClearUploadError={this._ClearUploadError}
            csvUploadLoading={this.state.csvUploadLoading}
            csvUploadError={this.state.csvUploadError}
            csvUploadSuccess={this.state.csvUploadSuccess}
            state={this}
            contact={''}
            translate={translate}
            OrganizationList ={this.props.currentCourse?[{key:this.props.currentCourse.OrganizationId,text:[this.props.currentCourse.OrganizationId ===1?(window.isGlobalContentEnabled&&window.isMultiOrgDeployment? constants.AppConfig.commonOrganization.text:constants.AppConfig.defaultOrganization.text):this.props.currentCourse.OrganizationName]}]:undefined}
            selectedOrganization={this.props.currentCourse?this.props.currentCourse.OrganizationId:undefined}
            disableOrganization={true} 
          />
        }
        {isOpenFourthCallout &&
          <Callout className='ms-custom-callout' role="alertdialog" gapSpace={15} isBeakVisible={false} target={this.fourthCallOutTarget} onDismiss={this.fourthCalloutDismiss} setInitialFocus={false} >
            <div className='ms-CalloutExample-header'>
              <h4 className='ms-custom-Callout-title ms-font-xl'>{translate('AddUser')}</h4>
            </div>
            <div className='ms-custom-Callout-inner'>
              <IdentityInput className="padding-top-med" label={`${translate('User')} ${contactString(translate)}`} contact={this.state.contact} errorMessage={adminContactErrorMessage} updateTextField={this.updateTextField} />
              <div className="ms-textAlignRight btm-button btn-custom-bgcolor flt-right">
                <DefaultButton onClick={this.fourthCallOutDismiss} text={translate('CancelSmall')} />
                <PrimaryButton className="ms-button-yellow" ariaDescription={translate('Add')} text={translate('Add')} onClick={this.createNewGroupUser.bind(this)} />
              </div>
            </div>
          </Callout>
        }
      </div>
    )
  }
}

export default CalloutCommandBar;
