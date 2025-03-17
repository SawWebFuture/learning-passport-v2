import * as React from 'react';
import DOMPurify from 'dompurify';
import { Panel, PanelType} from 'office-ui-fabric-react/lib/Panel';
import { Translation, Trans as Translate } from 'react-i18next';
import { PanelContainer } from '../AppMenuPanel/styles';
import { PanelCaption} from '../ProfilePanel//styles';
import { connect } from 'react-redux';
import { IAppState } from '../../redux/models';
import { IUIState } from '../../redux/ui/models';
import { Dispatch } from 'redux';
import {
  ForumPanelStyle,
  ChatContainerDiv,
  ChatAvatar,
  ChatReplyAvatar,
  ReplyTextField,
  FooterWrapper,
  SendIconButton,
  TimeStamp
} from './styles';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react/lib/Spinner';
import { PostLessonForumsRequest } from  '../../redux/forum/actions';
import { IForumsState, IForum } from '../../redux/forum/model';
import { TextField, TextFieldBase } from 'office-ui-fabric-react/lib/TextField';
import { Link } from 'office-ui-fabric-react/lib/Link';
import moment from 'moment';
import { IForumPostRequest } from '../../api/models';
import { PanelHeader, IconButtonChromeClose, SpinnerStyles, EmptyStateWrapper } from '../../styles';
import EmptyStateNotification from '../EmptyStateNotification';
import { toastHelper } from '../../utils/toastHelper';
import { INotificationType } from '../AppNotification/AppNotification';
import { getRTL } from 'office-ui-fabric-react/lib/Utilities';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';
interface IProps {
  dispatch: Dispatch;
  hidePanel: () => void;
  showPanel: boolean;
  forum: IForumsState;
  uistate: IUIState;
  lessonId?: string;
  userProfile: string;
}

interface IState {
  messageText?: string;
  parentCommentId?: string;
  forumChatList: IForum[];
  replyInputValues: {
    [key: string]: string | undefined;
  };
}

const { fonts } = getTheme();
const defaultProfilePic = require('../../assets/default_profile.svg');
const FirstToComment = require('../../assets/first_to_comment.svg');
const FailToLoad = require('../../assets/fail_to_load_file.svg');

class ForumChat extends React.Component<IProps, IState> {
  public state: IState = {
    messageText: '',
    parentCommentId: '',
    forumChatList: [],
    replyInputValues: {}
  };

  private _messageInputRef = React.createRef<TextFieldBase>();

  constructor(props: IProps) {
    super(props);
    this._OnDismissPanel = this._OnDismissPanel.bind(this);
    this._RenderChatInput = this._RenderChatInput.bind(this);
    this._RenderForumItem = this._RenderForumItem.bind(this);
    this._OnChangeMessage = this._OnChangeMessage.bind(this);
    this._SendMessage = this._SendMessage.bind(this);
    this._ClosePanel = this._ClosePanel.bind(this);
    this._GetResponsiveWidth = this._GetResponsiveWidth.bind(this);
  }

  public componentDidUpdate(prevProps: IProps, prevState:IState): void {
    const { forum } = this.props;
    if(forum.hasPutError !== prevProps.forum.hasPutError) {
      if(forum.hasPutError && forum.error !== undefined) {
        toastHelper('UnexpectedErrorSubHeading', 'Update_Failed', INotificationType.error, forum.error!.response.Reason);
      }
    }
    // Set forums into state when new data recieved from API
    if (prevProps.forum.forumsById !== this.props.forum.forumsById) {
      this.props.lessonId && this.setState({
        forumChatList: this.props.forum.forumsById[this.props.lessonId]
      });
    }

    if(prevState.forumChatList !== this.state.forumChatList) {
      const forums = this.state.forumChatList;
      forums?.sort((firstForum:IForum, secondForum:IForum) => {
        return moment(firstForum.DatePosted).diff(moment(secondForum.DatePosted));
    });
      this.setState({
        forumChatList:forums
      });
    }

    if ((prevProps.showPanel !== this.props.showPanel) && this.props.showPanel) {
      setTimeout(() => {
        this._messageInputRef.current
        && this._messageInputRef.current.focus();
      }, 100);
    }
  }

  public render(): JSX.Element {
    let forums = this.state.forumChatList;
    forums = forums ? forums : [];
    return (
      <Translation>
      {(translate) =>
        <Panel
          role="tabpanel"
          onRenderNavigation={this._RenderPanelHeader}
          customWidth={this._GetResponsiveWidth()}
          isFooterAtBottom={true}
          isOpen={this.props.showPanel}
          type={PanelType.custom}
          styles={ForumPanelStyle}
          onRenderFooter={
            this.props.forum.loading || this.props.forum.hasGetError ? undefined : this._RenderChatInput
          }
          isLightDismiss={true}
          onLightDismissClick={this._OnDismissPanel}
          onDismiss={this._OnDismissPanel}
          popupProps={{
            ariaLabelledBy: 'forum panel heading',
            tabIndex: -1
          }}
        >
          {this.props.forum.loading ? (
            <Spinner size={SpinnerSize.large} styles={SpinnerStyles} />
          ) : this.props.forum.hasGetError ? (
            <EmptyStateNotification
              image={FailToLoad}
              headerId="UnexpectedErrorHeading"
              subHeaderId="UnexpectedErrorSubHeading"
              name={translate('UnexpectedErrorSubHeading') as string}
            />
          ) : (
            <PanelContainer>
              {forums.length !== 0 ? (
                forums!.map(this._RenderForumItem)
              ) : (
                <EmptyStateWrapper top={this._GetResponsiveWidth() === '100%' ? '60px' : '100px'}>
                  <EmptyStateNotification
                    image={FirstToComment}
                    headerId="LeaveAComment"
                    subHeaderId="LeaveACommentSub"
                    name={translate('LeaveAComment') as string}
                  />
                </EmptyStateWrapper>
              )}
            </PanelContainer>
          )}
        </Panel>
      }
      </Translation>
    );
  }

  private _OnDismissPanel(): void {
    this.props.hidePanel();
  }

  private _RenderForumItem = (forumItem: IForum, index: number) => {
    const replyCount = forumItem!.threadPosts.length;
    if(replyCount) {
      forumItem.threadPosts.sort((firstForum:IForum, secondForum:IForum) => {
        return moment(firstForum.DatePosted).diff(moment(secondForum.DatePosted));
     });
    }
    return (
      <Translation ns={translateNameSpaces} key={index}>
        {(translate) => (
          <ChatContainerDiv>
            <ChatAvatar
              src={forumItem.AuthorProfileImage ? forumItem.AuthorProfileImage : defaultProfilePic}
              alt={forumItem.AuthorName}
              aria-label={forumItem.AuthorName}
            />
            <div className="chat-content-root">
              <p className="chat-content">
                <span className="author">{forumItem.AuthorName}</span>
                <span className="author-message">{forumItem.PostMessage}</span>
              </p>
              <div className="chat-root-info">
                <Link
                  onClick={this._ToggleCollapse.bind(this, index)}
                  styles={{
                    root: {
                      marginRight: 8,
                      fontSize: fonts.small.fontSize
                    }
                  }}
                  role="link"
                >
                  {replyCount > 1
                    ? `${replyCount} ${translate('Replies') as string}`
                    : replyCount === 1
                    ? `${replyCount} ${translate('Reply') as string}`
                    : replyCount === 0
                    ? `${translate('Reply') as string} `
                    : `${translate('Reply') as string} `}
                </Link>
                <p className="time-stamp">
                  {this._getDateMoment(forumItem.DatePosted)}
                </p>
              </div>
              {forumItem.isOpened && (
                <div className="chat-replies-container">
                  {forumItem.threadPosts.map(
                    (child: IForum, count: number) => (
                      <ChatContainerDiv key={count}>
                        <ChatReplyAvatar src={child.AuthorProfileImage ? child.AuthorProfileImage : defaultProfilePic} />
                        <div className="chat-content-root">
                          <p className="chat-content">
                            <span className="author">{child.AuthorName}</span>
                            <span className="author-message">{child.PostMessage}</span>
                          </p>
                          <TimeStamp>
                            {this._getDateMoment(child.DatePosted)}
                          </TimeStamp>
                        </div>
                      </ChatContainerDiv>
                    )
                  )}
                  <TextField
                    value={this.state.replyInputValues[forumItem.Id]}
                    onChange={this._UpdateReplyInputValue.bind(
                      this,
                      forumItem.Id
                    )}
                    aria-label={translate('Forum_Thread_AddReply', engTranslateOption)}
                    onRenderPrefix={this._RenderReplySuffix}
                    styles={ReplyTextField}
                    placeholder={
                      translate('Forum_Thread_AddReply') as string
                    }
                    // tslint:disable-next-line: jsx-no-lambda
                    onRenderSuffix={() => (
                      <IconButton
                        styles={SendIconButton}
                        iconProps={{ iconName: getRTL() ? 'SendMirrored' : 'Send' }}
                        onClick={this._SendMessage.bind(this, forumItem.Id)}
                        ariaLabel={translate('Forumjs_SubmitReply', engTranslateOption)}
                        role="button"
                        disabled={!this.state.replyInputValues?.[forumItem.Id]?.trim()}
                        data-automation-id="send-reply-comment-btn"
                      />
                    )}
                  />
                </div>
              )}
            </div>
          </ChatContainerDiv>
        )}
      </Translation>
    );
  }

  private _RenderPanelHeader = (): JSX.Element => (
    <PanelHeader>
      <PanelCaption id="panel-heading">
        <Translate i18nKey="Comments" />
      </PanelCaption>
      <Translation ns={translateNameSpaces}>
        {(translate) =>
          <IconButton
            styles={IconButtonChromeClose}
            iconProps={{ iconName: 'ChromeClose' }}
            onClick={this._ClosePanel}
            ariaLabel={translate("Close", engTranslateOption)}
            role="button"
          />
        }
      </Translation>
    </PanelHeader>
  )

  private _ClosePanel(): void {
    this.props.hidePanel();
  }

  private _ToggleCollapse(index: number | undefined, event: React.MouseEvent<HTMLAnchorElement>): void {
    event.preventDefault();
    const forumChatList: IForum[] = this.state.forumChatList;
    const updatedItem: IForum = {
      ...this.state.forumChatList[index!],
      isOpened: !this.state.forumChatList[index!].isOpened
    };
    forumChatList.splice(index!, 1, updatedItem);
    this.setState({ forumChatList });
  }

  private _RenderChatInput(): JSX.Element {
    const { forum } = this.props;
    return (
      <Translation ns={translateNameSpaces}>
        {(translate) => (
          <FooterWrapper>
            {forum.loadingPost ? (
              <Spinner size={SpinnerSize.medium} />
            ) : (
              <TextField
                ariaLabel={translate('AddaComment', engTranslateOption)}
                componentRef={this._messageInputRef}
                styles={ReplyTextField}
                placeholder={translate('AddaComment') as string}
                value={this.state.messageText}
                onChange={this._OnChangeMessage}
                onRenderPrefix={this._RenderReplySuffix}
                // tslint:disable-next-line: jsx-no-lambda
                onRenderSuffix={() => (
                  <IconButton
                    styles={SendIconButton}
                    iconProps={{ iconName: getRTL() ? 'SendMirrored' : 'Send' }}
                    onClick={this._SendMessage.bind(this, undefined)}
                    ariaLabel={translate('SendComment', engTranslateOption)}
                    role="button"
                    disabled={!this.state.messageText?.trim()}
                    data-automation-id="send-comment-btn"
                  />
                )}
              />
            )}
          </FooterWrapper>
        )}
      </Translation>
    );
  }

  /**
   *
   *
   * @private
   * @returns {string}
   * @memberof ForumChat
   */
  private _GetResponsiveWidth(): string {
    const isLargeScreen = window.matchMedia('(min-width: 520px)');
    if (isLargeScreen.matches) {
      return '520px';
    } else {
      return '100%';
    }
  }

  private _RenderReplySuffix = () => (
    <Translation ns={translateNameSpaces}>
      {(translate) => (
        <ChatAvatar
          src={this.props.userProfile ? DOMPurify.sanitize(this.props.userProfile) : defaultProfilePic}
          alt={translate('Reply')}
          aria-label={translate('Reply', engTranslateOption)}
        />
      )}
    </Translation>
  );

  private _SendMessage(parentPost: string | undefined, event: React.MouseEvent<HTMLButtonElement>): void {
    const message: IForumPostRequest = {
      ParentPost: parentPost,
      PostMessage: parentPost ? this.state.replyInputValues[parentPost] : this.state.messageText,
    };

    if (message.PostMessage) {
      this.props.dispatch(PostLessonForumsRequest.create({
        lessonId: parseInt(this.props.lessonId!, 10),
        req: message
      }));
      parentPost
        ? this.setState({ replyInputValues: {
          ...this.state.replyInputValues,
          [parentPost]: ''
        }})
      : this.setState({ messageText: '' });
    }
    const scrollContainerDiv = document.getElementsByClassName('ms-Panel-scrollableContent')[0];
    scrollContainerDiv.scrollTop = scrollContainerDiv.scrollHeight;
  }

  private _UpdateReplyInputValue(
    id: string,
    event: React.FormEvent<HTMLInputElement | HTMLTextAreaElement |string >,
    message?: string
  ): void {
    event.preventDefault();
    this.setState({
      replyInputValues: {
        ...this.state.replyInputValues,
        [id]: message
      }
    });
  }

  private _getDateMoment(dateTime: string): string {
    const newDate = new Date(dateTime);
    return newDate.toLocaleDateString() +' '+  newDate.toLocaleTimeString();
  }

  private _OnChangeMessage(event: React.FormEvent<HTMLInputElement | HTMLTextAreaElement |string >, message?: string): void {
    this.setState({ messageText: message });
  }
}

const mapStateToProps = (state: IAppState) => ({
  uistate: state.ui,
  forum: state.forum,
  userProfile: state.user.userDetails.ProfilePicUrl
});

export default connect(mapStateToProps)(ForumChat);
