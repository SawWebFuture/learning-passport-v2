import * as React from 'react';
import DOMPurify from 'dompurify';
import { ILessonItem } from '../../redux/lesson/models';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react/lib/Spinner';
import { ReactReader } from 'react-reader';
import { styledReader } from './styles';
import { trackException } from '../../utils/AppInsightHelper';

interface IProps {
    updateCourseModule?: (lesson: ILessonItem, status: string) => void;
    lesson: ILessonItem;
    url: string;
}

interface IState {
    location: string | number | null;
}

class EPUBViewer extends React.Component<IProps, IState> {
    public state: IState = {
        location: 2
    };

    constructor(props: IProps) {
        super(props);
        this.getBookArrayBuffer = this.getBookArrayBuffer.bind(this);
        this.onLocationChanged = this.onLocationChanged.bind(this);
        this.onLoadSpinnerView = this.onLoadSpinnerView.bind(this);
    }

    public componentDidMount(): void {
        const { updateCourseModule, lesson } = this.props;
        updateCourseModule && updateCourseModule(lesson, 'completed');
    }

    public componentDidUpdate(prevProps: IProps): void {
        const { updateCourseModule, lesson } = this.props;
        if(prevProps.lesson.Data.Url !== lesson.Data.Url) {
            this.forceUpdate();
            updateCourseModule && updateCourseModule(lesson, 'completed');
            this.setState({ location: 2 });
        }
    }

    public render(): JSX.Element {
        const { lesson } = this.props;
        const { location } = this.state;
        return (
                <ReactReader
                loadingView={this.onLoadSpinnerView()}
                url={this.getBookArrayBuffer(DOMPurify.sanitize(lesson.Data.Url)).then()}
                location={location}
                locationChanged={this.onLocationChanged}
                swipeable={true}
                styles={styledReader}
            />
        );
    }

    /**
     * Gets the Arraybuffer format of the book URL
     *
     * @private
     * @param {string} url
     * @returns {Promise<ArrayBuffer>}
     * @memberof EPUBViewer
     */
    private async getBookArrayBuffer(url: string): Promise<ArrayBuffer> {
        let fetchCall = new ArrayBuffer(0);
        try{
            const response = await fetch(url);
            fetchCall = await response.arrayBuffer();
        }
        catch(error){
            trackException(error, "EPUB_LOAD_ERROR");
        }
        
        return fetchCall;
    }

    /**
     * Changes the location of position of the epub file.
     *
     * @private
     * @param {string} location
     * @memberof EPUBViewer
     */
    private onLocationChanged(location: string): void {
        this.setState({
            location
        });
    }

    /**
     * Returns the spinner view for the reader.
     *
     * @private
     * @returns {JSX.Element}
     * @memberof EPUBViewer
     */
    private onLoadSpinnerView(): JSX.Element {
        return <Spinner size={SpinnerSize.large} />;
    }
}

export default EPUBViewer;