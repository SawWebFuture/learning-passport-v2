import styled, { StyledProps } from '../../config/styled-components';
import { IChoiceGroupStyleProps, IChoiceGroupStyles } from 'office-ui-fabric-react/lib/ChoiceGroup';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { IStyleFunctionOrObject } from 'office-ui-fabric-react/lib/Utilities';

const { palette, spacing, fonts } = getTheme();

export const OptionsCardContainer = styled.div`
  margin: 16px auto;
  display: block;
  flex-direction: column;
  padding: ${(props: StyledProps<{}>) => props.theme.largePadding * 2}px;
  max-width: ${(props: StyledProps<{}>) => props.theme.quizCardMaxWidth};

  @media (max-width: 776px){
    background: ${palette.white};
    margin: 0 auto;
    padding: 0;
  }
`;

export const OptionContentContainer = styled.div`
  margin: 0 0 0 8px;
  line-height: ${spacing.l1};
  &.check-box-option {
    min-height: 26px;
    width: 100%;
    -webkit-tap-highlight-color: transparent;
    display: flex;
    flex-direction: row;
    align-items: center;
    background: rgb(255, 255, 255);
    padding: 8px 12px;
    border-radius: 8px;
    margin: ${(props: StyledProps<{ isMobile: boolean }>) => props.isMobile ? '0px 4px' : '4px'};
    overflow-wrap: break-word;
    word-break: keep-all;
    border: 2px solid rgb(234, 234, 234);
    cursor: pointer;
    font-size: 14px;
    margin-right: 20px;
  }
  & figure {
    display: flex;
    align-items: center;
  }
  & picture {
    max-width: 80px;
    max-height: 80px;
  }
  & img {
    max-width: 80px;
    max-height: 80px;
  }
  & figcaption {
    line-height: ${spacing.l1};
    margin: 0 0 0 8px;
  }
  html[dir="rtl"] & {
    margin: 0 8px 0 0;
    unicode-bidi: plaintext;
  }
  html[dir="rtl"] & figcaption {
    margin: 0 8px 0 0;
  }
`;

export const LabelSpan = styled.span``;

export const getOptionsStyles = (isMobile: boolean) : IStyleFunctionOrObject<IChoiceGroupStyleProps, IChoiceGroupStyles> => ({
  applicationRole: {
    flex: 1,
  },
  root: {
    padding: 16,
  },
  flexContainer: {
    selectors: {
      '.ms-ChoiceField': {
        marginTop: isMobile ? 0 : 8,
        selectors: {
          '.ms-ChoiceField-wrapper': {
            width: '100%',
            selectors: {
              'input[type="radio"]:checked+label': {
                border: isMobile ? `2px solid ${palette.neutralLight}` : `2px solid ${palette.themePrimary}`
              },
              '.ms-ChoiceField-field': {
                '-webkit-tap-highlight-color':  'transparent',
                display: 'flex',
                flexDirection: 'row',
                alignItems: 'center',
                background: palette.white,
                padding: 12,
                borderRadius: 8,
                margin: 4,
                wordWrap: 'break-word',
                wordBreak: 'keep-all',
                border: `2px solid ${palette.neutralLight}`,
                cursor: 'pointer',
                fontSize: fonts.medium.fontSize,
                selectors: {
                  '::before': {
                    height: 16,
                    width: 16,
                    top: '50%',
                    left: 12,
                    marginTop: -8
                  },
                  '.ms-ChoiceFieldLabel': {
                    unicodeBidi: 'plaintext'
                  },
                  '::after': {
                    height: 10,
                    width: 10,
                    top: '50%',
                    left: 15,
                    marginTop: -5
                  },
                  ':hover': {
                    border: isMobile ? `2px solid ${palette.neutralLight}` : `2px solid ${palette.themePrimary}`,
                    '::after': {
                      backgroundColor: isMobile ? 'transparent' : '#858585',
                    }
                  },
                  ':focus': {
                    backgroundColor: 'transparent',
                  },
                }
              }
            }
          }
        }
      },
    }
  }
});

export const MultiChoiceOptionLabel = styled.span`
  display: flex;
  padding: ${(props: StyledProps<{ isMobile: boolean }>) => props.isMobile ? '5px 0px 10px 15px' : '5px 0px 20px 25px'};
  color: ${palette.themePrimary};
`;

export const getCheckboxStyles = (isMobile: boolean) => ({
  root: {
    width: isMobile ? "95%" : "100%",
    paddingLeft: isMobile ? 0 : 10,
    margin: "10px 15px",
    "&.quiz-option-check-box .ms-Checkbox-label": {
      '.ms-Checkbox-checkbox': {
        borderColor: "#C6C6C6"
      },
      width: "100%",
    },
    "&.quiz-option-check-box .check-box-option": {
      ":hover": {
        "border-color": palette.themePrimary
      }
    },
  }
});
