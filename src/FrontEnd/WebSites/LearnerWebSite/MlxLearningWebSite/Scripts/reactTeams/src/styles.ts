import styled from 'styled-components';

export const Container = styled.div`
  height: 100vh;
  width: 100vw;
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
`;

export const HeroText = styled.p`
  font-size: 16px;
  font-weight: 500;
  max-width: 360px;
  text-align: center;
`;

export const HeroImage = styled.img`
  width: 240px;
  margin-bottom: 16px;
`;