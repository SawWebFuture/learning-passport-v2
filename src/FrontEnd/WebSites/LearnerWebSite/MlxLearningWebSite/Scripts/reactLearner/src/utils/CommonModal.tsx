import React from 'react';
import { Modal } from '@fluentui/react/lib/Modal';
import { IconButton } from '@fluentui/react';
import styled from '../config/styled-components';
import { getTheme } from '@fluentui/react/lib/Styling';

const { fonts, spacing } = getTheme();

export const ModalContainer = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  flex: 1;
  height: 100%;
`;

export const ModalHeading = styled.div`
    margin-right: 35px;
    display: flex;
    padding: 16px ${spacing.l1};
`;

export const ModalName = styled.h4`
  flex: 1;
  font-size: ${fonts.xLarge.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  padding-top: 8px;
  margin-right: 23px;
`;

interface IProps {
  closeModal: () => void;
  isOpen: boolean;
  children: string | React.ReactNode;
  title?: string | React.ReactNode;
  hideHeader?: boolean;
  className?: string;
  modalStyles?: object;
  isBlocking?: boolean;
  hideCloseIcon?: boolean;
}

const CommonModal = (props: IProps) => {
  const { isOpen, closeModal, className, modalStyles, isBlocking, hideHeader, title, hideCloseIcon = false } = props;
  return (
    <Modal
      isOpen={isOpen}
      onDismiss={closeModal}
      className={className || "common-modal"}
      styles={modalStyles}
      isBlocking={isBlocking}
    >
      <ModalContainer>
        {!hideHeader && (
          <ModalHeading>
            <ModalName>{title}</ModalName>
            {!hideCloseIcon && (
              <IconButton
                iconProps={{ iconName: 'ChromeClose' }}
                styles={{
                  root: {
                    position: 'absolute',
                    right: 10
                  }
                }}
                onClick={closeModal}
              />
            )}
          </ModalHeading>
        )}
        {props.children}
      </ModalContainer>
    </Modal>
  );
};

export default CommonModal;