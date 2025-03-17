import styled, { StyledProps } from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { fonts, spacing, palette } = getTheme();

interface IActiveClassProps {
  active: boolean;
}

export const GridCard = styled.div`
  position: relative;
  float: left;
  outline: none;
  margin: ${(props: StyledProps<{}>) => props.theme.mediumPadding}px;
`;

export const DocumentCardInfo = styled.div`
  padding: 16px;
  padding-bottom: 24px;
`;

export const CourseCardTag = styled.p`
  font-size: ${fonts.smallPlus.fontSize};
  font-weight: 300px;
  color: ${(props: StyledProps<{}>) => props.theme.textSecondaryColor};
  margin-bottom: ${(props: StyledProps<{}>) => props.theme.mediumPadding}px;
`;

export const CourseCardTitle = styled.p`
  font-size: ${fonts.large.fontSize};
  font-weight: ${fonts.large.fontWeight};
  color: ${(props: StyledProps<{}>) => props.theme.textPrimaryColor};
  text-overflow: ellipsis;
  overflow: hidden;
  white-space: nowrap;
  width: 100%;
  line-height: ${spacing.l1};
`;

export const ModalDialogBox = styled.div`
    height: 50vh;
    width: 700px;
    display: -webkit-box;
    display: -ms-flexbox;
    display: flex;
    -webkit-box-orient: vertical;
    -webkit-box-direction: normal;
    -ms-flex-flow: column nowrap;
    flex-flow: column nowrap;
    -webkit-box-align: stretch;
    -ms-flex-align: stretch;
    align-items: stretch;
    padding: 80px 35px 35px;
`;
export const CategoryList = styled.nav`
  // direction:ltr;
  list-style: none;
  margin: 0;
  padding: 0;
  @media (max-width: 480px) {
    background: #e5e5e5;
    padding-left: 16px;
    margin-left: -16px;
    margin-right: -16px;
    margin-bottom: 10px;
  } 
  @media (max-width: 1024px){
    white-space: nowrap;
    overflow-X: auto;
    -webkit-overflow-scrolling: touch;
    -ms-overflow-style: -ms-autohiding-scrollbar;
    &::-webkit-scrollbar {
      display: none;
    }
  }
`;
export const CategoryLi = styled<IActiveClassProps, 'a'>('a')`
  // white-space: nowrap;
  // max-width:205px
  // text-align:center;
  display: inline-block;
  padding: 8px 14px;
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  border: 1.5px solid ${(props: StyledProps<IActiveClassProps>) =>
    props.active ? palette.themeSecondary : palette.blackTranslucent40};
  margin: 10px;
  margin-left:0px;
  color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.white : palette.neutralPrimaryAlt};
  text-decoration: none;
  border-radius: 35px;
  background-color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.themeSecondary : 'transparent'};
  cursor: pointer;
  // overflow: hidden;
  // text-overflow: ellipsis;
  //  @media (max-width:1540px){
  //    max-width:160px;
  //  }
  //  @media (max-width:1280px){
  //    max-width:90px;
  //  }
  //    @media (max-width:768px){
  //    max-width:120px;
  //  }
  @media (max-width: 480px) {
    font-size: ${fonts.large.fontSize};
    font-weight: ${fonts.large.fontWeight};
    background-color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.themeSecondary : '#e8e8e8'};
  } 
`;

export const CategoryLiHeading = styled<IActiveClassProps, 'h1'>('h1')`
  // white-space: nowrap;
  // max-width:205px;
  // text-align:center;
  display: inline-block;
  padding: 8px 14px;
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  border: 1.5px solid ${(props: StyledProps<IActiveClassProps>) =>
    props.active ? palette.themeSecondary : palette.blackTranslucent40};
  margin: 10px;
  margin-left:0px;
  color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.white : palette.neutralPrimaryAlt};
  text-decoration: none;
  border-radius: 35px;
  background-color: ${(props: StyledProps<IActiveClassProps>) => props.active ? palette.themeSecondary : 'transparent'};
  cursor: pointer;
  // overflow: hidden; 
  // text-overflow: ellipsis;
  //  @media (max-width:1540px){
  //    max-width:200px;
  //  }
  //  @media (max-width:1280px){
  //    max-width:100px;
  //  }
  //   @media (max-width:768px){
  //    max-width:120px;
  //  }
  @media (max-width: 480px) {
    font-size: ${fonts.large.fontSize};
    font-weight: ${fonts.large.fontWeight};
  }
`;

export const FlexColumn = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  background: transparent;
`;
