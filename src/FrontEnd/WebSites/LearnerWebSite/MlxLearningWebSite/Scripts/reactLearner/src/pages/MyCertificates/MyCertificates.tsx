import React, { useEffect, useState } from 'react';
import { connect } from 'react-redux';
import { useTranslation } from 'react-i18next';
import DOMPurify from 'dompurify';
import { Dispatch } from 'redux';
import { withRouter, RouteComponentProps, NavLink } from 'react-router-dom';
import {
  TooltipHost, DirectionalHint, getRTL, Icon, Shimmer, ShimmerElementsGroup,
  ShimmerElementType as ElemType
} from '@fluentui/react';
import { IAppState } from '../../redux/models';
import { ICertificateState, ICourseCertificateState, ILearningPathCertificateState, CertificateStatus } from '../../redux/course/models';
import { AppConfig } from '../../config/appConfig';
import {
  MyCertificatesPageContainer, AllCertificatesContainer, LearningPathContainer, CourseContainer, CertificateHeaderText, LearningPathCard, CardContainerDiv, CardImageDiv,
  CourseCardImageDiv, LearningPathImage, CardInfoDiv, LearningPathCardTitle, CourseCard, CourseContainerDiv, CertificatesContentDiv, BackIconStyles
} from './styles';
import { CardInfoDiv as CourseCardInfoDiv, CourseCardTitle } from '../../components/CourseCard/styles';
import { ViewCertificateModal } from '../../components/ViewCertificate/ViewCertificate';
import { GetAllCertificatesDetails } from '../../redux/course/actions';
import { GetCourseCertificateRequest } from '../../redux/lesson/actions';
import { GetLearningPathCertificateRequest } from '../../redux/learningpath/actions';
import { BackLinkContainer } from '../LearningPathPage/styles';
import { ShimmerWrapper, ShimmerWhite, ShimmerGrey } from '../../styles';
import ContentFooter from '../../components/ContentFooter';
import { toastHelper } from '../../utils/toastHelper';
import { INotificationType } from '../../components/AppNotification/AppNotification';
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';


interface IProps extends RouteComponentProps {
  dispatch: Dispatch;
  certificateDetails: ICertificateState,
  certifcateError: boolean;
  isCertificatesLoaded?: boolean;
  currentLanguage: string | undefined;
}

const MyCertificates: React.FunctionComponent<IProps> = (props: IProps) => {
  const [currentCertificate, setCurrentCertificate] = useState<ICourseCertificateState | ILearningPathCertificateState | null>(null);
  const [isCourseCertificate, setIsCourseCertificate] = useState<boolean>(false);
  const { t: translate } = useTranslation(translateNameSpaces);

  const GetAllCertificates = () => {
    props.dispatch(GetAllCertificatesDetails.create({}));
  };

  useEffect(() => {
    document.title = translate("MyCertificates") as string;
    GetAllCertificates();
  }, [props.currentLanguage]);

  const queueCertificateForRegeneration = (certificate: ICourseCertificateState | ILearningPathCertificateState, isCourseCertificate: boolean) => {
    isCourseCertificate ? 
    props.dispatch(GetCourseCertificateRequest.create({courseId: (certificate as ICourseCertificateState).courseId, courseItemId: null})) :
    props.dispatch(GetLearningPathCertificateRequest.create({learningPathId: (certificate as ILearningPathCertificateState).learningPathId}))
  }

  const showCertificate = (Certificate: ICourseCertificateState | ILearningPathCertificateState, isCourseCertificate: boolean) => {
    setCurrentCertificate(Certificate);
    setIsCourseCertificate(isCourseCertificate);
    Certificate.certificateStatus === CertificateStatus.Regenerate && queueCertificateForRegeneration(Certificate, isCourseCertificate);
  }

  const showError = () => {
    toastHelper(
      'RefreshPageAfterSometime',
      'PageRefreshFailed',
      INotificationType.error,
      '',
      '',
      '',
      { autoClose: false }
    );
  }

  return (
    <React.Fragment>
      {props.certifcateError && showError()}
      <CertificatesContentDiv>
        <BackLinkContainer topPosition={(AppConfig.hideTopNavBar && !GetUserInfo().isAdmin) ? 0 : 56}>
          <NavLink data-automation-id="view-certs-back-btn" to={'/'} className="back-to-course-link" aria-label={translate('BackCourse', engTranslateOption)}>
            <Icon
              styles={BackIconStyles}
              iconName={getRTL() ? 'Forward' : 'Back'}
              tabIndex={-1}
            />
            {translate("BackCourse")}
          </NavLink>
        </BackLinkContainer>
        <MyCertificatesPageContainer>
          <AllCertificatesContainer role='main'>
            <Shimmer
              customElementsGroup={GetShimmerLayout(true)}
              width={'100%'}
              isDataLoaded={!!props.isCertificatesLoaded}
            >
              {!!props.certificateDetails.learningPathCertificates.length && <>
                <CertificateHeaderText>{translate("LearningPathCertificates", { 0: props.certificateDetails.learningPathCertificates.length })}</CertificateHeaderText>
                <LearningPathContainer>
                  {props.certificateDetails.learningPathCertificates.map((certificate, index) => (
                    <LearningPathCard key={`LP_${index}`}>
                      <CardContainerDiv
                        aria-label={DOMPurify.sanitize(certificate.learningPathName)}
                        role="link"
                        tabIndex={0}
                        onClick={() => showCertificate(certificate, false)}
                        onKeyPress={() => showCertificate(certificate, false)}
                      >
                        <CardImageDiv>
                          <LearningPathImage src={AppConfig.defaultCertificateIcon} aria-label={certificate.learningPathName} alt={certificate.learningPathName} />
                        </CardImageDiv>
                        <CardInfoDiv>
                          <TooltipHost
                            key={'course'}
                            content={DOMPurify.sanitize(certificate.learningPathName)}
                            directionalHint={DirectionalHint.bottomLeftEdge}
                            calloutProps={{ gapSpace: 0 }}
                          >
                            <LearningPathCardTitle>{DOMPurify.sanitize(certificate.learningPathName)}</LearningPathCardTitle>
                          </TooltipHost>
                        </CardInfoDiv>
                      </CardContainerDiv>
                    </LearningPathCard>
                  ))}
                </LearningPathContainer>
              </>}
            </Shimmer>
            <Shimmer
              customElementsGroup={GetShimmerLayout(false)}
              width={'100%'}
              isDataLoaded={!!props.isCertificatesLoaded}
            >
              {!!props.certificateDetails.courseCertificates.length && <>
                <CertificateHeaderText>{translate("CourseCertificates", { 0: props.certificateDetails.courseCertificates.length })}</CertificateHeaderText>
                <CourseContainer>
                  {props.certificateDetails.courseCertificates.map((course) => (
                    <CourseCard key={course.courseId}>
                      <CourseContainerDiv
                        aria-label={DOMPurify.sanitize(course.courseName)}
                        role="link"
                        tabIndex={0}
                        onClick={() => showCertificate(course, true)}
                        onKeyPress={() => showCertificate(course, true)}
                      >
                        <CourseCardImageDiv>
                          <LearningPathImage src={AppConfig.defaultCertificateIcon} aria-label={course.courseName} alt={course.courseName} />
                        </CourseCardImageDiv>
                        <CourseCardInfoDiv>
                          <TooltipHost
                            key={'course'}
                            content={DOMPurify.sanitize(course.courseName)}
                            directionalHint={DirectionalHint.bottomLeftEdge}
                            calloutProps={{ gapSpace: 0 }}
                          >
                            <CourseCardTitle>{DOMPurify.sanitize(course.courseName)}</CourseCardTitle>
                          </TooltipHost>
                        </CourseCardInfoDiv>
                      </CourseContainerDiv>
                    </CourseCard>
                  ))}
                </CourseContainer>
              </>}
            </Shimmer>
          </AllCertificatesContainer>
          <ContentFooter
            organisation={translate('Copyright_Message') as string}
            privacyLink={AppConfig.PrivacyLink}
            privacy={translate('Privacy') as string}
            hideAll={AppConfig.hideDefaultFooterInLearner}
            hideBranding={AppConfig.hideBrandingInLearner}
            className="my-certificates-footer"
          />
        </MyCertificatesPageContainer>
        {currentCertificate &&
          <ViewCertificateModal
            isOpen={!!currentCertificate}
            closeModal={() => setCurrentCertificate(null)}
            certificateUrl={(currentCertificate.url).replace(/[{}]/g, "")}
            title={(isCourseCertificate ? translate("CourseCertificate") : translate('LearningPathCertificate')) as string}
            status={currentCertificate.certificateStatus}
          />
        }
      </CertificatesContentDiv>
    </React.Fragment>
  );
};


const GetShimmerLayout = (isLearningpath: boolean) => {
  const _columnCount = Math.round((window.innerWidth * 0.86) / (isLearningpath ? 550 : 250));
  const width = 100 / _columnCount;
  const cardHeight = window.matchMedia('screen and (max-width: 479px)').matches ? AppConfig.shimmerMobileCardHeight : (isLearningpath ? 100 : AppConfig.shimmerDesktopCardHeight);
  const ShimmerElements = [];
  for (let i = 0; i < _columnCount; i++) {
    ShimmerElements.push(
      { type: ElemType.gap, width: '1%', height: cardHeight },
      { type: ElemType.line, width: `${width}%`, height: cardHeight },
      { type: ElemType.gap, width: '1%', height: cardHeight },
    );
  }
  return (
    <ShimmerWrapper>
      <ShimmerWhite _height={16} />
      <ShimmerGrey _height={32} />
      <ShimmerWhite _height={16} />
      <ShimmerElementsGroup
        shimmerElements={ShimmerElements}
      />
      <ShimmerElementsGroup
        shimmerElements={[
          { type: ElemType.gap, width: '100%', height: 16 },
        ]}
      />
      <ShimmerElementsGroup
        shimmerElements={ShimmerElements}
      />
      <ShimmerElementsGroup
        shimmerElements={[
          { type: ElemType.gap, width: '100%', height: 16 },
        ]}
      />
      <ShimmerGrey _height={32} />
    </ShimmerWrapper>
  );
}
const mapStateToProps = (state: IAppState) => ({
  certificateDetails: state.courses.certificateDetails,
  isCertificatesLoaded: state.courses.isCertificatesLoaded,
  currentLanguage: state.user.currentLanguage,
});

export default withRouter(connect(mapStateToProps)(MyCertificates));