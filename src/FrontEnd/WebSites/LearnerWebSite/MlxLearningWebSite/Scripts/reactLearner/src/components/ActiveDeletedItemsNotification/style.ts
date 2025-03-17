import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { IButtonStyles } from '@fluentui/react';
const { palette } = getTheme();

export const DeletedContentNotification = styled.button`
  position: relative;
  width: 100%;
  height: 47px;
  background: #FAF9F8;
  border: 1px solid #DDDDDD;
  box-sizing: border-box;
  box-shadow: 0px 0.6px 1.8px rgba(0, 0, 0, 0.1), 0px 3.2px 7.2px rgba(0, 0, 0, 0.13);
  border-radius: 4px;
  color: #C53601;
  z-index: 1;
  margin-bottom: 10px;
  font-family: Segoe UI;
  font-size: 14px;
  line-height: 16px;
  letter-spacing: 0em;
  text-align: left;
  font-weight: 600;

@media screen and (min-width: 540px) and (max-width: 767px) {
  height: 76px;
  width: 100%;
  border-radius: 4px;
  background: #C53601;
  color: ${palette.white};
  font-weight: normal;
}

  @media (max-width: 767px){
      height: 76px;
      width: 100%;
      border-radius: 4px;
      background: #C53601;
      color: ${palette.white};
      font-weight: normal;
  }
`;

export const ReviewButton = styled.button`
  height: 32px;
  width: 120px;
  position: absolute;
  border-radius: 2px;
  background: #C53601;
  color: white;
  border: none;


@media screen and (max-width: 540px) {
  bottom: 0;
  left: 0;
  width: 50%;
  background:#00000033;
}

@media screen and (min-width: 540px) and (max-width: 767px) {
  bottom: 0;
  left: 0;
  width: 50%;
  background:#00000033;
}

@media (max-width: 767px) {
  bottom: 0;
  left: 0;
  width: 50%;
  background:#00000033;
}

@media (min-width: 768px)  {
  right: 21%;
  bottom: 12%;
}

@media (min-width: 780px) and (orientation:portrait)  {
  right: 19.5%;
  bottom: 12%;
}

@media (min-width: 1024px) {
  right: 16%;
  bottom: 12%;
}

@media (min-width: 1200px) {
  right: 14%;
  bottom: 12%;
}

@media (min-width: 1200px) and (max-width: 1400px) {
  right: 13%;
  bottom: 12%;
}

@media (min-width: 1400px) and (max-width: 2056px) {
  right: 12%;
  bottom: 12%;
}
`;

export const DismissButton = styled.button`
  height: 32px;
  width: 120px;
  border-radius: 2px;
  background: #00000033;
  border: none;
  position: absolute;

  @media (min-width: 481px){
    right: 1%;
    bottom: 12%;
  }
  
@media screen and (min-width: 540px) and (max-width: 767px) {
  bottom: 0;
  right: 0;
  width: 49.5%;
  color: ${palette.white};
}

  @media (max-width: 767px){
    bottom: 0;
    right: 0;
    width: 49.5%;
    color: ${palette.white};
  }
`;

export const NotificationText = styled.p`
    position: absolute;
    left: 4%;
    top: 32%;

    /* For Tablets */
    @media screen and (min-width: 540px) and (max-width: 767px) {
      position: absolute;
      left: 6%;
      top: 15%;
    }  

    @media (max-width: 767px) {
      position: absolute;
      left: 8%;
      top: 15%;
    }

    @media (min-width: 768px)  {
      position: absolute;
      left: 5%;
      top: 32%;
    }
`;

export const deleteNotificationStyles: IButtonStyles = {
  root: {
    position: 'absolute',
    left: '3%',
    top: '36%',
    color: '#C53601',
    fontWeight: 600,
    selectors: {
      '@media screen and (max-width: 481px)': {
        color: '#FFFFFF',
        position: 'absolute',
        top: '17%',
        left: '2%'
      },
      '@media screen and (max-width: 640px)': {
        color: '#FFFFFF',
        position: 'absolute',
        top: '17%',
        left: '4%'
      },
      '@media screen and (max-width: 767px)': {
        color: '#FFFFFF',
        position: 'absolute',
        top: '17%',
        left: '3%'
      }
    }
  }
};
