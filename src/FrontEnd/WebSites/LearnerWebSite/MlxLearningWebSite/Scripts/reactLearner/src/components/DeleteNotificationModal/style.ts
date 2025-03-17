import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { IIconStyles, IModalStyles } from '@fluentui/react';

const { palette, fonts, spacing } = getTheme();

export const mainModal: Partial<IModalStyles> = {
  main: {
    selectors: {
      '@media screen and (max-width:640px)': {
        height: '295px',
        overflow: 'hidden',
        minWidth: '244px'
      }
    }
  },
  scrollableContent: {
    selectors: {
      '@media screen and (max-width:640px)': {
        minHeight: '297px',
        marginBottom: 0,
        overflow: 'hidden',
        minWidth: '244px'
      }
    }
  }
}

export const ModalContainer = styled.div`
    display: -webkit-flex;
    display: flex;
    flex-direction: column;
    flex: 1;
    height: 196px;
    width: 560px;
    border-radius: 2px;
    padding: 0px 0px 24px 0px;
    position: relative;
  
    @media (max-width: 640px){
      width: 100%;
      left: 0px;
      top:0px;
      border-radius: 4px;
      margin:0px;  
      min-height: 240px;
      padding: 0px;
    }
  `;

export const errorIconStyle: Partial<IIconStyles> = {
  root: {
    '@media screen and (max-width:640px)': {
      height: '24px',
      width: '24px',
      position: 'absolute',
      left: '113px',
      top: '24px',
      borderRadius: '2px',
      fontSize: '24px',
      color: '#C53601'
    },
    '@media screen and (min-width:481px)': {
      display: 'none'
    }
  }
}

export const ModalHeading = styled.div`
      margin-right: 35px;
      display: flex;
      padding: 16px ${spacing.l1};
      
      @media (max-width: 640px){
        margin-right: 0px;
        padding: 0px;
        position:absolute;
        top: 56px;
        left:0px;
        width:100%;
      }
  `;

export const ModalName = styled.h4`
    flex: 1;
    font-size: ${fonts.xLarge.fontSize};
    font-weight: ${fonts.xLarge.fontWeight};
    padding-top: 8px;
    margin-right: 23px;
  
    @media (max-width: 640px){
      margin-right: 0px;
      padding: 0px;
      font-family: Segoe UI;
      font-size: 14px;
      line-height: 16px;
      color: #C53601;
      position: absolute;
      left: 40px;
    }
  `;

export const ModalBody = styled.div`
     padding: 18px 24px;
     @media (max-width: 640px){
      margin:0px;
      padding:0px; 
    }
  `;

export const ModalContent = styled.div`
    height: 60px;
    width: 512px;
    border-radius: 2px;
    line-height: 23px;
    font-family: Segoe UI;
    font-size: 14px;
    letter-spacing: 0px;
    text-align: left;
  
    @media (max-width: 640px){
      position:absolute;
      height: 133px;
      width: 210px;
      left: 18px;
      top: 84px;
      border-radius: 2px;   
      padding:0px; 
      font-family: Segoe UI;
      font-size: 14px;
      line-height: 19px;
      letter-spacing: 0em;
      text-align: center;
    }
  `;

export const DownloadsButton = styled.button`
  height: 32px;
  width: 149px;
  border-radius: 2px;
  padding: 6px 20px 6px 20px;
  border: none;
  position: absolute;
  top: 165px;
  left: 236px;
  background-color: ${palette.themePrimary};
  color:${palette.white}
  
  @media (max-width: 640px){
    top:212px;
    height:43px;
    left:0;
    width: 100%;
    color:#18A0FB;
    background-color: #FFFFFF;
    border: 1px solid #DDDDDD
  }
  `;

export const RemindLaterButton = styled.button`
    height: 32px;
    width: 145px;
    position: absolute;
    top: 165px;
    left: 392px;
    border-radius: 2px;
    padding: 6px 20px 6px 20px;
    background: #FFFFFF;
    border: 1px solid #8A8886;
    @media (max-width: 640px){
      height:43px;
      top:255px;
      left:0;
      width: 100%;
      color: #666666;
      background-color: #FFFFFF;
      border: 1px solid #DDDDDD
    }
  `;
