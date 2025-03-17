import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { IButtonStyles } from '@fluentui/react';

const { palette, fonts } = getTheme();

interface IScormNavigationActions {
  hide: boolean;
}

export const ResponsiveEmbed = styled.embed`
  position: absolute;
  top: 0;
  right: 0;
  left: 0;
  bottom: 0;
  width: 100%;
  height: 100%;
`;

export const ScormPlayerContainer = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  width: 100%;
  height: 100%;
`;

export const ScormPlayerFrame = styled.iframe`
  height: 100%;
`

export const ScormNavigationActions = styled<IScormNavigationActions, 'div'>('div')`
  display: ${(props: IScormNavigationActions) => props.hide ? 'none': 'flex'};
  align-items: center;
  height: 15%;
  width: 100%;
  border-top: 1px solid ${palette.neutralLight};
  background: ${palette.white};
  flex-direction: row;
  justify-content: flex-end;

  @media (max-width: 776px) {
    height: auto;
    padding: 10px 0;
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    z-index: 3;
  }
`;

export const ScormActionButtonStyles: IButtonStyles = {
  root: {
    margin: '0 15px 0 8px',
    selectors: {
      '@media (max-width: 776px)': {
        margin: '0 8px',
        height: '48px',
      },
      '@media (max-width: 480px)': {
        width: 'calc(50% - 16px)'
      }
    }
  },
};

export const ScormActionButtonText = styled.p`
  font-size: 14px;
  font-weight: 600;
  margin: 0 8px;
  line-height: 100%;
  @media (max-width: 776px) {
    font-size: ${fonts.mediumPlus.fontSize};
  }
`;