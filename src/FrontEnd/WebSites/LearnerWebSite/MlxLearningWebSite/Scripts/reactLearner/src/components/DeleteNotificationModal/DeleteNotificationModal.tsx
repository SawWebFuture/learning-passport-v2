import { Icon, IconButton, Modal } from "@fluentui/react";
import * as React from "react";
import { Trans as Translate } from "react-i18next";
import {
  DownloadsButton,
  errorIconStyle,
  mainModal,
  ModalBody,
  ModalContainer,
  ModalContent,
  ModalHeading,
  ModalName,
  RemindLaterButton,
} from "./style";

interface IProps {
  closeModal: () => void;
  reviewContent: () => void;
  remindLater: () => void;
}

class DeleteNotificationModal extends React.Component<IProps> {
  public render(): JSX.Element {
    return (
      <Modal isOpen={true} styles={mainModal}>
        <ModalContainer>
          <Icon iconName="Error" styles={errorIconStyle} />
          <ModalHeading>
            <ModalName>
              <Translate i18nKey="DownloadContentDeleted" />
            </ModalName>
            <IconButton
              iconProps={{ iconName: "ChromeClose" }}
              styles={{
                root: {
                  position: "absolute",
                  right: 10,
                  selectors: {
                    "@media screen and (max-width: 640px)": {
                      display: "none",
                    },
                  },
                },
              }}
              onClick={this.props.closeModal}
            />
          </ModalHeading>
          <ModalBody>
            <ModalContent>
              <Translate i18nKey="DeletedContentNotification" />
            </ModalContent>
            <DownloadsButton onClick={this.props.reviewContent}>
              <Translate i18nKey="GoToDownloads" />
            </DownloadsButton>
            <RemindLaterButton onClick={this.props.remindLater}>
              <Translate i18nKey="RemindMeLater" />
            </RemindLaterButton>
          </ModalBody>
        </ModalContainer>
      </Modal>
    );
  }
}

export default DeleteNotificationModal;
