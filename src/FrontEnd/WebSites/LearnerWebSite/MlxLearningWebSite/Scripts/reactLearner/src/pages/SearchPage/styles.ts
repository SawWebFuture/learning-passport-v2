import styled from '../../config/styled-components';

export const SearchItemsWrapper = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(216px, 1fr));
  grid-auto-rows: auto;
  grid-gap: 32px;
  margin-bottom: 5px;
  @media (max-width: 480px){
    grid-gap: 16px;
  }
`;
