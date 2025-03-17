import React from 'react';
import { Modal } from 'office-ui-fabric-react/lib/Modal';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { DetailsList, DetailsListLayoutMode, SelectionMode } from 'office-ui-fabric-react/lib/DetailsList';
import { PivotItem, Pivot } from '@fluentui/react/lib/Pivot';
import { _sortItems, DownloadReportsFromURL } from '../utilities/commonhelper.jsx';
import * as constants from './../utilities/constants.jsx';

const pivotStyles = {
  root: {
      borderBottom: '1px solid #ECECEC',
  },
  linkContent: {
      fontSize: '18px',
  }
};

const ModalComponent = (props) => {
  let { enrolledItems, enrolledColumns, reportCardData, isModal, dismissModal, id, translate, groupAndLearningPathData: { userGroups = null, userLearningPaths = null } = {} } = props;

  function downloadLearnerReportCardData(userId) {
    var url_generating_pdf = '/api/v1/Reports/Learner/' + userId + '/ReportCard';
    DownloadReportsFromURL(url_generating_pdf);
  }

  return (
    <Modal
      isOpen={isModal}
      onDismiss={dismissModal}
      isBlocking={false}
      containerClassName="ms-modalExample-container"
    >
      <div className="ms-modalExample-header ms-clearfix">
        <IconButton iconProps={{ iconName: 'Cancel' }} className="btn-cancel ms-fontColor-white ms-fontColor-white--hover" ariaLabel={translate('CancelSmall')} onClick={dismissModal} />
        <div className="flt-left">
          <img alt={reportCardData.NameOfUser} src={reportCardData.ProfilePicURIOfUser == null || reportCardData.ProfilePicURIOfUser == "" ? constants.defaultImage : reportCardData.ProfilePicURIOfUser} />
          <div className="media-user-header">
            <h4 id="userNameID">{reportCardData.NameOfUser}</h4>
            <div className="modal-number">{reportCardData.ContactOfUser}</div>
            <div className="modal-number">{reportCardData.EmailOfUser}</div>
          </div>
        </div>
        <div className="flt-right">
          <button type="submit" onClick={() => { downloadLearnerReportCardData(id) }} className="btn-rnd-glass">
            <Icon ariaLabel={translate('DownloadReportCard')} iconName='Download' className='ms-IconExample' /> {translate('DownloadReportCard')}
          </button>
        </div>
      </div>
      <div className="ms-modalExample-body" data-is-scrollable="true" style={props.modalHeaderHeight > 0 ? { height: "calc(80vh - " + props.modalHeaderHeight + "px)", marginTop: props.modalHeaderHeight + "px" } : {}}>
        <ul className="ls-top-head clearfix">
          <li>
            <div className="ls-media">
              <div className="ls-ms-icon">
                <img src="/Content/images/modules.png" alt={translate('Modules')} />
              </div>
              <div className="ls-ms-view">
                <div className="text-lg">{reportCardData.AverageQuizScoreForUser}</div>
                <span className="text-uppercase card-heading-color">{translate('AvgQuizScore')}</span>
              </div>
            </div>
          </li>
          <li>
            <div className="ls-media">
              <div className="ls-ms-icon">
                <img src="/Content/images/lessons-quiz.png" alt={translate('LessonQuiz')} />
              </div>
              <div className="ls-ms-view">
                <div className="col-grid-50">
                  <div className="text-lg">{reportCardData.NumberOfModulesCompleted}</div>
                  <span className="text-uppercase card-heading-color">{translate('CoursesCompleted')}</span>
                </div>
                <div className="col-grid-50">
                  <div className="text-lg">{reportCardData.TotalNumberOfModulesEnrolled}</div>
                  <span className="text-uppercase card-heading-color">{translate('CoursesEnrolled')}</span>
                </div>
              </div>
            </div>
          </li>
          {userGroups && <li>
            <div className="ls-media">
              <div className="ls-ms-icon">
                <Icon iconName="GroupObject" className="modal-text-icon" />
              </div>
              <div className="ls-ms-view">
                <div className="text-lg">{userGroups.length}</div>
                <span className="text-uppercase card-heading-color">{translate('GroupsEnrolled_AllCaps')}</span>
              </div>
            </div>
          </li>}
          {userLearningPaths && <li>
            <div className="ls-media">
              <div className="ls-ms-icon">
                <Icon iconName="D365TalentLearn" className="modal-text-icon" />
              </div>
              <div className="ls-ms-view">
                <div className="text-lg">{userLearningPaths.length}</div>
                <span className="text-uppercase card-heading-color">{translate('LearningPathsEnrolled_AllCaps')}</span>
              </div>
            </div>
          </li>}
        </ul>
        <Pivot styles={pivotStyles}>
          <PivotItem headerText={translate('EnrolledCoursesNew')} itemCount={enrolledItems.length}>
            <p hidden={enrolledItems.length > 0} className="ms-textAlignCenter">{translate('NotEnrolledcourse', { 0: translate(window.CourseMap) })}</p>
            <DetailsList
              styles={{
                root: {
                  selectors: {
                    '.ms-DetailsRow-cell': {
                      color: '#000000',
                    }
                  }
                }
              }}
              className={enrolledItems.length == 0 ? "hide ms-custom-overflowX" : "show ms-custom-overflowX"}
              setKey='set'
              items={enrolledItems}
              columns={enrolledColumns}
              layoutMode={DetailsListLayoutMode.justified}
              selectionMode={SelectionMode.none} />
          </PivotItem>
          {userGroups && (
            <PivotItem headerText={translate('EnrolledGroups')} itemCount={userGroups.length} >
              <div className="modal-list-container">
              <p hidden={userGroups.length > 0}>{translate('UserNotEnrolledGroup')}</p>
                {userGroups && userGroups.map((item) => {
                  return (
                    <div className="modal-list-item" key={item.GroupId}>
                      <span className="span-icon">{item.Rules && <Icon iconName="LightningBolt" />}</span>
                      <span className="paddingLeft-10" aria-label={item.GroupName}>{item.GroupName}</span>
                    </div>
                  );
                })}
              </div>
            </PivotItem>
          )}
          {userLearningPaths && (
            <PivotItem headerText={translate('LearningPathSectionText')} itemCount={userLearningPaths.length}>
              <div className="modal-list-container">
              <p hidden={userLearningPaths.length > 0}>{translate('UserNotEnrolledLearningPath')}</p>
                {userLearningPaths && userLearningPaths.map((item) => {
                  return (
                    <div className="modal-list-item" key={item.Id}>
                      <img className="learingpath-img" src={item.Logo || "/Content/images/media_fallback_icon_350px.png"} alt={translate('ImageLogo')} />
                      <span className="paddingLeft-10" aria-label={item.Name}>{item.Name}</span>
                    </div>
                  );
                })}
              </div>
            </PivotItem>
          )}
        </Pivot>
      </div>
    </Modal>
  )
}
export default ModalComponent;