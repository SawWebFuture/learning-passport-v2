import styled, { StyledProps } from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { IButtonStyles } from 'office-ui-fabric-react/lib/Button';
import { IIconProps } from 'office-ui-fabric-react';

const { fonts, palette, spacing, effects } = getTheme();

export const ExternalLinkWrapper = styled.div`
  display: --webkit-flex;
  display: flex;
  flex: 1;
  flex-direction: column;
  overflow-y: auto;
  align-items: center;
  justify-content: flex-start;
  background: #fafafa;
  width: 100%;
  padding: ${spacing.l2} 0;
  @media (max-width: 776px) {
    padding: ${spacing.s1} 0;
  }
`;

export const ExternalCard = styled.div`
  margin: 16px auto;
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: ${(props: StyledProps<{}>) => props.theme.largePadding * 4}px ${(props: StyledProps<{}>) => props.theme.largePadding * 10}px;
  box-shadow: ${effects.elevation16};
  max-width: ${(props: StyledProps<{}>) => props.theme.quizCardMaxWidth};
  background: ${palette.white}};
  border-radius: 4px;

  @media (max-width: 776px){
    width: calc(100% - 80px);
    padding: 5px 5px 10px 5px;
    margin: 8px auto;
    box-shadow: unset;
    background: unset;
    border-radius: unset;
  }
`;

export const ExternalImage = styled.img`
  justify-self: center;
  max-width: 240px;
  @media (max-width: 776px){
    max-width: 100px;
    max-height: 80px;
  }

  @media (max-width: 330px){
    display: none;
  }
`;

export const ExternalHeader = styled.div`
  margin: 5px 2px;
  font-size: ${fonts.large.fontSize};
  font-weight: ${fonts.large.fontWeight}px;
  color: ${palette.neutralPrimary};
`;

export const ExternalDetails = styled.div`
  margin: 5px 15px;
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  color: ${palette.neutralPrimaryAlt};
  text-align: center;
`;

export const ViewLessonButtonStyles: IButtonStyles = {
  root: {
    minWidth: 120,
    maxWidth: 120,
    marginLeft: 16,
    marginTop: 20,
    color: `${palette.white}`,
    backgroundColor: `${palette.themePrimary}`,
    borderRadius: 5,
    selectors: {
      '@media (max-width: 776px)': {
        marginTop: 8,
        minHeight: 30
      }
    }
  },
  iconHovered: { color: `${palette.white}` },
  labelHovered: { color: `${palette.white}` },
  flexContainer: { flexDirection: 'row-reverse', height: 'fit-content' }
};

export const ArrowUpRightIcon: IIconProps = { iconName: 'ArrowUpRight', styles: { root: {color: `${palette.white}`} } };