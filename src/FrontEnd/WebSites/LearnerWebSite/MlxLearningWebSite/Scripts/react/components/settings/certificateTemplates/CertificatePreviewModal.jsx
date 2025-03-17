import React from 'react';
import { Modal } from '@fluentui/react/lib/Modal';
import { IconButton } from '@fluentui/react/lib/Button';

const CertificatePreviewModal = ({ url, isOpen, closeModal, translate }) => (
  <Modal
    ariaLabel="Preview Certificate Template"
    isOpen={isOpen}
    isBlocking={true}
  >
    <div className="preview-modal">
      <div className="ms-modalExample-header">
        <span className="preview-modal-header">{translate('CertificatePreview')}</span>
        <IconButton
          iconProps={{ iconName: 'Cancel' }} 
          className="closeButton ms-fontColor-white ms-fontColor-white--hover"           
          onClick={closeModal} 
          ariaLabel='close'
        />
      </div>
      <iframe title={translate('CertificatePreview')} aria-label="Certificate Preview" className="modal-iframe" src={url}></iframe>
    </div>
  </Modal>
);

export default CertificatePreviewModal;