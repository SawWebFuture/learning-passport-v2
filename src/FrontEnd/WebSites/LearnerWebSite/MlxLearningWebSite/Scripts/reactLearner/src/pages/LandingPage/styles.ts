import styled, { StyledProps } from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { fonts, spacing } = getTheme();

type BannerStyleProps = StyledProps<{ image: string }>;

export const Banner = styled<{ image: string }, 'div'>('div')`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  flex: 1;
  height: 399px;
  background: url(${(props: BannerStyleProps) => props.image});
  background-size: cover;
  background-position: bottom center;
  align-items: center;
  justify-content: center;
`;

export const BannerGetStartedButton = styled.div`
  width: 140px;
  height: 30px;
  border: 2px solid #fff;
  color: #fff;
  border-radius: 89px;
  line-height: 30px;
  margin: 20px auto 0;
  text-align: center;
`;

export const BannerGetStarted = styled.a`
  text-decoration: none;
  color: #fff;
  font-weight: bold;
`;

export const FlexColumn = styled.div`
  display: flex;
  flex-direction: column;
`;

export const BannerTitle = styled.p`
  font-size: ${fonts.superLarge.fontSize};
  line-height: ${spacing.l1};
  font-weight: ${fonts.superLarge.fontWeight};
  color: #fff;
  word-wrap: break-word;
  line-height: 1.2;
  text-shadow: 2px 2px 8px rgba(0,0,0,0.12);
  max-width: 70%;

  @media (max-width: 568px) {
    font-size: ${fonts.superLarge.fontSize};
  }
  @media (min-width: 768px) and (max-width: 1024px) {
    text-align: center;
    margin: 0 0 10px;
  }
`;
