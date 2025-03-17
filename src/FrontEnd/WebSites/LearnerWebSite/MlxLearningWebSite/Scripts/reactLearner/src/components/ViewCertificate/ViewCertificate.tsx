import React from 'react';
import { Translation } from 'react-i18next';
import { Modal } from '@fluentui/react/lib/Modal';
import { ActionButton, IconButton } from '@fluentui/react';
import { Document, Page } from 'react-pdf/entry.webpack';
import DOMPurify from 'dompurify';
import { ModalContainer, ModalHeading, ModalName, DocumentDiv, CertificateModalStyles } from './styles';
import EmptyStateNotification from '../../components/EmptyStateNotification';
import { CertificateStatus } from '../../redux/course/models';
import { EmptyStateWrapper } from '../../styles';

const CertificateGenFallbackImage = require('../../assets/Certificate_locked_state.svg');

interface IProps {
  certificateUrl: string;
  closeModal: () => void;
  isOpen: boolean;
  title: string;
  status: number; //Todo: Learner certificate status 
}

export const ViewCertificateModal = (props: IProps) => {
  return (
    <Modal
      isOpen={props.isOpen}
      onDismiss={props.closeModal}
      className="certificate-modal"
      styles={CertificateModalStyles(props.status === CertificateStatus.NoActionNeeded)}
    >
        <Translation>
          {(translate) =>
            <ModalContainer className="view-certificate-modal">
              <ModalHeading>
                <ModalName>{props.title}</ModalName>
                {props.status === CertificateStatus.NoActionNeeded && 
                <ActionButton
                  iconProps={{ iconName: 'Download' }}
                  onClick={() => {
                    window.open(props.certificateUrl, '_blank');
                  }}
                  className="download-certificate">
                  {translate('DownloadCert')}
                </ActionButton>}
                <IconButton
                  aria-label="close"
                  iconProps={{ iconName: 'ChromeClose' }}
                  styles={{
                    root: {
                      position: 'absolute',
                      right: 10,
                    }
                  }}
                  onClick={props.closeModal}
                />
              </ModalHeading>
              {(props.status === CertificateStatus.NoActionNeeded ?
              <><DocumentDiv>
                <Document file={DOMPurify.sanitize(props.certificateUrl)}>
                  <Page scale={1} pageNumber={1} />
                </Document>
              </DocumentDiv>
              <ActionButton
                iconProps={{ iconName: 'Download' }}
                onClick={() => {
                  window.open(props.certificateUrl, '_blank');
                } }
                className="download-certificate-mobile">
                  {translate('Download')}
              </ActionButton></> :
              <EmptyStateWrapper>
                <EmptyStateNotification
                  image={CertificateGenFallbackImage}
                  headerId={'CertificateGenerationText'}
                  subHeaderId={'CertificateGenerationSubText'}
                  name="Your certificate is being generated"/>
              </EmptyStateWrapper>)}
            </ModalContainer>
          }
        </Translation>
    </Modal>
  );
};
