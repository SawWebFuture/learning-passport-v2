import styled from '../../config/styled-components';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
const { palette } = getTheme();

export const CourseItems = styled.div` 
     & > .carousel-item {
             width:100%;
            .rec-carousel{
              .rec-item-wrapper{
               width:auto !important;
               max-width:300px !important;
              }
              .rec-arrow{
                background:#DADADA;
                width:30px;
                height:30px;
                max-width:30px;
                min-width:30px;
                margin:10px 1px 7px;
                line-height:1;
                color:#333;             
              }
              .rec-arrow:hover:enabled{
                background:${palette.themeSecondary};
                color:#DADADA;
              }
              .rec-arrow:disabled{
               display:none !important;
              }
             
               @media (max-width:1400px){
                 .rec-item-wrapper{
                      max-width:250px !important;
                  } 
              }
              @media (max-width:1280px){
                 .rec-item-wrapper{
                      max-width:170px !important;
                  } 
              }
            }
          }  
}
`