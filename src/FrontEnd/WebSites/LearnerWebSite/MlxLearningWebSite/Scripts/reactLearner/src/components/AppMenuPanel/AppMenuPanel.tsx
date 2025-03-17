import * as React from "react";
import { Panel, PanelType } from "office-ui-fabric-react/lib/Panel";
import { getRTL } from "@fluentui/react/lib/Utilities";
import { Translation, Trans as Translate } from "react-i18next";
import {
  PanelContainer,
  AppMenuStyle,
  ProfilePicImg,
  UserInfoDiv,
  UserTextDiv,
  UserNameText,
  MenuItemDiv,
  MenuText,
  UserEmailAddressText,
  PanelHeader,
} from "./styles";
import { IUserState } from "../../redux/user/models";
import { Icon, IIconStyles } from "office-ui-fabric-react/lib/components/Icon";
import { connect } from "react-redux";
import { IAppState } from "../../redux/models";
import { Dispatch } from "redux";
import { HideAppMenuPanel, ShowProfilePanel, ShowResetPasswordDialog, ShowSelectLanguage } from "../../redux/ui/actions";
import { signOutDefaultUrl } from "../../utils/AuthIdentityNavigation";
import { IconButton } from "office-ui-fabric-react/lib/components/Button";
import { AppConfig } from "../../config/appConfig";
import { IconButtonChromeClose } from "../../styles";
import { TooltipHost, DirectionalHint } from "office-ui-fabric-react";
import { InititateUserRolePolling } from "../../redux/user/actions";
import GetWebpUrlForImage from "../../utils/GetWebpUrlForImage";
import { NavigateToAdmin } from "../../utils/NavigationHelper";
import { AppRuntimeContext } from "../../redux/ui/models";
import { GetAppRuntimeContext } from "../../utils/AppRuntimeContextHelper";
import {
  IEventType,
  ITrackEventNames,
  trackEvent,
} from "../../utils/AppInsightHelper";
import { engTranslateOption, translateNameSpaces } from "../../utils/TranslationsHelper";

const {isHubDevice, enableNavbarProfile} = AppConfig;

interface IMenuItem {
  translateKey: string;
  icon: string;
  placeholderData?: any;
  style?: IIconStyles;
}

interface IProps {
  dispatch: Dispatch;
  showPanel: boolean;
  user: IUserState;
}

const IsTeamsDeployment = AppConfig.IsTeamsDeployment;
const IsTeamsWindow = AppConfig.IsTeamsWindow;
const externalWebsiteURL = AppConfig.externalWebsiteURL;
const externalWebsiteName = AppConfig.externalWebsiteName;
const isPWA = GetAppRuntimeContext() === AppRuntimeContext.PWA;

interface IState {
  isMobile:boolean
}
class AppMenuPanel extends React.Component<IProps, IState> {
  private _mqMobile = window.matchMedia('screen and (max-width: 480px)');

  public state:IState ={
    isMobile: this._mqMobile.matches,

  }

  private _HandleMediaQuery(): void {
    this.setState({
      isMobile: this._mqMobile.matches
    });
  }

  public  getMenuItems = () => {
    const MENU_ITEMS: IMenuItem[] = !(IsTeamsDeployment && IsTeamsWindow)
    ? [
        ...(this.state.isMobile?[{ translateKey: "ChangeLanguage", icon:"LocaleLanguage" }]:[]),
        ...(enableNavbarProfile ? [{ translateKey: "Generic_Profile", icon: "EditContact" }]:[]),
        { translateKey: "Generic_View_Admin", icon: "LocalAdmin" },
        ...(isPWA
          ? [{ translateKey: "DownloadedContent", icon: "Download" }]
          : []),
        //Using style property to modify size and alignment of this icon
        ...(externalWebsiteURL && externalWebsiteName
          ? [
              {
                translateKey: "Visit_External_Website",
                icon: "NavigateExternalInline",
                placeholderData: { 0: externalWebsiteName },
                style: {
                  root: { marginLeft: -3, marginBottom: 5, fontSize: 18 },
                },
              },
            ]
          : []),
        ...(isHubDevice ? [{ translateKey: "ChangePassword", icon: "Lock" }] : []),
        { translateKey: "Generic_Sign_Out", icon: "SignOut" },
      ]
    : [
      ...(this.state.isMobile?[{ translateKey: "ChangeLanguage", icon:"LocaleLanguage" }]:[]),
      ...(enableNavbarProfile ? [{ translateKey: "Generic_Profile", icon: "Contact" }]:[]),
        { translateKey: "Generic_View_Admin", icon: "Switch" },
        ...(isPWA
          ? [{ translateKey: "DownloadedContent", icon: "Download" }]
          : []),
        ...(externalWebsiteURL && externalWebsiteName
          ? [
              {
                translateKey: "Visit_External_Website",
                icon: "NavigateExternalInline",
                placeholderData: { 0: externalWebsiteName },
                style: {
                  root: { marginLeft: -3, marginBottom: 5, fontSize: 18 },
                },
              },
            ]
          : []),
      ];
      return MENU_ITEMS;
  }

  constructor(props: IProps) {
    super(props);
    this._RenderMenuItem = this._RenderMenuItem.bind(this);
    this._OnPanelClosed = this._OnPanelClosed.bind(this);
    this._GetResponsiveWidth = this._GetResponsiveWidth.bind(this);
    window.addEventListener('resize', this._HandleMediaQuery.bind(this));
    this._HandleMediaQuery();
    this._GetDefaultImageOnSourceError =
      this._GetDefaultImageOnSourceError.bind(this);
  }

  public componentDidMount(): void {
    if (IsTeamsDeployment && !this.props.user.userDetails.isAdmin) {
      this.props.dispatch(InititateUserRolePolling.create({}));
    }  
    this._HandleMediaQuery();
  }
  public componentWillUnmount(): void {
    window.removeEventListener("resize", this._HandleMediaQuery, false);
  }

  public render(): JSX.Element {
    return (
      <Panel
        role="tabpanel"
        styles={AppMenuStyle}
        type={PanelType.custom}
        isOpen={this.props.showPanel}
        dir={"right"}
        customWidth={this._GetResponsiveWidth()}
        isLightDismiss={true}
        onLightDismissClick={this._OnPanelClosed}
        onDismiss={this._OnPanelClosed}
        onOuterClick={this._OnPanelClosed}
        onRenderNavigation={this._RenderNavigation}
        tabIndex={-1}
      >
        <PanelContainer>
          {this.getMenuItems().map(this._RenderMenuItem)}
        </PanelContainer>
      </Panel>
    );
  }

  /**
   *
   *
   * @private
   * @param {IMenuItem} menuItem
   * @param {number} index
   * @returns {(JSX.Element | undefined)}
   * @memberof AppMenuPanel
   */
  private _RenderMenuItem(
    menuItem: IMenuItem,
    index: number
  ): JSX.Element | undefined {
    if (
      menuItem.translateKey !== "Generic_View_Admin" ||
      this.props.user.userDetails.isAdmin
    ) {
      return (
        <MenuItemDiv
          id={"menu-item-" + menuItem.translateKey}
          tabIndex={0}
          key={index}
          onClick={this._OnClickMenuItem.bind(this, menuItem)}
          onKeyPress={this._OnClickMenuItem.bind(this, menuItem)}
          role="button"
        >
          <Icon iconName={menuItem.icon} styles={menuItem.style} />
          <MenuText>
            <Translate
              i18nKey={menuItem.translateKey}
              values={menuItem.placeholderData}
            />
          </MenuText>
        </MenuItemDiv>
      );
    }
    return undefined;
  }

  /**
   *
   *
   * @private
   * @param {IMenuItem} item
   * @param {React.MouseEvent<HTMLElement>} event
   * @returns {void}
   * @memberof AppMenuPanel
   */
  private _OnClickMenuItem(
    item: IMenuItem,
    event: React.MouseEvent<HTMLElement> | React.KeyboardEvent<HTMLElement>
  ): void {
    event.preventDefault();
    switch (item.translateKey) {
      case "ChangeLanguage":
        this.props.dispatch(ShowSelectLanguage.create({}));
        return;
      case "Generic_Profile":
        this.props.dispatch(ShowProfilePanel.create({}));
        return;
      case "Generic_Sign_Out":
        localStorage.removeItem("showDeleteNotification");
        window.location.assign(signOutDefaultUrl());
        trackEvent(ITrackEventNames.learnerLogoutClick, {
          type: IEventType.click,
        });
        return;
      case "Generic_View_Admin":
        NavigateToAdmin();
        return;
      case "DownloadedContent":
        this.props.dispatch(HideAppMenuPanel.create({}));
        window.location.assign(`#/downloads`);
        return;
      case "Visit_External_Website":
        window.open(externalWebsiteURL);
        trackEvent(ITrackEventNames.learnerExternalWebsiteClick, {
          type: IEventType.click,
        });
        return;
      case "ChangePassword":
        this.props.dispatch(ShowResetPasswordDialog.create({}));
        return;
      default:
        return;
    }
  }

  /**
   *
   *
   * @private
   * @memberof AppMenuPanel
   */
  private _RenderNavigation = (): JSX.Element => {
    const email = this.props.user.userDetails.EmailAddress ?? "";
    return (
      <PanelHeader>
        {enableNavbarProfile &&
          <UserInfoDiv>
            <ProfilePicImg
              src={GetWebpUrlForImage(
                this.props.user.userDetails.ProfilePicUrl
              )}
              onError={this._GetDefaultImageOnSourceError}
              aria-label={
                this.props.user.userDetails.FirstName +
                " " +
                this.props.user.userDetails.LastName
              }
              alt={
                this.props.user.userDetails.FirstName +
                " " +
                this.props.user.userDetails.LastName
              }
            />
            <UserTextDiv>
              <TooltipHost
                hostClassName={"sangam-tootltip-base"}
                content={
                  this.props.user.userDetails.FirstName +
                  " " +
                  this.props.user.userDetails.LastName
                }
              >
                <UserNameText role="heading" aria-level={1}>
                  {`${this.props.user.userDetails.FirstName} ${this.props.user.userDetails.LastName}`}
                </UserNameText>
              </TooltipHost>
              {email ? (
                <TooltipHost
                  calloutProps={{ gapSpace: 0 }}
                  directionalHint={DirectionalHint.bottomCenter}
                  content={email}
                >
                  <UserEmailAddressText>{email}</UserEmailAddressText>
                </TooltipHost>
              ) : undefined}
            </UserTextDiv>
          </UserInfoDiv>
        }
        <Translation ns={translateNameSpaces}>
          {(translate) => (
            <IconButton
              styles={IconButtonChromeClose}
              iconProps={{ iconName: "ChromeClose" }}
              onClick={this._OnPanelClosed}
              role="button"
              ariaLabel={translate('Close', engTranslateOption)}
              data-automation-id="close-profile-panel"
            />
          )}
        </Translation>
      </PanelHeader>
    );
  };

  /**
   * App Menu Panle Close Event Handler
   *
   * @private
   * @memberof AppMenuPanel
   */
  private _OnPanelClosed(): void {
    this.props.dispatch(HideAppMenuPanel.create({}));
  }

  /**
   * Get Default Image On Source Error
   *
   * @private
   * @param {React.ChangeEvent<HTMLImageElement>} event
   * @memberof ProfilePanel
   */
  private _GetDefaultImageOnSourceError(
    event: React.ChangeEvent<HTMLImageElement>
  ): void {
    event.preventDefault();
    event.target.src =
      event.target.src ===
      GetWebpUrlForImage(this.props.user.userDetails.ProfilePicUrl)
        ? this.props.user.userDetails.ProfilePicUrl
        : require("../../assets/default_profile.svg");
  }

  /**
   * Compute Panel responsive width
   *
   * @private
   * @returns {string}
   * @memberof AppMenuPanel
   */
  private _GetResponsiveWidth(): string {
    const isLargeScreen = window.matchMedia("(min-width: 520px)");
    if (isLargeScreen.matches) {
      return "360px";
    } else {
      return "100%";
    }
  }
}

const mapStateToProps = (state: IAppState) => ({
  user: state.user,
});

export default connect(mapStateToProps)(AppMenuPanel);
