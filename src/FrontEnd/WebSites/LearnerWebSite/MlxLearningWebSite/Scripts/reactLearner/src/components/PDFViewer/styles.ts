import styled, { StyledProps } from '../../config/styled-components';
import { Document, Page } from 'react-pdf/entry.webpack';
import { IButtonStyles, getTheme } from 'office-ui-fabric-react';
import { AutoSizer } from 'react-virtualized';

const { palette, effects, spacing }  = getTheme();
type PdfActionProps = StyledProps<{ position: 'top' | 'bottom' }>;

export const PdfContainer = styled(Document)`
  position: absolute;
  top: 0;
  right: 0;
  left: 0;
  bottom: 0;
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  align-items: center;
  overflow-y: auto;
  width: 100%;

  & > .react-pdf__message--error, .react-pdf__message--loading {
    position: absolute;
    top: 0;
    right: 0;
    left: 0;
    bottom: 0;
    display: -webkit-flex;
    display: flex;
    align-items: center;
    justify-content: center;
  }
`;

export const StyledPage = styled(Page)`
  box-shadow: 0 0 4px 2px rgba(0,0,0,.12);
  margin: 24px 0;
  html[dir='rtl'] & {
    direction: ltr;
    unicode-bidi: plaintext;
  }
`;
export const PdfActions = styled.div`
  position: absolute;
  ${(props: PdfActionProps) => props.position}: ${spacing.l1};
  right: 48px;
  display: -webkit-flex;
  display: flex;
  flex-direction: column;

  @media screen and (max-width: 425px) {
    right: 20px;
    ${(props: PdfActionProps) => props.position}: 8px;
  }
`;

export const FabIconButton: Partial<IButtonStyles> = {
  root: {
    padding: spacing.l1,
    borderRadius: '50%',
    background: palette.white,
    boxShadow: effects.elevation4,
    marginBottom: 16,
    selectors: {
      '&:hover': {
        boxShadow: effects.elevation64
      }
    },
    [`@media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px))`]:{
      padding : 5,
      marginBottom: 4
    }
  }
};

export const StyledAutoSizer = styled(AutoSizer)`
  width: inherit !important;
`;
