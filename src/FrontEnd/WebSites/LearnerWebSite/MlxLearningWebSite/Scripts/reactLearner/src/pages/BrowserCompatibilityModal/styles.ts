import styled from '../../config/styled-components';
import { GetThemeObject } from '../../config/theme';
import { IModalStyles } from 'office-ui-fabric-react/lib/Modal';
import { AppConfig } from '../../config/appConfig';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const {fonts, spacing } = getTheme();
const palette = GetThemeObject(AppConfig.colorTheme);

export const DialogStyles: Partial<IModalStyles> = {
  main: {
    position: 'absolute',
    margin: '10px',
    marginTop: '20px',
    width: 'calc(80% - 32px)',
    padding: '10px',
    maxHeight: '80vh',
    border: 'solid',
    borderWidth: '2px',
    overflow: 'hidden'
  },
  scrollableContent: {
    display: 'flex',
    flexDirection: 'column',
    flex: 1,
    padding: '8px'
  }
};

export const ModalWrapper = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  flex: 1;
  overflow-y: auto;
`;

export const ModalHeading = styled.h4`
  font-size: ${fonts.xLarge.fontSize};
  font-weight: bold;
  margin-bottom: 8px;
  text-align: center;
  color: ${palette.themeDarkAlt};
  padding: 10px;
  line-height: ${spacing.l1};
`;

export const ModalImg = styled.img`
  width: 90%;
  object-fit: cover;
  display: block;
  margin-left: auto;
  margin-right: auto;
  margin-top: 16px;
`;

export const StepsList = styled.ul`
margin-top: 8px;
padding: 0px 20px;
list-style-type: decimal;
padding-bottom: 20px;
`;

export const StepsListItem = styled.li`
  margin:6px;
`;

export const StepsListItemBold = styled.b`
  font-weight: bold;
`;

export const StepsListItemImage = styled.img`
  height:14px;
`;