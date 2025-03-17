import styled, { StyledProps } from '../../config/styled-components';
import { IModalStyles } from 'office-ui-fabric-react/lib/Modal';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { fonts, palette, spacing } = getTheme();
type ModalImageProps = StyledProps<{ image: string }>;

export const DialogStyles: Partial<IModalStyles> = {
  main: {
    width: 'calc(100vw - 32px)',
    maxWidth: 480,
    position: 'relative',
    overflow: 'hidden'
  },
  scrollableContent: {
    maxHeight: 'calc(100vh - 90px)',
    marginBottom: 56,
    overflow: 'auto'
  }
};

export const ModalHeading = styled.h4`
  font-size: ${fonts.xLarge.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  margin-bottom: 8px;
`;

export const ModalListContainer = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  padding: 16px ${spacing.l1};
  flex: 1;
`;

export const ModalListItem = styled.div`
  display: -webkit-flex;
  display: flex;
  padding: 4px 0;
  flex-direction: row;
  align-items: flex-start;

  & .bullet {
    margin-top: 8px;
    min-height: 4px;
    min-width: 4px;
    border-radius: 50%;
    background: ${palette.themePrimary};
    margin-right: 8px;
    html[dir="rtl"] & {
      margin-right: 0px;
      margin-left: 8px;
    }
  }

  & p {
    font-size: ${fonts.smallPlus.fontSize};
    font-weight: ${fonts.smallPlus.fontWeight};
    line-height: ${spacing.l1};
  }
  html[dir="rtl"] & {
    text-align: right;
    unicode-bidi: plaintext;
  }
`;

export const ModalActions = styled.div`
  position: absolute;
  bottom: 0;
  right: 0;
  left: 0;
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  justify-content: flex-end;
  align-items: center;
  height: 56px;
  padding: 0 16px;
  border-top: 1px solid ${palette.neutralQuaternaryAlt};
`;

export const ModalDesc = styled.p`
  margin: 8px 0px;
  font-size: ${fonts.smallPlus.fontSize};
  font-weight: ${fonts.smallPlus.fontWeight};
`;

export const ModalImage = styled<{ image: string }, 'div'>('div')`
  width: 100%;
  padding-top: 50%;
  background: url("${(props: ModalImageProps) => props.image}");
  background-size: cover;
  background-position: top center;
  border-bottom: 1px solid ${palette.neutralQuaternaryAlt};
`;