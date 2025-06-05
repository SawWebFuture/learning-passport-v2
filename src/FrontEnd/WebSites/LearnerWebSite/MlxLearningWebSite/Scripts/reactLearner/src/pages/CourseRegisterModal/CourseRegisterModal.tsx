import * as React from 'react';
import DOMPurify from 'dompurify';
import { connect } from 'react-redux';
import { Translation, Trans as Translate } from 'react-i18next';
import { IAppState } from '../../redux/models';
import { IRegisterModalState } from '../../redux/course/models';
import { Dispatch } from 'redux';
import {
  ModalHeading,
  ModalImage,
  ModalDesc,
  DialogStyles,
  ModalListContainer,
  ModalListItem,
  ModalActions,
} from './styles';
import { CloseRegisterModal, PostCourseForRegisterRequest } from '../../redux/course/actions';
import { AppConfig } from '../../config/appConfig';
import { PrimaryButton, DefaultButton } from 'office-ui-fabric-react/lib/Button';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react/lib/Spinner';
import { IUser } from '../../redux/user/models';
import { signInUrl } from '../../utils/AuthIdentityNavigation';
import { Modal } from 'office-ui-fabric-react/lib/Modal';
import {
  IEventType,
  ITrackEventNames,
  trackEvent,
} from "../../utils/AppInsightHelper";
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';
import { ShowOrHideCommandBar } from '../../redux/ui/actions';

interface IProps {
  user: IUser;
  dispatch: Dispatch;
  modalInfo: IRegisterModalState;
}
interface IState {}

/**
 * Course Register Modal
 *
 * @class CourseRegisterModal
 * @extends {React.Component<IProps, IState>}
 */
class CourseRegisterModal extends React.Component<IProps, IState> {
  constructor(props: IProps) {
    super(props);
    this._CloseModal = this._CloseModal.bind(this);
    this._GetCourseImage = this._GetCourseImage.bind(this);
    this._OnSubmitRegister = this._OnSubmitRegister.bind(this);
  }

  public render(): JSX.Element | false {
    const { opened, courseModal, loading } = this.props.modalInfo;
    return opened && (
      <Modal
        styles={DialogStyles}
        isOpen={opened}
        onDismiss={this._CloseModal}
      >
        {!loading ? (
          <Translation ns={translateNameSpaces}>
            {(translate) =>
              <React.Fragment>
                <ModalListContainer id="modal-list-container" role="presentation" tabIndex={0}>
                  <ModalImage
                    image={this._GetCourseImage(courseModal!.CourseImage)}
                    id="modal-image"
                    role='img'
                    aria-label={translate('CourseImage', engTranslateOption)}
                  />
                  <ModalHeading id="modal-content-heading">{DOMPurify.sanitize(courseModal!.CourseName)}</ModalHeading>
                  {courseModal!.CourseDescription &&
                    <ModalDesc id="modal-content-description">{DOMPurify.sanitize(courseModal!.CourseDescription)}</ModalDesc>
                  }
                  <ModalDesc id="modal-content-fixed-description">
                    <Translate i18nKey="Whatwillbecovered" />
                  </ModalDesc>
                  {courseModal!.CourseItems.map((item: string, index: number) => 
                  <ModalListItem id={`modal-content-list-items${index}`} key={index}>
                      <div className="bullet" />
                      <p>{DOMPurify.sanitize(item)}</p>
                    </ModalListItem>
                  )}
                </ModalListContainer>
                <ModalActions id="modal-button-container">
                  <DefaultButton
                    data-automation-id="cancel-course-registration"
                    onClick={this._CloseModal}
                    ariaLabel={translate('Cancel', engTranslateOption)}
                    text={translate('Cancel') as string}
                  />
                  <PrimaryButton
                    data-automation-id="submit-course-registration"
                    onClick={this._OnSubmitRegister}
                    styles={{root: { marginLeft: 8 }}}
                    ariaLabel={translate('Register', engTranslateOption)}
                    text={translate('Register') as string}
                  />
                </ModalActions>
              </React.Fragment>
            }
          </Translation>
        ) : (
          <Spinner
            size={SpinnerSize.medium}
          />
        )}
      </Modal>
    );
  }

  /**
   * Register Course on button click
   *
   * @private
   * @memberof CourseRegisterModal
   */
  private _OnSubmitRegister(): void {
    if (this.props.user.isAuthenticated) {
      this.props.dispatch(ShowOrHideCommandBar.create({ status: false }));
      this.props.dispatch(PostCourseForRegisterRequest.create({
        courseId: this.props.modalInfo.courseId,
        ImportContentType: this.props.modalInfo.courseModal?.ImportContentType || 3,
        ImportContentURL: this.props.modalInfo.courseModal?.ImportContentURL || '',
      }));
      this._CloseModal();
      window.location.assign(`#/course/${this.props.modalInfo.courseId}/item/${this.props.modalInfo.courseItemId}`);
      trackEvent(ITrackEventNames.learnerCourseRegistrationClick, {
        type: IEventType.click,
      });
    } else {
      window.location.assign(signInUrl() as string);
    }
  }

  /**
   * Get Course Image
   *
   * @private
   * @param {string} image
   * @returns {string}
   * @memberof CourseRegisterModal
   */
  private _GetCourseImage(image: string): string {
    return image ? image : AppConfig.defaultCourseIcon;
  }

  /**
   * Close Modal
   *
   * @private
   * @memberof CourseRegisterModal
   */
  private _CloseModal(): void {
    this.props.dispatch(CloseRegisterModal.create({}));

    if (window.location.hash.match(/course\/\d+\/item/)) {
      window.location.hash = "#";
    }
  }
}

const mapStateToProps = (state: IAppState) => ({
  user: state.user.userDetails,
  modalInfo: state.courses.modalInfo
});

export default connect(mapStateToProps)(CourseRegisterModal);
