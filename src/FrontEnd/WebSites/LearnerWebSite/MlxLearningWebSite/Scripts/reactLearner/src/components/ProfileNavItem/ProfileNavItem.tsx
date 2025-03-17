import * as React from 'react';
import DOMPurify from 'dompurify';
import { Translation } from 'react-i18next';
import { NavItemContainer, ProfilePic } from './styles';
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';

interface IProps {
  onClick: (event: React.MouseEvent<HTMLDivElement> | React.KeyboardEvent<HTMLDivElement>) => void;
  image: string;
  isCustomNavbar?: boolean;
}

const ProfileNavItem: React.SFC<IProps> = (props: IProps) => (
  <Translation ns={translateNameSpaces}>
    {(translate) => (
      <NavItemContainer
        data-automation-id="profile-image-container"
        id="Profile"
        onClick={props.onClick}
        onKeyPress={props.onClick}
        tabIndex={0}
        role="button"
        aria-label={translate('Profile', engTranslateOption) as string}
        isCustomNavbar={props.isCustomNavbar}
      >
        <ProfilePic
          data-automation-id="profile-image"
          isCustomNavbar={props.isCustomNavbar}
          image={DOMPurify.sanitize(props.image)}
        />
      </NavItemContainer>
    )}
  </Translation>
);

export default ProfileNavItem;