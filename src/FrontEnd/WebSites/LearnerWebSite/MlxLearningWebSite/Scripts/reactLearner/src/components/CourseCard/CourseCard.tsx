import * as React from 'react';
import DOMPurify from 'dompurify';
import { Trans as Translate } from 'react-i18next';
import {
  CardContainerDiv,
  CourseCardTitle,
  CardInfoDiv,
  PriorityInfoDiv,
  CardImageDiv,
  CompleteIconStyle,
  CoursePicture,
  CourseImage,
  CourseImageWebp,
  CourseLockIconStyle
} from './styles';
import { ICourse } from '../../redux/course/models';
import { AppConfig } from '../../config/appConfig';
import { Icon } from 'office-ui-fabric-react/lib/components/Icon';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/components/Tooltip';
import LazyLoad from 'react-lazy-load';
import ImageURLParse from '../../utils/ImageURLParse';
import CourseCardProgress from './CourseCardProgress';


interface IProps {
  course: ICourse;
  onClick: (item: ICourse) => void;
  showProgress: boolean;
  completed?: boolean;
}

interface IState {
  imageError: boolean;
  isMobile: boolean;
  isSmallMobile: boolean;
}

class CourseCard extends React.Component<IProps, IState> {
  private _mqMobile = window.matchMedia('screen and (max-width: 479px)');
  private _mqSmallMobile = window.matchMedia('screen and (max-width: 380px)');
  public state: IState = {
    imageError: false,
    isMobile: this._mqMobile.matches,
    isSmallMobile: this._mqSmallMobile.matches,
  };

  constructor(props: IProps) {
    super(props);
    this._RenderPictureTag = this._RenderPictureTag.bind(this);
    this._OnImageError = this._OnImageError.bind(this);
    window.addEventListener('resize', this._HandleMediaQuery.bind(this));
  }
  
  public componentWillUnmount(): void {
    window.removeEventListener("resize", this._HandleMediaQuery, false);
  }
  
  /**
  * Media query change listner
  *
  * @private
  * @memberof QuizPage
  */
  private _HandleMediaQuery(): void {
    this.setState({
      isMobile: this._mqMobile.matches,
      isSmallMobile: this._mqSmallMobile.matches,
    });
  }

  public render(): JSX.Element {
    const { course, completed, showProgress } = this.props;
    const { isMobile, isSmallMobile } = this.state;
    return (
      <CardContainerDiv
        aria-label={DOMPurify.sanitize(`${course.CourseName} ${course.Priority.toLowerCase() != "default" ? course.Priority : ''} ${Math.round(course.CompletionPercentage)}% completed`)}
        role="link"
        id={`course-${course.ProductId}`}
        tabIndex={0}
        onClick={() => course.Locked !== true && this.props.onClick(course)}
        onKeyPress={() => course.Locked !== true && this.props.onClick(course)}
        locked={course.Locked}
      >
          <CardImageDiv aria-hidden="true">
              {course.Priority != "Default" && AppConfig.isPriorityViewForLearnerEnabled && 
                <PriorityInfoDiv className= {course.Priority + "PriorityBGColor"}>
                  <Translate i18nKey={course.Priority + 'Priority'} />
                </PriorityInfoDiv>
              }
              <LazyLoad offset={100}>
                {this._RenderPictureTag(DOMPurify.sanitize(course.CourseImage))}
              </LazyLoad>       
              {completed && !course.Locked && <Icon styles={CompleteIconStyle} iconName="Accept" />}
              {course.Locked && <Icon styles={CourseLockIconStyle} iconName="LockSolid" />}
          </CardImageDiv>   
        <CardInfoDiv aria-hidden="true">
          <CourseCardTitle>
            <TooltipHost
              key={'course'}
              content={DOMPurify.sanitize(course.CourseName)}
              directionalHint={DirectionalHint.bottomLeftEdge}
              calloutProps={{ gapSpace: 0 }}
            >{DOMPurify.sanitize(course.CourseName)}
            </TooltipHost>
          </CourseCardTitle>
            {isMobile && showProgress && 
              <CourseCardProgress progressValue={course.CompletionPercentage} completed={completed} entityType={course.EntityType} isSmallMobile={isSmallMobile} />
            }
          
        </CardInfoDiv>        
        {!isMobile && showProgress && 
          <CourseCardProgress progressValue={course.CompletionPercentage} completed={completed} entityType={course.EntityType} isSmallMobile={isSmallMobile} />
        }
      </CardContainerDiv>
    );
  }

  /**
   * Creates the picture component to render Course Image
   *
   * @param {string} image
   * @returns
  */
  private _RenderPictureTag(image: string): JSX.Element {
    const { imageError } = this.state;
    const imageDict = image && ImageURLParse(image);
    const defaultImage = image ? image : AppConfig.defaultCourseIcon;
    return !imageError && imageDict ? (
      <CoursePicture onError={this._OnImageError}>
        <CourseImageWebp srcSet={imageDict.webp} type="image/webp" />
        <CourseImage src={imageDict.compressed} aria-label={this.props.course.CourseName} alt={this.props.course.CourseName}/>
      </CoursePicture>
    ) : (
      <CoursePicture>
        <CourseImage src={defaultImage} aria-label={this.props.course.CourseName} alt={this.props.course.CourseName}/>
      </CoursePicture>
    );
  }

  private _OnImageError(event: React.SyntheticEvent<HTMLElement>): void {
    if(event) {
      this.setState({ imageError: true });
    }
  }
}

export default CourseCard;