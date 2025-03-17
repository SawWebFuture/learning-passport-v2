import { IModalStyles } from '@fluentui/react';
import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { palette, fonts, spacing } = getTheme();

export const ExamStartHeading = styled.p`
  font-size: ${fonts.xxLarge.fontSize};
  font-weight: ${fonts.xLarge.fontWeight};
  color: ${palette.themePrimary};
  line-height: ${spacing.l2};
  text-align: center;
  margin: 8px 0;

  @media (max-width: 776px){
    font-size: ${fonts.large.fontSize};
    font-weight: ${fonts.large.fontWeight};
    line-height: ${spacing.l1};
    margin: 4px 0;
  }
`;

export const ExamStartImage = styled.img`
  max-width: 140px;
  margin: 0px 0 16px;

  @media (max-width: 776px){
    display: none;
  }

  @media (max-height: 630px) {
    display: none;
  }
`;

export const ExamQuestionCount = styled.p`
  text-align: center;
  font-size: ${fonts.mediumPlus.fontSize};
  font-weight: ${fonts.mediumPlus.fontWeight};
  color: ${palette.neutralPrimaryAlt};
  line-height: ${spacing.m};

  @media (max-width: 776px) {
    font-size: ${fonts.small.fontSize};
    font-weight: ${fonts.large.fontWeight};
  }
`;

export const ExamRulesList = styled.ul`
  display: flex;
  flex-direction: column;
  text-align: left;
  margin: 16px;
  flex-grow: 0;
  align-self: center;
  html[dir="rtl"] & {
    text-align: right;
    unicode-bidi: plaintext;
  }

	@media (max-height: 400px) {
		flex-direction: row;
	}

  @media (max-width: 776px) {
    max-width: 80%;
    margin: 8px;
  }
`;

export const ExamRule = styled.li`
  &::before {
    content: "•";
    font-weight: ${fonts.tiny.fontWeight};
    color: ${palette.themePrimary};
    display: inline-block;
    width: 1em;
    margin-left: -1em;
    html[dir="rtl"] & {
      margin-right: -1em;
      margin-left: 0em;
    }
  }
`;

export const ExamRuleText = styled.p`
  display: inline-table;
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.mediumPlus.fontWeight};
  line-height: ${spacing.l1};
  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
  & b {
    font-weight: ${fonts.tiny.fontWeight};
  }

  @media (max-width: 776px) {
    font-size: ${fonts.smallPlus.fontSize};
    font-weight: ${fonts.smallPlus.fontWeight};
    line-height: ${spacing.m};
  }
`;

export const ExamStartActions = styled.div`
  max-width: 100%;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;

  & .start-test-link {
    font-weight: 600;
    box-sizing: border-box;
    border: 1px solid ${palette.themePrimary};
    text-decoration: none;
    padding: 0px 16px;
    border-radius: 2px;
    min-width: 120px;
    height: 32px;
    background-color: ${palette.themePrimary};
    color: #fff;
    display: flex;
    justify-content: center;
    align-items: center;
    margin-top: 10px;

    @media (max-width: 776px) {
      margin-top: 0px;
      padding: 0px 8px;
    }
  }

  @media (max-width: 776px) {
    max-width: 90%;
  }
`;

export const ExamStartSubHeading = styled.p`
  font-size: ${fonts.mediumPlus.fontSize};
  font-weight: ${fonts.mediumPlus.fontWeight};
  line-height: ${spacing.l1};
  color: ${palette.neutralPrimary};
  margin: 8px 0;
  text-align: center;

  @media (max-width: 776px) {
    font-size: ${fonts.smallPlus.fontSize};
    font-weight: ${fonts.smallPlus.fontWeight};
    line-height: ${spacing.m};
  }
`;

export const PracticeQuizSubHeading = styled.p`
  font-size: ${fonts.large.fontSize};
  font-weight: ${fonts.large.fontWeight};
  line-height: ${spacing.l1};
  text-align: center;
  margin: 16px 0;
  flex-grow: 0;

  @media (max-width: 776px) {
    font-size: ${fonts.mediumPlus.fontSize};
    line-height: ${spacing.m};
  }
`;

export const dialogBoxStyle: Partial<IModalStyles> = {
  main: {
    selectors: {
      'html[dir="rtl"] &': {
          unicodeBidi: 'plaintext'
      }
    }
  }
};
