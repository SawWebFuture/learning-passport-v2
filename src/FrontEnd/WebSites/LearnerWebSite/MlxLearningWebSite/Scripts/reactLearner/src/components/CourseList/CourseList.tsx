import * as React from 'react';
import { CourseItems } from './styles'
import Carousel from "react-elastic-carousel";
interface Props {
    children: JSX.Element[] | JSX.Element,
    
}
class CourseList extends React.Component<Props> {
    private media(){
        return Math.floor((screen.width * 0.8)/130);
    }
   public render(): JSX.Element {
        
        return (
            <div>
                
                <CourseItems>
                    <Carousel className="carousel-item" itemsToShow={this.media()} itemsToScroll={this.media()} pagination={false}  isRTL={document.dir === "rtl" ? true : false}>
                        {[
                            this.props.children[1][0], ...this.props.children[1][1]
                        ]}
                    </Carousel>
                </CourseItems>
            </div>
        );
    }
}

export default CourseList;