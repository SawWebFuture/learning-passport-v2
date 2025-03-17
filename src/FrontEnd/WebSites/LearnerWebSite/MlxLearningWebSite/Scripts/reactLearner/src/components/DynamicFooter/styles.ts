import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { palette, fonts } = getTheme();

export const FooterDetailsDiv = styled.div`
  /* display: -webkit-flex;
  display: flex; */
  flex-direction: column;
  align-items: center;
  max-width: 100%;
  background-color: ${palette.neutralLighter};
  padding: 20px 16px;
  margin-bottom: 5px;
  color: ${palette.neutralSecondary};
`;

export const FooterText = styled.h2`
  text-align: center;
  color: ${palette.neutralPrimaryAlt};
  font-size: ${fonts.xLarge.fontSize};
  line-height: 28px;
  font-weight: ${fonts.xLarge.fontWeight};
  margin-bottom: 8px;
`;

export const AppText = styled.p`
  text-align: center;
  font-size: 16px;
  font-weight: 400;
  line-height: 24px;
  color: ${palette.neutralPrimaryAlt};
`;