import { Icon } from "@fluentui/react";
import * as React from "react";
import { Trans as Translate } from "react-i18next";
import {
  DeletedContentNotification,
  deleteNotificationStyles,
  DismissButton,
  NotificationText,
  ReviewButton,
} from "./style";

interface IProps {
  reviewContent: () => void;
  dismissModal: () => void;
}

class ActiveDeletedItemsNotification extends React.Component<IProps> {
  public render(): JSX.Element {
    return (
      <DeletedContentNotification>
        <Icon iconName="Error" styles={deleteNotificationStyles} />
        <NotificationText>
          <Translate i18nKey="ContentDeletedNotification" />
        </NotificationText>
        <ReviewButton onClick={this.props.reviewContent}>
          <Translate i18nKey="Review" />
        </ReviewButton>
        <DismissButton onClick={this.props.dismissModal}>
          <Translate i18nKey="Dismiss" />
        </DismissButton>
      </DeletedContentNotification>
    );
  }
}

export default ActiveDeletedItemsNotification;
