import styled, { StyledProps } from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { fonts, effects } = getTheme();

type CardTitleProps = StyledProps<{ width?: number | string }>;
type CardImageDivProps = StyledProps<{ image: string }>;

export const LessonCardContainerDiv = styled.div`
  background: #fff;
  box-shadow: ${effects.elevation8};
  outline: none;
  cursor: pointer;
  outline: 1px solid transparent;
  &:hover {
    outline: 2px solid #dedede;
  }
`;

export const LessonCardImageDiv = styled<{ image: string }, 'div'>('div')`
  position: relative;
  width: 100%;
  padding-top: 56.25%;
  background: url(${(props: CardImageDivProps) => props.image});
  background-size: 106% 106%; /*cover;*/
  background-position: top;
`;

export const LessonCardTitle = styled<{ width?: number | string }, 'h3'>('h3')`
  display: block;
  display: -webkit-box;
  max-width: 250px;
  height: 38px;
  margin: 2px;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
  text-overflow: ellipsis;
  font-size: ${(props: StyledProps<{}>) => props.theme.courseCardFontSize};
  max-width: ${(props: CardTitleProps) => props.width ? props.width : 'inherit'};
  font-weight: ${fonts.large.fontWeight};
  opacity: .83;
  color: ${(props: CardTitleProps) => props.theme.textPrimaryColor};
  unicode-bidi: plaintext;
  padding-top: 3px;
  margin-bottom: 3px;
  line-height: ${(props: StyledProps<{}>) => props.theme.courseCardLineHeight};
`;

export const LessonCardInfoDiv = styled.div`
  border-top: 1px solid #dedede;
  padding: 8px 16px 0 16px;
`;
