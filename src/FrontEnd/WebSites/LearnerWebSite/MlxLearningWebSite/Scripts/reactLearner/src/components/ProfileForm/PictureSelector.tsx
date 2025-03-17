import {
  Icon,
  IconButton,
  IPanelProps,
  IRenderFunction,
  Panel,
  PanelType,
  Slider,
  Stack,
  StackItem,
} from "@fluentui/react";
import * as React from "react";
import Cropper from "react-easy-crop";
import { connect } from "react-redux";
import { IAppState } from "../../redux/models";
import { Translation } from "react-i18next";
import {
  engTranslateOption,
  translateNameSpaces,
} from "../../utils/TranslationsHelper";
import { PanelContainer, PanelHeader } from "../AppMenuPanel/styles";
import {
  CropContainer,
  CroppingSlider,
  FullWidthStackItemStyles,
  HorizontalStackContainerStyles,
  HorizontalStackStyles,
  StackItemCentered,
} from "../ProfilePanel/styles";
import { AppConfig } from "../../config/appConfig";
import {
  IconButtonProfileImageMobileViewChromeClose,
  OptionsPanelProfilePictureMobileStyle,
  PanelCaptionProfilePhoto,
  PanelHeaderProfilePhotoText,
  ProfilePicUploadMobileViewBtn,
  StackItemCenteredProfilePhoto,
  OptionsPanelBackButton
} from "./styles";
interface IState {
  profilePic: string | Blob | boolean | undefined;
}
const PictureSelector = ({
  profile,
  profilePic,
  crop,
  zoom,
  aspect,
  onCropChange,
  onCropComplete,
  onZoomChange,
  showGrid,
  closeImageCropper,
  onSelectFile,
  croppedImg,
  closeProfileImageViewerMobile,
}: any) => {
  const fileInputRef = React.useRef<any>(null);

  const GetResponsiveWidth = () => {
    const isLargeScreen = window.matchMedia("(min-width: 520px)");
    if (isLargeScreen.matches) {
      return "520px";
    } else {
      return "100%";
    }
  };

  const RenderPanelHeader = (): IRenderFunction<IPanelProps> => () =>(
  <Translation ns={translateNameSpaces}>
     {(translate) => 
    (
      <PanelHeader>
        <PanelHeaderProfilePhotoText id="panel-heading">
          <IconButton
            iconProps={{ iconName: "Back" }}
            ariaLabel={"back"}
            styles={OptionsPanelBackButton}
            onClick={closeProfileImageViewerMobile}
            data-automation-id="options-panel-back-btn"
          />
          <PanelCaptionProfilePhoto id="panel-heading">
            {translate("ProfilePhotoText") as string}
          </PanelCaptionProfilePhoto>
        </PanelHeaderProfilePhotoText>
        <IconButton
          styles={IconButtonProfileImageMobileViewChromeClose}
          iconProps={{ iconName: "Accept" }}
          onClick={closeImageCropper}
          ariaLabel={"close"}
          data-automation-id="profile-options-done-button"
        />
      </PanelHeader>
    )}
    </Translation>
  )

  return (
    <Translation ns={translateNameSpaces}>
      {(translate) => (
        <Panel
          role="tabpanel"
          layerProps={{ eventBubblingEnabled: true }}
          styles={OptionsPanelProfilePictureMobileStyle}
          type={PanelType.custom}
          isOpen={true}
          customWidth={GetResponsiveWidth()}
          onRenderNavigation={RenderPanelHeader()}
        >
          <PanelContainer>
            <React.Fragment>
              <Stack horizontal wrap styles={HorizontalStackContainerStyles}>
                <StackItem styles={FullWidthStackItemStyles}>
                  <CropContainer>
                    <Cropper
                      image={profilePic}
                      crop={crop}
                      zoom={zoom}
                      aspect={aspect}
                      onCropChange={onCropChange}
                      onCropComplete={onCropComplete}
                      onZoomChange={onZoomChange}
                      showGrid={showGrid}
                      cropShape={"round"}
                    />
                  </CropContainer>
                </StackItem>
                <StackItem styles={FullWidthStackItemStyles}>
                  <Stack
                    styles={HorizontalStackStyles}
                    tokens={{ childrenGap: 15 }}
                  >
                    {croppedImg.length && (
                      <StackItem
                        align="center"
                        styles={FullWidthStackItemStyles}
                      >
                        <div>{translate("DragToAdjust") as string}</div>
                      </StackItem>
                    )}
                    {croppedImg.length && (
                      <StackItem
                        align="center"
                        styles={FullWidthStackItemStyles}
                      >
                        <Stack horizontal styles={HorizontalStackStyles}>
                          <StackItem
                            grow={1}
                            styles={StackItemCenteredProfilePhoto}
                          >
                            <Icon
                              iconName="CalculatorSubtract"
                              style={{ fontSize: 12 }}
                            />
                          </StackItem>
                          <StackItem grow={10} styles={StackItemCentered}>
                            <Slider
                              value={zoom}
                              min={1}
                              max={3}
                              step={0.1}
                              ariaLabel={translate("Zoom", engTranslateOption)}
                              showValue={false}
                              styles={CroppingSlider}
                              onChange={(zoom) => onZoomChange(zoom)}
                            />
                          </StackItem>
                          <StackItem
                            grow={1}
                            styles={StackItemCenteredProfilePhoto}
                          >
                            <Icon iconName="Add" style={{ fontSize: 12 }} />
                          </StackItem>
                        </Stack>
                      </StackItem>
                    )}
                    <StackItem>
                      <Stack
                        horizontal
                        horizontalAlign="center"
                        styles={HorizontalStackStyles}
                        tokens={{ childrenGap: 10 }}
                      >
                        <StackItem>
                          <ProfilePicUploadMobileViewBtn
                            ref={fileInputRef}
                            type="file"
                            accept={AppConfig.profilePicExt}
                            onChange={onSelectFile}
                            name="edit"
                            role="button"
                          />
                        </StackItem>
                      </Stack>
                    </StackItem>
                  </Stack>
                </StackItem>
              </Stack>
            </React.Fragment>
          </PanelContainer>
        </Panel>
      )}
    </Translation>
  );
};
const mapStateToProps = (state: IAppState) => ({
  profile: state.profile,
  formState: state.form,
  currentLanguage: state.user.currentLanguage,
  userDetails: state.user.userDetails,
  isProfileEditable: state.ui.isProfileEditable,
});
export default connect(mapStateToProps)(PictureSelector);
