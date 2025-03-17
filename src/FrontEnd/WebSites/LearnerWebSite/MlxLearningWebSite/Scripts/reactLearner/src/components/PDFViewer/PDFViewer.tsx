import React from 'react';
import DOMPurify from 'dompurify';
import { Pdf } from 'react-pdf';
import { Announced } from '@fluentui/react';
import { Translation } from 'react-i18next';
import { PdfContainer, StyledPage, FabIconButton, PdfActions, StyledAutoSizer } from './styles';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react/lib/Spinner';
import { CourseItemType, ICertificateItem, ILessonItem } from '../../redux/lesson/models';
import EmptyStateNotification from '../EmptyStateNotification';
import { EmptyStateWrapper } from '../../styles';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/Tooltip';
import { Index, List, ListRowProps, Size } from 'react-virtualized';
import { trackException } from '../../utils/AppInsightHelper';
import { checkLocalMediaExists } from '../../offline/lesson/OfflineLessonManager';
import { NetworkConnectivityStatus } from '../../redux/ui/models';
import { AppConfig } from '../../config/appConfig';
import 'react-pdf/Page/AnnotationLayer.css';
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';

const FAIL_TO_LOAD_FILE = require('../../assets/fail_to_load_file.svg');
const CertIncompleteImage = require('../../assets/Certificate_locked_state.svg');

interface IProps {
  updateCourseModule?: (lesson: ILessonItem | ICertificateItem, status: string) => void;
  courseItem: ICertificateItem | ILessonItem;
  file: string;
  scale?: number;
  networkStatus: NetworkConnectivityStatus;
  isCertificate?: boolean;
}

interface IState {
  pages: number[];
  scale: number;
  rotate: 0 | 90 | 180 | 270;
  pdfHeight: number;
  isLessonDownloaded: boolean;
  localPdfUrl: string;
  pageHeight: { 
    [key: number]: number;
  },
  shouldShowPDF: boolean;
  shouldScrollTop: boolean;
  scrollTop: number;
  actionMessage: JSX.Element;
}

class PDFViewer extends React.Component<IProps, IState> {
  
  public state: IState = {
    pages: [],
    scale: this.props.scale ? this.props.scale : 1.2,
    pdfHeight: 0,
    rotate: 0,
    isLessonDownloaded: false,
    localPdfUrl: '',
    pageHeight: {
      1: 0
    },
    shouldShowPDF: false,
    shouldScrollTop: false,
    scrollTop: 0,
    actionMessage: <Announced message="" aria-live="assertive" />
  };

  private scrollTop = 0;
  private enableVariableHeightPDFViewer = AppConfig.enableVariableHeightPDFViewer;

  public _pdfInstance: Pdf = {
    numPages: 0,
    getPage: async () => { }
  };

  constructor(props: IProps) {
    super(props);
    this._HandleDocumentLoad = this._HandleDocumentLoad.bind(this);
    this._HandleDocumentLoadError = this._HandleDocumentLoadError.bind(this);
    this._RenderErrorScreen = this._RenderErrorScreen.bind(this);
    this._DecreaseScale = this._DecreaseScale.bind(this);
    this._IncreaseScale = this._IncreaseScale.bind(this);
    this._renderRow = this._renderRow.bind(this);
    this._RotateDocument = this._RotateDocument.bind(this);
    this._CheckLocalPdfAvailable = this._CheckLocalPdfAvailable.bind(this);
  }

  public componentDidMount(): void {
    this._CheckLocalPdfAvailable();
      }

  public componentDidUpdate(prevProps: IProps, prevState: IState): void {
    if (this.props.courseItem.CourseItemId !== prevProps.courseItem.CourseItemId) {
      this._CheckLocalPdfAvailable();
    }
    if (this.enableVariableHeightPDFViewer && prevState.pages !== this.state.pages) {
      if (this.state.pages.length === this._pdfInstance.numPages) {
        this.setState({ shouldShowPDF: true });
      }
    }
  }

  public componentWillUnmount(): void {
    URL.revokeObjectURL(this.state.localPdfUrl);
  }

  public render(): JSX.Element {
  const { actionMessage } = this.state;
  return (
    <React.Fragment>
      {actionMessage}
      <PdfContainer
        loading={this._RenderLoader()}
        error={this._RenderErrorScreen()}
        file={this._GetPdfFileUrl()}
        onLoadSuccess={this._HandleDocumentLoad}
        onLoadError={this._HandleDocumentLoadError}
      >
        {this.state.pages.length && (!this.enableVariableHeightPDFViewer || this.state.shouldShowPDF) ? (
          <StyledAutoSizer>
            {({ width, height }: Size): JSX.Element => {
              return (
                <List
                  width={width}
                  height={height}
                  rowHeight={this.enableVariableHeightPDFViewer ? this._GetRowHeight : this.state.pdfHeight ? this.state.pdfHeight + 24 : height}
                  rowRenderer={this._renderRow}
                  rowCount={this.state.pages.length}
                  overscanRowCount={3}
                  onScroll={this.enableVariableHeightPDFViewer ? this._OnScrollList : undefined}
                  scrollTop={this.enableVariableHeightPDFViewer && this.state.shouldScrollTop ? this.state.scrollTop: undefined}
                />
              );
            }}
          </StyledAutoSizer>
        ) : undefined}
      </PdfContainer>
      {this.state.pages.length > 0 &&
        <React.Fragment>
          <PdfActions id="pdf-actions" position="bottom">
            <Translation ns={translateNameSpaces}>
              {(translate) =>
                <React.Fragment>
                   <TooltipHost
                     content={translate("Rotate") as string}
                     directionalHint={DirectionalHint.leftCenter}
                     directionalHintForRTL={DirectionalHint.rightCenter}
                   >
                     <IconButton
                       onClick={this._RotateDocument}
                       iconProps={{ iconName: 'Rotate' }}
                       styles={FabIconButton}
                       ariaLabel={translate('Rotate', engTranslateOption)}
                     />
                   </TooltipHost>
                   <TooltipHost
                     content={translate('ZoomIn') as string}
                     directionalHint={DirectionalHint.leftCenter}
                     directionalHintForRTL={DirectionalHint.rightCenter}
                   >
                     <IconButton
                       onClick={this._IncreaseScale}
                       iconProps={{ iconName: 'CalculatorAddition' }}
                       styles={FabIconButton}
                       ariaLabel={translate('ZoomIn', engTranslateOption)}
                     />
                   </TooltipHost>
                   <TooltipHost
                     content={translate('ZoomOut') as string}
                     directionalHint={DirectionalHint.leftCenter}
                     directionalHintForRTL={DirectionalHint.rightCenter}
                   >
                     <IconButton
                       onClick={this._DecreaseScale}
                       iconProps={{ iconName: 'CalculatorSubtract' }}
                       styles={FabIconButton}
                       ariaLabel={translate('ZoomOut', engTranslateOption)}
                     />
                  </TooltipHost>
                </React.Fragment>
              }
            </Translation>
          </PdfActions>
        </React.Fragment>
      }
    </React.Fragment>
  );
  }

  /**
   * 
   * @returns The url to be used by the PDF Viewer
   */
  private _GetPdfFileUrl(): string {
    const { courseItem, file, networkStatus } = this.props;
    const { isLessonDownloaded, localPdfUrl } = this.state;
    const remotePdfUrl = DOMPurify.sanitize(file);

    // if certificate, return storage url
    if (courseItem.ItemType === CourseItemType.Certificate) {
      return remotePdfUrl;
    }

    return networkStatus === NetworkConnectivityStatus.Online ? remotePdfUrl : 
      isLessonDownloaded ? localPdfUrl : remotePdfUrl;
  }

  /**
   * Check whether local download data exists.
   * Set local url if present and revoke previous url if any
   * to free the blob of any references
   */
  private async _CheckLocalPdfAvailable(): Promise<void> {
    const { courseItem } = this.props;
    const { lessonContent, isLessonDownloaded } = await checkLocalMediaExists(courseItem.CourseItemId);

    if (this.state.localPdfUrl !== '') {
      URL.revokeObjectURL(this.state.localPdfUrl);
    }

    if (lessonContent) {
      const lessonMediaBlob = new Blob([lessonContent.data], { type: lessonContent.contentType });
      const localPdfUrl = URL.createObjectURL(lessonMediaBlob);
      this.setState({ isLessonDownloaded, localPdfUrl });
    } else {
      this.setState({ isLessonDownloaded: false, localPdfUrl: '' });
    }
  }
  
  private _OnScrollList = (params: { scrollTop: number,  }) => {
    this.scrollTop = params.scrollTop;
    this.setState({ shouldScrollTop: false });
  };

  private _IncreaseScale(event: React.MouseEvent<HTMLButtonElement>): void {
    this.setState({
      scale: this.state.scale + 0.1,
      shouldScrollTop: false,
      actionMessage: <Announced message={`Document Zoom in ${this.state.scale + 0.1}`} aria-live="assertive" />
    });
    if (this.enableVariableHeightPDFViewer) {
      this._RecomputePDFHeight();
    }
    else {
      this._UpdatePageHeight();
    }
  }

  private _DecreaseScale(event: React.MouseEvent<HTMLButtonElement>): void {
    if (this.state.scale >= 0.4) {
      this.setState({
        scale: this.state.scale - 0.1,
        shouldScrollTop: false,
        actionMessage: <Announced message={`Document Zoom out ${this.state.scale - 0.1}`} aria-live="assertive" />
      });
      if (this.enableVariableHeightPDFViewer) {
        this._RecomputePDFHeight();
      }
      else {
        this._UpdatePageHeight();
      }
    }
  }

  private _RotateDocument(): void {
    this.setState((prevState) => {
      return {
        ...prevState,
        rotate: (prevState.rotate + 90) % 360 as 0 | 90 | 180 | 270,
        shouldScrollTop: false,
        actionMessage: <Announced message={`Document rotated ${(prevState.rotate + 90) % 360}%`} aria-live="assertive" />
      }
    });
    if (this.enableVariableHeightPDFViewer) {
      this._RecomputePDFHeight();
    }
    else {
      this._UpdatePageHeight();
    }
  }

  private _GetRowHeight = (ind: Index): number => {
    const index = ind.index;
    return this.state.pageHeight[index + 1] ? this.state.pageHeight[index + 1] + 24 : 300;
  }

  private _renderRow(gridObject: ListRowProps): JSX.Element {
    return (
      <div role="row" key={gridObject.key} style={gridObject.style}>
        <StyledPage 
          key={gridObject.key} 
          scale={this.state.scale} 
          pageNumber={gridObject.index + 1} 
          rotate={this.state.rotate}
        />
      </div>
    );
  }

  private _UpdatePageHeight(pageNumber?: number): Promise<void> {
    return new Promise((resolve: Function, reject: Function) => {
      const _self = this;
      this._pdfInstance.getPage(pageNumber ? pageNumber : 1).then((page: any) => {
        const viewport = page.getViewport({ scale: _self.state.scale, rotate: _self.state.rotate });
        const height = _self.state.rotate % 180 === 0 ? viewport.height : viewport.width;
        _self.setState({ pdfHeight: height });
        if (pageNumber) {
          _self.setState(state => {
            return {
              ...state,
              pageHeight: {
                ...state.pageHeight,
                [pageNumber]: height
              }
            };
          });
        }
        resolve();
      }).catch(() => {
        reject();
      });
    });
  }

  private _RecomputePDFHeight = () => {
    const self = this;
    this.setState({ shouldShowPDF: false });
    for (let i = 1; i <= this._pdfInstance.numPages; i++) {
      this._UpdatePageHeight(i).then(() => {
        if (i == this._pdfInstance.numPages) { //update state on last page
          self.setState({ shouldScrollTop: true, shouldShowPDF: true, scrollTop: this.scrollTop });
        }
      });
    }
  }

  private _HandleDocumentLoad(pdf: Pdf): void {
    this.setState({ shouldShowPDF: false });
    const pages: number[] = [];
    const self = this;
    this._pdfInstance = pdf;
    
    if (this.enableVariableHeightPDFViewer) {
      for (let i = 1; i <= pdf.numPages; i++) {
        this._UpdatePageHeight(i).then(() => {
          pages.push(i);
          self.setState({ pages: pages.slice(0), rotate: 0 });
        });
      }
      self._UpdateCourseStatus();
    }
    else {
      this._UpdatePageHeight().then(() => {
        for (let i = 1; i <= pdf.numPages; i++) {
          pages.push(i);
        }
        self.setState({ pages, rotate: 0 });
        self._UpdateCourseStatus();
      });
    }
  }

  private _HandleDocumentLoadError(): void {
    trackException(new Error("PDF_LOAD_ERROR"), "PDF_LOAD_ERROR");
    const { courseItem } = this.props;
    this.props.updateCourseModule
      && this.props.updateCourseModule(courseItem, 'notcompleted');
  }

  private _UpdateCourseStatus(): void {
    const { courseItem } = this.props;
    this.props.updateCourseModule
      && this.props.updateCourseModule(courseItem, 'completed');
  }

  private _RenderErrorScreen(): JSX.Element {
    return (
      <Translation>
        {(translate) =>
          <EmptyStateWrapper>
            <EmptyStateNotification
              image={FAIL_TO_LOAD_FILE}
              headerId={'UnexpectedErrorHeading'}
              subHeaderId={'UnexpectedErrorSubHeading'}
              name={translate('FailedToLoad') as string}
            />
          </EmptyStateWrapper>
        }
      </Translation>
    );
  }

  private _RenderLoader(): JSX.Element {
    return this.props.isCertificate ? <EmptyStateWrapper>
      <EmptyStateNotification
        image={CertIncompleteImage}
        headerId={'CertificateGenerationText'}
        subHeaderId={'CertificateGenerationSubText'}
        name="Your certificate is being generated"
      />
    </EmptyStateWrapper>
      : <Spinner size={SpinnerSize.large} />;
  }
}

export default PDFViewer;