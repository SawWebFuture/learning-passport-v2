import React from 'react';
import DOMPurify from 'dompurify';
import { Translate } from 'react-localize-redux';
import { DownloadReportsFromURL } from './../utilities/commonhelper.jsx';
import { IconButton } from 'office-ui-fabric-react';
import { TooltipHost } from 'office-ui-fabric-react/lib/Tooltip';
import { trackEvent, IEventNames, IEventTypes, IEventPages } from '../utilities/AppInsighthelper';

class DetailsGridHeader extends React.Component {
  constructor(props) {
    super(props);
  }
  
  trackDownloadEvent = (type, downloadUrl) => {
    const eventData = {
      eventType: IEventTypes.click,
      pageName: IEventPages.analytics,
      metadata: { download_url: downloadUrl}
    };
    switch (type) {
      case 'Category':
        trackEvent({ name: IEventNames.categoryDownloadAnalyticsClick, ...eventData });
        break;
      case 'Course':
        trackEvent({ name: IEventNames.courseDownloadAnalyticsClick, ...eventData });
        break;
      case 'Lessons':
        trackEvent({ name: IEventNames.lessonsDownloadAnalyticsClick, ...eventData });
        break;
      case 'Learner Performance':
        trackEvent({ name: IEventNames.learnerPerformanceDownloadAnalyticsClick, ...eventData });
        break;
      case 'Assessments':
        trackEvent({ name: IEventNames.assessmentsDownloadAnalyticsClick, ...eventData });
        break;
      default:
        break;
    }
  }

  downloadLink = () => {
    const { downloadUrl, gridName } = this.props;
    this.trackDownloadEvent(gridName, downloadUrl);
    DownloadReportsFromURL(downloadUrl);
  }

  render() {
    let { title, count, downloadUrl, isHeaderInfoIcon } = this.props;
    title = DOMPurify.sanitize(title);
    downloadUrl = DOMPurify.sanitize(downloadUrl);
    return (
      count != "" && title != "" && <div className="table-section">
        <div className="clearfix">
          <h3 className="pull-left">{title}
            {isHeaderInfoIcon ?
              <span>
                <TooltipHost content={count} calloutProps={{ gapSpace: 0, calloutWidth: 200 }}>
                  <IconButton iconProps={{ iconName: 'InfoSolid' }} ariaLabel={count} className="lp-info-icon" />
                </TooltipHost>
              </span> :
              <small> ({count})</small>
            }
          </h3>
          {downloadUrl && (
            <Translate>
            {({ translate }) => (
              <button type="button" onClick={this.downloadLink} className="btn btn-default btn-grid-primary pull-right">
                <i className="k-icon k-i-download"></i>
                {translate('Downloadlist')}
              </button>
            )}
            </Translate>
          )}
        </div>
      </div>)
  }
}
export default DetailsGridHeader;