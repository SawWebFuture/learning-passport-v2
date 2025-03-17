import styled from '../../config/styled-components';

export const modalStyles = {
  main: {
    maxWidth: 400
  },
  scrollableContent: {
    overflow: 'initial'
  }
};

export const buttonStyles = {
  root: {
    alignSelf: 'flex-end'
  }
}

export const Divider = styled.p`
  margin-top: 24px;
  border-bottom: 1px solid #DDD;
`;

export const ModalContainer = styled.div`
  color: #323130;
  margin: 12px 0;

  & .dialog-heading,
  & .sub-text {
    padding: 8px 16px;
    display: flex;
  }

  & .dialog-heading {
    font-size: 20px;
    line-height: 28px;
  }

  & .sub-text,
  & .error-message {
    font-size: 12px;
    line-height: 16px;
  }

  & .error-message {
    color: #A4262C;
    margin-top: 5px;
  }

  & .ms-TextField-reveal:focus {
    background-color: rgb(244, 244, 244);
  }
`;
