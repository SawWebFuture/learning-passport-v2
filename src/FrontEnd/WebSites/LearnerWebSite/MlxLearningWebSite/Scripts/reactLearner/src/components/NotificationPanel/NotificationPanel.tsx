import * as React from "react";
import DOMPurify from "dompurify";
import { Panel, PanelType } from "office-ui-fabric-react/lib/Panel";
import { Translation, Trans as Translate, WithTranslation } from "react-i18next";
import { PanelContainer } from "../AppMenuPanel/styles";
import { PanelCaption } from "../ProfilePanel//styles";
import { connect } from "react-redux";
import { screenLayoutConstants } from "../../config/styled-components";
import { IAppState } from "../../redux/models";
import {
  INotificationState,
  INotification,
  NotificationType,
} from "../../redux/notification/model";
import { Dispatch } from "redux";
import {
  HideNotificationPanel,
  ShowNoticeBoardPanel,
  HideNoticeBoardPanel,
} from "../../redux/ui/actions";
import NotificationIdsForStatusUpdate from "../../utils/NotificationIdsForStatusUpdate";
import SplitNotificationsByType from "../../utils/SplitNotificationsByType";
import {
  GetNotificationRequest,
  PutUpdateNotificationRequest,
  NotificationReset
} from "../../redux/notification/actions";
import {
  NotificationPanelStyle,
  NotificationContainer,
  NotificationAdminPicture,
  ShowMoreStyle,
  DeletedNotificationPicture,
  alertIconStyle,
  NoticeBoardContainer,
  UnReadNotificationLabel,
  PreviousNotificationLabel,
} from "./styles";
import { Shimmer } from "office-ui-fabric-react/lib/Shimmer";
import { AppRuntimeContext, IUIState } from "../../redux/ui/models";
import { IProfileState } from "../../redux/profile/models";
import moment from "moment";
import {
  PanelHeader,
  PanelHeader1,
  IconButtonChromeClose,
  EmptyStateWrapper,
} from "../../styles";
import { IconButton, ActionButton } from "office-ui-fabric-react/lib/Button";
import { GetAnnouncementRequest, AnnouncementReset } from "../../redux/announcement/actions";
import { IAnnouncementState } from "../../redux/announcement/model";
import EmptyStateNotification from "../EmptyStateNotification";
import {
  ILessonState,
  ILessonItem,
  CourseItemType,
} from "../../redux/lesson/models";
import { AppConfig } from "../../config/appConfig";
import { Icon, TooltipHost, DirectionalHint } from "@fluentui/react";
import { GetAppRuntimeContext } from "../../utils/AppRuntimeContextHelper";
import {
  GetLocalStorageItem,
  LocalStorageKeys,
} from "../../utils/localStorageHelper";
import { offlineDb } from "../../offline/OfflineDataStore";
import { IUser } from "../../redux/user/models";
import { engTranslateOption, translateNameSpaces } from "../../utils/TranslationsHelper";

interface IProps {
  dispatch: Dispatch;
  showPanel: boolean;
  notification: INotificationState;
  announcement: IAnnouncementState;
  uistate: IUIState;
  user: IUser;
  profile: IProfileState;
  lessons: ILessonState;
}
interface IState {
  notifications: INotification[];
  isMobile: boolean;
}

const DOMPurifyOptions = {
  ALLOWED_TAGS: ["b", "i", "em", "strong", "a", "p", "img"],
  ALLOWED_ATTR: ["href"],
};

class NotificationPanel extends React.Component<IProps, IState> {
  private _mqLowerEndMobile = window.matchMedia(
    `screen and (max-height: ${screenLayoutConstants.Max_LowerEnd_Mobile_Height})`
  );
  public state: IState = {
    notifications: [],
    isMobile: this._mqLowerEndMobile.matches,
  };

  constructor(props: IProps) {
    super(props);
    this._OnDismissPanel = this._OnDismissPanel.bind(this);
    this._GetResponsiveWidth = this._GetResponsiveWidth.bind(this);
    this._RenderNotifications = this._RenderNotifications.bind(this);
    this._RenderShowMore = this._RenderShowMore.bind(this);
    this._RenderEmptyState = this._RenderEmptyState.bind(this);
    this._OpenAnnouncementModal = this._OpenAnnouncementModal.bind(this);
    this._ClosePanel = this._ClosePanel.bind(this);
    this._GetDefaultImageOnSourceError =
      this._GetDefaultImageOnSourceError.bind(this);
    this._ReturnNotificationLabel = this._ReturnNotificationLabel.bind(this);
  }

  public componentDidMount(): void {
    const isPWA = GetAppRuntimeContext() === AppRuntimeContext.PWA;
    if (!AppConfig.isNotificationDisabled) {
      this.props.dispatch(
        GetNotificationRequest.create({
          pagingUrl: "",
          adminNotificationOnly: false,
          retrieveOnlyAnnouncements: false,
        })
      );
      this.props.dispatch(
        GetAnnouncementRequest.create({
          pagingUrl: "",
          adminNotificationOnly: false,
          retrieveOnlyAnnouncements: true,
        })
      );
    }
    if (
      isPWA &&
      GetLocalStorageItem(LocalStorageKeys.ShowDeleteNotification) === "false"
    ) {
      this.deleteNotification();
    }
  }

  public componentDidUpdate(prevProps: IProps): void {
    if (
      this.props.notification.notifications !==
      prevProps.notification.notifications
    ) {
      this.setState({
        ...SplitNotificationsByType(this.props.notification.notifications),
      });
    }
  }

  public render(): JSX.Element {
    const { showNoticeBoardPanel } = this.props.uistate;
    return (
      <Panel
        onRenderNavigation={this._RenderPanelHeader}
        isLightDismiss={false}
        isFooterAtBottom={true}
        isOpen={this.props.showPanel}
        type={PanelType.custom}
        styles={NotificationPanelStyle}
        customWidth={this._GetResponsiveWidth()}
        popupProps={{
          ariaLabelledBy: "notification panel heading",
          tabIndex: -1,
        }}
      >
        <PanelContainer className="notification-panel-container">
          {this.props.notification.notifications.length > 0 ? (
            showNoticeBoardPanel &&
            this.props.announcement.announcements.length === 0 ? (
              this._RenderEmptyState()
            ) : (
              <Shimmer isDataLoaded={!this.props.notification.loading}>
                {this._RenderNotifications(showNoticeBoardPanel)}
                {this._RenderShowMore()}
              </Shimmer>
            )
          ) : (
            this._RenderEmptyState()
          )}
        </PanelContainer>
      </Panel>
    );
  }

  private deleteNotification = () => {
    const userInfo = this.props.user.Id;
    let notificationId = 0;
    const createdDate = new Date();

    const notifiedUsers = offlineDb.contentDeleteHistory.filter((item) => {
      return !item.notifiedUsers?.includes(userInfo);
    });

    notifiedUsers.each((item) => {
      this.props.notification.notifications.unshift({
        Action: "DeletedLesson",
        ActionLink: "#/downloads",
        CreateDateTime:
          createdDate.toLocaleDateString() +
          " " +
          createdDate.toLocaleTimeString(),
        CreatedBy: this.props.user.Id,
        DetailsJSON: {
          CourseId: parseInt(item.courseId, 10),
          LessonId: item.courseItemId,
          CourseName: item.courseName,
          LessonName: item.lessonName,
          adminDetails: {
            adminFirstName: "",
            adminLastName: "",
            adminPicture: "",
          },
        },
        Entity: "DownloadedLesson",
        Message: "",
        NotificationId: notificationId++,
        OrganizationId: 1,
        Status: "Read",
        Type: NotificationType.Notification,
        UserId: this.props.user.Id,
      });
    });
    this.props.notification.totalUnreadNotifications++;
  };

  private _RenderShowMore(): JSX.Element | undefined {
    const { showNoticeBoardPanel } = this.props.uistate;
    const nextPage = showNoticeBoardPanel
      ? this.props.announcement.nextpageentity
      : this.props.notification.nextpageentity;
    return nextPage && nextPage.NextPageLink ? (
      <ShowMoreStyle>
        <ActionButton
          styles={{
            root: {
              color: "rgb(85, 26, 139)",
            },
          }}
          onClick={
            showNoticeBoardPanel
              ? this._ShowMoreAnnouncement.bind(this, nextPage.NextPageLink)
              : this._ShowMoreNotification.bind(this, nextPage.NextPageLink)
          }
        >
          {<Translate i18nKey="ShowMore" />}
        </ActionButton>
      </ShowMoreStyle>
    ) : undefined;
  }

  private _RenderEmptyState(): JSX.Element | undefined {
    const { showNoticeBoardPanel } = this.props.uistate;
    const IsEmpty = showNoticeBoardPanel
      ? this.props.announcement.announcements.length
      : this.props.notification.notifications.length;
    return IsEmpty === 0 ? (
      <Translation>
        {(translate) => (
          <EmptyStateWrapper
            top={this._GetResponsiveWidth() === "100%" ? "160px" : "260px"}
          >
            <EmptyStateNotification
              image={this._GetNotificationEmptyIcon()}
              headerId={
                showNoticeBoardPanel ? "NoAnnouncements" : "NoNotification"
              }
              subHeaderId={
                showNoticeBoardPanel
                  ? "Empty_announcement"
                  : "Empty_notification"
              }
              name={
                showNoticeBoardPanel
                  ? (translate("NoAnnouncements") as string)
                  : (translate("NoNotification") as string)
              }
            />
          </EmptyStateWrapper>
        )}
      </Translation>
    ) : undefined;
  }

  private _RenderPanelHeader = (): JSX.Element => {
    const announcement = this.props.uistate.showNoticeBoardPanel;
    return (
      <Translation ns={translateNameSpaces}>
        {(translate) => (
          <PanelHeader1 className="notification-panel-header">
            <PanelCaption id="panel-heading">
              {announcement ? (
                translate("NoticeBoard")
              ) : (
                translate("Notifications")
              )}
            </PanelCaption>
            <IconButton
              data-automation-id="close-board-icon"
              styles={IconButtonChromeClose}
              iconProps={{ iconName: "ChromeClose" }}
              onClick={this._ClosePanel}
              text={
                announcement
                  ? (translate("NoticeBoard") as string)
                  : (translate("Notifications") as string)
              }
              ariaLabel={translate('Close', engTranslateOption)}
            />
          </PanelHeader1>
        )}
      </Translation>
    );
  };

  private _ReturnNotificationLabel(item: INotification): string {
    const status =
      item.Status === "ActionPerformed"
        ? "Read notification"
        : item.Status === "Read"
        ? "Unread notification"
        : "";
    const label = `${status} ${item.DetailsJSON.adminDetails.adminFirstName} ${this._getDateMoment(item.CreateDateTime)} ${item.Message}`;
    return label;
  }

  RenderAnnouncements = (isNotifications: boolean = false) => {
    const readNotifications: INotification[] = [];
    const unReadNotifications: INotification[] = [];
    const details = isNotifications ? [...this.props.notification.notifications] : [...this.props.announcement.announcements];
    details.forEach(item => {
      if (item.Status === "Read") {
        unReadNotifications.push(item);
      } else {
        readNotifications.push(item);
      }
    });
    return (
      <Translation>
        {(translate) => (
          <>
            {unReadNotifications.length ? <>
              <UnReadNotificationLabel>{isNotifications ? translate('UnreadNotifications') : translate('UnreadAnnouncements')}</UnReadNotificationLabel>
              {unReadNotifications.map(
                (item: INotification, index: number) => (
                  isNotifications ? this.getNotification(item, index) : this.getAnnouncement(item, index)
                )
              )}
            </> : null}
            {readNotifications.length ? <>
              <PreviousNotificationLabel>{isNotifications ? translate('PreviousNotifications') : translate('PreviousAnnouncements')}</PreviousNotificationLabel>
              {readNotifications.map(
                (item: INotification, index: number) => (
                  isNotifications ? this.getNotification(item, index) : this.getAnnouncement(item, index)
                )
              )}
            </> : null}
          </>)}
      </Translation>
    )
  };

  getAnnouncement = (item: INotification, index: number) => (
    <NoticeBoardContainer
      tabIndex={0}
      status={DOMPurify.sanitize(item.Status)}
      key={index}
      aria-label={this._ReturnNotificationLabel(item)}
    >
      <NotificationAdminPicture
        src={
          item.DetailsJSON.adminDetails.adminPicture
            ? DOMPurify.sanitize(
              item.DetailsJSON.adminDetails.adminPicture
            )
            : ""
        }
        onError={this._GetDefaultImageOnSourceError}
        alt={
          DOMPurify.sanitize(
            item.DetailsJSON.adminDetails.adminFirstName
          ) +
          " " +
          DOMPurify.sanitize(
            item.DetailsJSON.adminDetails.adminLastName
          )
        }
        aria-label={
          DOMPurify.sanitize(
            item.DetailsJSON.adminDetails.adminFirstName
          ) +
          " " +
          DOMPurify.sanitize(
            item.DetailsJSON.adminDetails.adminLastName
          )
        }
      />
      <div className="notification-text-div" key={item.NotificationId}>
        <p className="notification-subheading">
          <span className="username">
            {DOMPurify.sanitize(
              item.DetailsJSON.adminDetails.adminFirstName
            )}
          </span>
          <span className="notification-seperator">|</span>
          <span className="timestamp">
            {this._getDateMoment(item.CreateDateTime)}
          </span>
        </p>
        <TooltipHost
          key={'course'}
          content={DOMPurify.sanitize(item.Message, DOMPurifyOptions)}
          directionalHint={DirectionalHint.bottomLeftEdge}
          calloutProps={{ gapSpace: 0 }}
        >
          <div
            className="notification-text"
            dangerouslySetInnerHTML={{
              __html: DOMPurify.sanitize(item.Message, DOMPurifyOptions),
            }}
          />
        </TooltipHost>
      </div>
    </NoticeBoardContainer>
  );

  getNotification = (item: INotification, index: number) => (
    <NotificationContainer
          tabIndex={0}
          status={item.Status}
          onClick={this._ActionOnNotificationClick.bind(this, item)}
          onKeyPress={this._ActionOnNotificationClick.bind(this, item)}
          key={index}
          aria-label={this._ReturnNotificationLabel(item)}
        >
          <Translation>
            {(translate) => (
              <React.Fragment>
                {item.Entity !== "DownloadedLesson" ? (
                  <>
                    <NotificationAdminPicture
                      src={
                        item.DetailsJSON.adminDetails.adminPicture
                          ? DOMPurify.sanitize(
                              item.DetailsJSON.adminDetails.adminPicture
                            )
                          : ""
                      }
                      onError={this._GetDefaultImageOnSourceError}
                      alt={
                        DOMPurify.sanitize(
                          item.DetailsJSON.adminDetails.adminFirstName
                        ) +
                        " " +
                        DOMPurify.sanitize(
                          item.DetailsJSON.adminDetails.adminLastName
                        )
                      }
                      aria-label={
                        DOMPurify.sanitize(
                          item.DetailsJSON.adminDetails.adminFirstName
                        ) +
                        " " +
                        DOMPurify.sanitize(
                          item.DetailsJSON.adminDetails.adminLastName
                        )
                      }
                    />
                    <div className="notification-text-div">
                      <p className="notification-subheading">
                        <span className="username">
                          {DOMPurify.sanitize(
                            item.DetailsJSON.adminDetails.adminFirstName
                          )}
                        </span>
                        <span className="notification-seperator">|</span>
                        <span className="timestamp">
                          {this._getDateMoment(item.CreateDateTime)}
                        </span>
                      </p>
                      <TooltipHost
                        key={'course'}
                        content={DOMPurify.sanitize(
                          this._CheckNotificationAction(item, translate),
                          DOMPurifyOptions
                        )}
                        directionalHint={DirectionalHint.bottomLeftEdge}
                        calloutProps={{ gapSpace: 0 }}
                      >
                        <p
                          className="notification-text"
                          dangerouslySetInnerHTML={{
                            __html: DOMPurify.sanitize(
                              this._CheckNotificationAction(item, translate),
                              DOMPurifyOptions
                            ),
                          }}
                        />
                      </TooltipHost>
                    </div>
                  </>
                ) : (
                  <>
                    <DeletedNotificationPicture>
                      <Icon iconName="Alert" styles={alertIconStyle} />
                    </DeletedNotificationPicture>
                    <div className="notification-text-div">
                      <TooltipHost
                        key={'course'}
                        content={DOMPurify.sanitize(
                          this._CheckNotificationAction(item, translate),
                          DOMPurifyOptions
                        )}
                        directionalHint={DirectionalHint.bottomLeftEdge}
                        calloutProps={{ gapSpace: 0 }}
                      >
                        <p
                          className="notification-text"
                          dangerouslySetInnerHTML={{
                            __html: DOMPurify.sanitize(
                              this._CheckNotificationAction(item, translate),
                              DOMPurifyOptions
                            ),
                          }}
                        />
                      </TooltipHost>
                      <p className="notification-subheading">
                        <span className="timestamp">
                          {this._getDateMoment(item.CreateDateTime)}
                        </span>
                      </p>
                    </div>
                  </>
                )}
              </React.Fragment>
            )}
          </Translation>
        </NotificationContainer>
  );

  private _RenderNotifications(isAnnouncement: boolean): JSX.Element | JSX.Element[] {
    return isAnnouncement
      ? this.RenderAnnouncements()
      : this.RenderAnnouncements(true);
  }

  /**
   * Get Default Image On Source Error
   *
   * @private
   * @param {React.SyntheticEvent<HTMLImageElement>} event
   * @memberof NotificationPanel
   */
  private _GetDefaultImageOnSourceError(
    event: React.ChangeEvent<HTMLImageElement>
  ): void {
    event.preventDefault();
    event.target.src = require("../../assets/default_profile.svg");
  }

  private _GetNotificationEmptyIcon(): string {
    return require("../../assets/notification_empty.svg");
  }

  /**
   * Compute Panel responsive width
   *
   * @private
   * @returns {string}
   * @memberof ProfilePanel
   */
  private _GetResponsiveWidth(): string {
    const isLargeScreen = window.matchMedia("(min-width: 520px)");
    if (isLargeScreen.matches) {
      return "520px";
    } else {
      return "100%";
    }
  }

  private _ActionOnNotificationClick(item: INotification): void {
    switch (item.Type) {
      case NotificationType.Announcement:
        this._ActionOnAnnouncementClick(item);
        this._OpenAnnouncementModal(this.props.uistate.showNotificationPanel);
        this._ClosePanel();
        break;
      case NotificationType.Notification:
        this._changeStatusAsAction(item);
        break;
    }
    return undefined;
  }

  private _CheckNotificationAction(
    item: INotification,
    translate: WithTranslation["t"]
  ): string {
    switch (item.Action) {
      case "CourseEnrollment":
        return translate("AddedToCourseByAdmin", {
          0: item.DetailsJSON.CourseName,
        }) as string;
      case "CourseAssignment":
        return translate("AddedToNewCourse", {
          0: item.DetailsJSON.CourseName,
        }) as string;
      case "DeletedLesson":
        return translate("DeletedLesson", {
          0: item.DetailsJSON.LessonName,
          1: item.DetailsJSON.CourseName,
        }) as string;
      default:
        return item.Message;
    }
  }

  private _ActionOnAnnouncementClick(item: INotification): void {
    if (item.Status !== "ActionPerformed") {
      const array = NotificationIdsForStatusUpdate(
        new Array(item),
        "ActionPerformed"
      );
      if (array.length > 0) {
        this.props.dispatch(
          PutUpdateNotificationRequest.create({ notificationArray: array })
        );
      }
    }
  }

  private _OnDismissPanel(): void {
    this.props.dispatch(HideNotificationPanel.create({}));
  }

  private _ShowMoreNotification(
    value: string,
    event: React.MouseEvent<HTMLAnchorElement>
  ): void {
    event.preventDefault();
    if (this.props.notification.nextpageentity.NextPageLink) {
      this.props.dispatch(
        GetNotificationRequest.create({
          pagingUrl: value,
          adminNotificationOnly: false,
          retrieveOnlyAnnouncements: false,
        })
      );
      if (value !== "") {
        const array = NotificationIdsForStatusUpdate(
          this.props.notification.notifications,
          "ALL"
        );
        if (array.length > 0) {
          this._UpdateNotificationStatus(array, "Read");
        }
      }
    }
  }

  private _ShowMoreAnnouncement(
    value: string,
    event: React.MouseEvent<HTMLAnchorElement>
  ): void {
    event.preventDefault();
    if (this.props.announcement.nextpageentity.NextPageLink) {
      this.props.dispatch(
        GetAnnouncementRequest.create({
          pagingUrl: value,
          adminNotificationOnly: false,
          retrieveOnlyAnnouncements: true,
        })
      );
      if (value !== "") {
        const array = NotificationIdsForStatusUpdate(
          this.props.announcement.announcements,
          "ALL"
        );
        if (array.length > 0) {
          this._UpdateNotificationStatus(array, "Read");
        }
      }
    }
  }

  private _changeStatusAsAction(item: INotification): void {
    if (item.Status !== "ActionPerformed") {
      const array = NotificationIdsForStatusUpdate(
        new Array(item),
        "ActionPerformed"
      );
      if (array.length > 0) {
        this.props.dispatch(
          PutUpdateNotificationRequest.create({ notificationArray: array })
        );
      }
      this._Redirect(item);
    } else {
      this._Redirect(item);
    }
  }

  private _Redirect(notification: INotification): void {
    if (notification.Entity === "Forum") {
      const courseItemIds = Object.keys(this.props.lessons.lessons);
      const courseItem = courseItemIds.reduce(
        (acc: number | undefined, curr: string) => {
          if (
            this.props.lessons.lessons[curr].ItemType === CourseItemType.Lesson
          ) {
            const currItem = this.props.lessons.lessons[curr] as ILessonItem;
            if (currItem.Data.Id === notification.DetailsJSON.LessonId) {
              acc = parseInt(curr, 10);
            }
          }
          return acc;
        },
        undefined
      );
      window.location.href = `#/course/${
        notification.DetailsJSON.CourseId
      }/item/${courseItem ? courseItem : "null"}`;
    } else if (notification.Entity === "Course") {
      window.location.href = `#/course/${notification.DetailsJSON.CourseId}/item/null`;
    } else if (notification.Entity === "DownloadedLesson") {
      window.location.href = `#/downloads
`;
    }
    this._ClosePanel();
  }

  private _getDateMoment(dateTime: string): string {
    const newDate = moment(dateTime).format("MMM DD YYYY hh:mm A");
    return newDate;
  }

  private _OpenAnnouncementModal(isAnnouncement: boolean): void {
    this.props.dispatch(ShowNoticeBoardPanel.create({}));
  }

  private _UpdateNotificationStatus(
    array: INotification[],
    readtype: string
  ): void {
    this.props.dispatch(
      PutUpdateNotificationRequest.create({ notificationArray: array })
    );
  }

  /**
   * Hides the Panel
   *
   * @private
   * @memberof NotificationPanel
   */
  private _ClosePanel(): void {
    this.props.dispatch(HideNoticeBoardPanel.create({}));
    this.props.dispatch(HideNotificationPanel.create({}));
  }
}

const mapStateToProps = (state: IAppState) => ({
  notification: state.notification,
  uistate: state.ui,
  profile: state.profile,
  announcement: state.announcement,
  lessons: state.lessons,
  user: state.user.userDetails,
});

export default connect(mapStateToProps)(NotificationPanel);
