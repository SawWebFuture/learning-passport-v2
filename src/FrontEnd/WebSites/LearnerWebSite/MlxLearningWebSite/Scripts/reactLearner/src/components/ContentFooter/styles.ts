import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { palette, fonts } = getTheme();

export const ContentFooterContainerDiv = styled.footer`
  background-color: ${palette.neutralPrimaryAlt};
  padding-top: 10px;
  padding-bottom: 10px;
  margin-top: 5px;
  padding-left: 20px;
  padding-right: 20px;
  &.my-certificates-footer {
    margin-top: 0px;
  }
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};

  @media (min-width: 320px) and (max-width : 375px) {
    font-size: ${fonts.small.fontSize};
    font-weight: ${fonts.small.fontWeight};
  }
`;

export const ContentFooterSpan = styled.span`
  float: left;

  html[dir="rtl"] & {
    float: right;
  }
`;

export const ContentFooterDiv = styled.div`
  float: right;

  html[dir="rtl"] & {
    float: left;
  }
`;

export const ContentFooterText = styled.h2`
  color: ${palette.white};
`;

export const ContentFooterLinkText = styled.a`
  color: ${palette.white};
  text-decoration: none;
`;

export const FooterLinkDivider = styled.span`
  padding: 0px 5px;
  color: ${palette.white};

  &:after{
    content: "|";
  }
`;
