import styled, { StyledProps } from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { palette, fonts } = getTheme();

type LanguageItemProps = StyledProps<{ active: boolean}>;

export const TopNavWrapper = styled.header`
  display: -webkit-flex;
  display: flex;
  padding: 4px 16px;
  flex-direction: row;
  justify-content: flex-end;
  background: ${palette.white};
`;

export const LanguageItem = styled<{ active: boolean}, 'div'>('div')`
  font-size: ${fonts.small.fontSize};
  font-weight: ${(props: LanguageItemProps) => props.active ? fonts.xLarge.fontWeight : fonts.small.fontWeight};
  margin:5px;
  cursor: pointer;
`;
