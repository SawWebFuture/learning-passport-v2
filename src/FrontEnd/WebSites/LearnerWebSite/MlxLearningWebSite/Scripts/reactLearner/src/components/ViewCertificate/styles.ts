import styled from '../../config/styled-components';
import { getTheme } from '@fluentui/react/lib/Styling';

const { fonts, palette, spacing } = getTheme();

export const CertificateModalStyles = (isNoAction : boolean) => ({
  root: {
    '&.certificate-modal': {
      '.ms-Dialog-main': {
        height: '88%',
        width: '57%',
        overflow: 'hidden',
        '@media (max-width: 480px)': {
          maxWidth: '100%',
          height: '100%',
          width: '100%',
          maxHeight: '100%',
        },
        '@media (min-width: 481px) and (max-width: 1024px)': {
          width: '90%'
        },
        [`@media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px))`]:{
          overflow: isNoAction ? 'hidden' : 'hidden scroll'
        }
      },
      '.ms-Modal-scrollableContent': {
        overflow: 'hidden',
        height: '100%'
      }
    },
  }
});

export const DocumentDiv = styled.div`
    height: calc(100% - 126px);
    background-color: #F5F5F5;
    padding : 24px 32px 30px;
    flex-grow: 1;
    @media (max-width: 480px) {
        padding : 24px 10px 30px;
        background-color: #FFF;
        height: 52%;
        flex-grow: 0;
    }
    @media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) {
      height: 100%;
      overflow: scroll;  
    }
`;
export const ModalHeading = styled.div`
    margin-right: 35px;
    display: flex;
    padding: 16px ${spacing.l1};
    .download-certificate {
        background-color: ${palette.themePrimary};
        color: #F5F5F5;
        .ms-Icon {
            color: #F5F5F5;
        }
    }
    @media (max-width: 480px) {
        .download-certificate {
            display: none;
        }
    }
`;


export const ModalName = styled.h1`
  flex: 1;
  font-size: ${fonts.xLarge.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  padding-top: 8px;
  margin-right: 23px;
`;

export const ModalContainer = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  flex: 1;
  &.view-certificate-modal {
    display: block;
    overflow: hidden;
    height: 100%;
    .react-pdf__Document {
      height: 100%;
    }
    .react-pdf__Page {
      position: relative;
      height: 100%;
    }
    .react-pdf__Page__canvas {
        width: 100% !important;
        height: 100% !important;
        @media (max-width: 480px) {
          height: 100% !important;
        }
    }
    .download-certificate-mobile {
      display: none;
    }
    @media (max-width: 480px) {
      .download-certificate-mobile {
        display: block;
        width: 40%;
        margin: 0 auto;
        .ms-Button-flexContainer {
          justify-content: center;
        }
        .ms-Button-label {
            color: ${palette.themePrimary} !important;
        }
        .ms-Icon {
            color: ${palette.themePrimary};
        }
      }
    }
  }
`;