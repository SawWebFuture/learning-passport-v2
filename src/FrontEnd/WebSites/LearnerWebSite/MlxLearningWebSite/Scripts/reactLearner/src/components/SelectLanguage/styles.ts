import { getTheme, IButtonStyles, IPanelStyleProps, IPanelStyles,IStyle } from "@fluentui/react";
import styled, { StyledProps } from "styled-components";

const { fonts } = getTheme();

export interface ISearchBoxStyles {
  root?: IStyle;

}


export const PanelHeader = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  padding: 14px 8px;
  align-items: center;
  justify-content: space-between;
  height: 40px;
  border-bottom: 1px solid #dedede;
  background:  ${(props: StyledProps<{}>) => props.theme.themePrimary};
`;

export const OptionsPanelBackButton: IButtonStyles = {
    icon: {
      fontSize: fonts.xLarge.fontSize,
      fontWeight: fonts.smallPlus.fontWeight,
      color: 'white',
      alignSelf: 'flex-start',
    },
    flexContainer: {
      height: 'auto'
    }
  };
  export const SearchBoxPanel: ISearchBoxStyles = {
    root:{
      '@media screen and (max-width: 481px)': {
        border: '0px',
        backgroundColor: '#F1F1F1',
        height: '48px',
        margin: '12px 8px 8px'
    },
  }
  };

export const PanelHeaderText = styled.div`
  font-size: ${fonts.large.fontSize};
  font-weight: ${fonts.large.fontWeight};
  display: flex;
  flex: 1;
  align-items: center;
  
  &  > button {
    margin-right: 10px;
  }
  color: white;
`;
