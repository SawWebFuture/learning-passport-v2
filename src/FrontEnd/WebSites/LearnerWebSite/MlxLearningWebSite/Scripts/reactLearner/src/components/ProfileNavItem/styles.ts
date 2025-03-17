import styled, { StyledProps } from '../../config/styled-components';
import { GetThemeObject } from '../../config/theme';
import { AppConfig } from '../../config/appConfig';

interface IProfilePicProps {
  image: string;
  isCustomNavbar?: boolean;
}
type ProfilePicPropsType = StyledProps<IProfilePicProps>;
type NavItemContainerPropsType = StyledProps<{isCustomNavbar: boolean | undefined}>;

const palette = GetThemeObject(AppConfig.colorTheme);

export const NavItemContainer = styled<{isCustomNavbar: boolean | undefined}, 'div'>('div')`
  display: -webkit-flex;
  display: flex;
  height: ${(props: NavItemContainerPropsType) => props.isCustomNavbar ? props.theme.customNavbarHeight : props.theme.navBarHeight};
  width: ${(props: NavItemContainerPropsType) => props.isCustomNavbar ? '40px' : '48px'};
  padding: 0 4px;
  align-items: center;
  justify-content: center;
  background: none;

  @media (max-width: 480px) {
    display: none;
  }

  &:hover {
    background: ${(props: NavItemContainerPropsType) => props.isCustomNavbar ? palette.white : palette.themeSecondary}
  }
`;

export const ProfilePic = styled<IProfilePicProps, 'div'>('div')`
  height: ${(props: ProfilePicPropsType) => (props.isCustomNavbar ? '30px' : '36px')};
  width: ${(props: ProfilePicPropsType) => (props.isCustomNavbar ? '30px' : '36px')};
  border-radius: 50%;
  background: url(${(props: ProfilePicPropsType) => props.image});
  background-size: cover;
  cursor: pointer;
`;