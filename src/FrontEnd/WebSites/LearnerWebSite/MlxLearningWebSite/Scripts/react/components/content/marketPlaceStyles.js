import styled from "styled-components";

export const MarketPlaceContainer = styled.div`
  display: flex;
  flex-direction: column;
  height: 100%;
`;

export const ProvidersContainer = styled.div`
  display: flex;
  flex-direction: column;
  padding-left: 30px;
  margin-bottom: 15px;
`;

export const ProviderCardsContainer = styled.div`
  display: flex;
  .content-header {
    font-size: 14px;
    color: #444;
  }
`;

export const ProviderCard = styled.div`
  background-color: #FFF;
  color: #444444;
  font-size: 14px;
  border: 1px solid #DDDDDD;
  box-shadow: 0px 2px 2px rgba(0, 0, 0, 0.05);
  border-radius: 4px;
  padding: 5px 20px;
  margin-right: 15px;
  margin-top: 5px;
  cursor: pointer;
  border-bottom: ${(props) => props.isActive ? '2px solid #C80100' : '1px solid #DDDDDD;'};
`;

export const ProvidersContent = styled.div`
  flex-grow: 1;
  background-color: #F5F5F5;
  padding: 10px 10px 0px 30px;
  overflow-y: auto;
  height: 100%
`;

export const CourseContainer = styled.div`
  display: flex;
  background: #FFFFFF;
  box-shadow: 0px 1px 2px rgba(0, 0, 0, 0.1), 0px 1px 1px rgba(0, 0, 0, 0.04);
  border-radius: 4px;
  margin-bottom: 10px;
  .course-image {
    @media (max-width: 480px) {
      display: none;
    }
    background-repeat: no-repeat;
    background-position: center;
    width: 20%;
    background-image: url(${(props) => props.image});
  }
`;

export const CourseInfoDiv = styled.div`
  flex: 1;
  display: flex;
  flex-direction: column;
  padding: 5px 10px;
`;

export const CardTitle = styled.div`
  font-size: 18px;
  line-height: 24px;
  color: #444444;
  padding: 10px 0px;
`;

export const CourseCardInfo = styled.div`
  font-size: 14px;
  line-height: 16px;
  display: flex;
  align-items: center;
  color: #666666;
  padding-bottom: 15px;
  &.detailseInfo {
    flex: 1;
    padding-bottom: 25px;
  }
`;

export const CardDescription = styled.div`
  font-size: 14px;
  line-height: 20px;
  color: #444444;
  padding-bottom: 15px;
  flex: 1;
`;

export const ButtonsContainer = styled.div`
  display: flex;
  &.details-button-container {
    padding-top: 10px;
  }
  &.card-button-container {
    padding-bottom: 10px;
  }
  .details-course-import-button {
    padding 0px 25px;
  }
  @media (max-width: 759px) {
    flex-direction: column;
  }
`;

export const TitleDiv = styled.div`
  display: flex;
  .title-text {
    font-size: 14px;
    font-weight: 400;
  }
  .marketplace-title-icon {
    display: flex;
    font-size: 16px;
    line-height: 16px;
    color: #FFFFFF;
    align-items: center;
    justify-content: center;
    margin-right: 10px;
  }
`;

export const CourseDetail = styled.div`
  display: flex;
  width: 100%;
  flex-direction: column;
  &.view-course-details {
    padding-left: 30px;
    padding-top: 20px;
    overflow-y: auto;
  }

  .back-marketplace-link {
    display: flex;
    padding-left: 10px;
    cursor: pointer;
    align-items: center;
    .marketplace-back-icon {
      font-style: normal;
      font-weight: normal;
      font-size: 16px;
      line-height: 16px;
      color: #463869;
      margin-right: 20px;
    }
  }
  .back-text {
    font-size: 14px;
    line-height: 20px;
    color: #463869;
  }
`;

export const CourseDetailCard = styled.div`
  display: flex;
  padding: 0 10px 0 15px;
  margin: 40px 30px 40px 10px;
  background-color: #FFF;
  box-shadow: 0px 1px 2px rgba(0, 0, 0, 0.1), 0px 1px 1px rgba(0, 0, 0, 0.04);
  border-radius: 4px;
  .course-detail-image {
    @media (max-width: 480px) {
      display: none;
    }
    background-repeat: no-repeat;
    background-position: center;
    width: 25%;
    background-image: url(${(props) => props.image});
    margin: 15px 0px 20px;
    min-height: 150px;
  }
`;

export const DetailCardTitle = styled.div`
  font-size: 28px;
  line-height: 36px;
  color: #444444;
  padding: 15px 0px 20px;
`;

export const CourseDetailInfoDiv = styled.div`
  flex: 1;
  display: flex;
  flex-direction: column;
  padding: 0px 20px 15px;
`;

export const AddOrImportContainer = styled.div`
  display: flex;
  background-color: #E5E5E5;
  margin-left: 350px;
  min-height: 88vh;
  flex-direction: column;
  padding: 0 20px;
  @media (min-width: 961px) and (max-width: 1024px) {
    min-height: 95vh;
  }
  @media (max-width: 960px) {
    margin-left: 304px;
    min-height: 93vh;
  }
`;

export const CardsContainer = styled.div`
  display: flex;
  margin-left: 40px;
  margin-top: 50px;
`;

export const ImportCard = styled.div`
  display: flex;
  background-color: #FAFAFA;
  flex-direction: column;
  height: 350px;
  align-items: center;
  flex: 1;
  margin-right: 20px;
`;

export const ImportImage = styled.img`
  padding-top: 20px;
  height: 105px;
  vertical-align: middle;
  width: 91px;
`;

export const CardInfo = styled.div`
text-align: center;
flex-grow: 1;
margin: 10px 10px 40px
h3 {
  font-size: 14px;
  line-height: 16px;
  color: #444;
}
span {
  text-align: center;
  color: #666;
  font-size: 12px;
  line-height: 14px;
}
`;

export const PageHeaderDiv = styled.div`
margin-left: 40px;
margin-top: 50px;
  h3 {
    font-size: 28px;
    line-height: 36px;
    color: #444;
  }
  span {
    color: #666;
    font-size: 14px;
    line-height: 16px;
  }

`;

export const cardButtonStyles = {
  root: {
    backgroundColor: "#F5F5F5",
    marginBottom: '25%',
    '&.card-button .ms-Button-label': {
      color: '#463869'
    }
  }
};

export const getCourseButtonStyles = (color) => ({
  root: {
    height: 32,
    marginRight: 5,
    background: '#F5F5F5',
    border: '1px solid #DDDDDD',
    boxSizing: 'border-box',
    borderRadius: 4,
    color,
    selectors: {
      ":hover": {
        "&.ms-Button": {
          color
        }
      },
      ":active": {
        "&.ms-Button": {
          color: `${color} !important`
        }
      },
      '@media (max-width: 480px)': {
        marginBottom: 5
      }
    }
  }
});

export const marketPlaceDialogStyles = {
  root: {
    '.market-place-dialog-container .market-place-dialog-content': {
      backgroundColor: '#F0F0F0',
      height: '100%',

      '.ms-Dialog-inner': {
        padding: 0,
        height: 'calc(100% - 40px)',
      },
      '.ms-Dialog-header': {
        '.ms-Dialog-title': {
          padding: '10px 46px 10px 24px',
        },
        'div:nth-child(2)': {
          padding: '3px 15px 0px 0px',
          '.ms-Button-icon:active': {
            color: '#FFF'
          }
        }
      },
      '.ms-Dialog-content': {
        height: '100%'
      }
    }
  }
};

export const ShimmerWrapper = styled.div`
  display: flex;
  flex-direction: column;
  background: transparent;
`;

export const shimmerStyles = {
  root: {
    margin: '10px 0px'
  }
};

export const CategorySelectionContainer = styled.div`
  display: flex;
  flex-direction: column;
  height: 100%;
  background-color: #FFF;

  .back-marketplace-link {
    display: flex;
    padding: 20px 35px;
    @media (max-width: 480px) {
      padding: 20px 30px;
    }
    background: #F0F0F0;
    cursor: pointer;
    align-items: center;
    .marketplace-back-icon {
      font-style: normal;
      font-weight: normal;
      font-size: 16px;
      line-height: 16px;
      color: #463869;
      margin-right: 20px;
    }
  }
  .back-text {
    font-size: 14px;
    line-height: 20px;
    color: #463869;
  }
`;

export const CategoryDetails = styled.div`
  display: flex;
  flex-direction: column;
  flex: 1;
  background-color: #F5F5F5;
  padding-left: 70px;
  padding-bottom: 45px;
  overflow: hidden;
  @media (max-width: 480px) {
    padding-left: 30px;
  }
  h3 {
    font-size: 18px;
    line-height: 24px;
    color: #444;
  }
  span {
    color: #666;
    font-size: 14px;
    line-height: 20px;
  }
`;

export const CategoryImportButtonDiv = styled.div`
  padding: 25px 15px;
  text-align: end;
  @media (max-width: 480px) {
    padding: 30px 15px;
  }
`;

export const ChoiceGroupImage = styled.img`
  width: 35px;
  height: 35px;
  margin-right: 10px;
`;

export const ChoiceGroupStyles = {
  root: {
    flex: 1,
    height: '100%',
    'overflow-y': 'auto',
    '.ms-ChoiceField-wrapper': {
      width: "100%",
      marginRight: "20%"
    },
    '.ms-ChoiceField-field': {
      width: "100%",
      ':before': {
        margin: "6px 0px",
        'border-color': "#463869"
      },
      ':after': {
        margin: "6px 0px",
        'border-color': "#463869"
      }
    }
  }
};

export const SearchBoxStyles = {
  root: {
    border: '1px solid #605E5C',
    'box-sizing': 'border-box',
    borderRadius: 2,
    width: '90%',
    margin: '10px 0px 20px 0px',
    '&.marketplace-category-search': {
      '.ms-SearchBox-field' : {
        padding: '3px 2px',
        color: '#605E5C',
      },
      '.ms-SearchBox-iconContainer': {
        color: '#463869'
      }
    }
  }
};

export const ProviderCoursesSearchBoxStyles = {
  root: {
    margin: '0px 30px 10px',
    padding: '5px 0px 5px 4px',
    backgroundColor: '#F0F0F0'
  }
};

export const NoCourseContainer = styled.div`
  display: flex;
  align-items: center;
  margin: auto;
  justify-content: center;
  height: 100%;
  .no-content-label {
    padding-bottom: 10%;
  }
  &.category-search-info {
    padding-right: 70px;
  }
`;