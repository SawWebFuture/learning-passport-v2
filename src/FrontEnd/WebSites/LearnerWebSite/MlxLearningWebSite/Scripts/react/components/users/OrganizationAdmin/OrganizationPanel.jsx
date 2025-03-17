import React, { useContext, useState } from "react";
import { CommandBar } from "@fluentui/react/lib/CommandBar";
import { PrimaryButton, IconButton } from "@fluentui/react/lib/Button";
import { Panel, PanelType } from "@fluentui/react/lib/Panel";
import { FontIcon } from "@fluentui/react/lib/Icon";
import {
  DetailsList,
  DetailsListLayoutMode,
  SelectionMode,
} from "@fluentui/react/lib/DetailsList";
import { elementContains } from "office-ui-fabric-react";
import { PanelBase } from "office-ui-fabric-react/lib/components/Panel/Panel.base";
import { OrganizationContext } from "../../store/organizationStore/OrganizationState";
import OrganizationModal from "./OrganizationModal";
import { deleteOrganization } from "../../utilities/OrganizationAdminHelper";
import ConfirmDialog from "../../settings/certificateTemplates/ConfirmDialog";
import { withLocalize } from "react-localize-redux";
import {
  trackEvent,
  IEventNames,
  IEventPages,
  IEventTypes,
} from "../../utilities/AppInsighthelper";

const OrganizationPanel = ({ translate }) => {
  const [state, dispatch] = useContext(OrganizationContext);
  const [orgId, setOrgId] = useState(0);
  const [hideDeleteDialog, setHideDeleteDialog] = useState(true);

  const onRenderPanelHeader = () => (
    <div className="panel-header ms-fontColor-white">
      <FontIcon iconName="FolderList" className="ms-fontSize-su pull-left" />
      <h2 className="organizationPanelHeaderTitle">
        {translate("ManageOrganizations")}
      </h2>
      <span className="organizationPanelHeaderSubtitle">
        {translate("OrganizationPanelInfo")}
      </span>
    </div>
  );

  const organizationListColumns = [
    {
      key: "name",
      name: translate("Name"),
      fieldName: "name",
      minWidth: 50,
      maxWidth: 150,
      isResizable: true,
      data: "string",
      ariaLabel: translate("OrganizationName"),
    },
    {
      key: "description",
      name: translate("Description"),
      fieldName: "description",
      minWidth: 150,
      maxWidth: 250,
      isResizable: true,
      data: "string",
      ariaLabel: translate("OrganizationDescription"),
    },
    {
      key: "actions",
      name: null,
      fieldName: "actions",
      minWidth: 50,
      maxWidth: 150,
      isResizable: true,
      ariaLabel: translate("ActionsForOrganization"),
      onRender: (item) => (
        <div className="organizationActionContainer">
          <IconButton
            iconProps={{ iconName: "Edit" }}
            title={translate("EditOrganization")}
            data-automation-id = 'org-edit-icon'
            ariaLabel={translate("Edit")}
            onClick={() => {
              trackEvent({
                name: IEventNames.editOrganizationClick,
                pageName: IEventPages.organizationAdministrators,
                eventType: IEventTypes.click,
                metadata: { organization_id: item.id },
              });
              dispatch({ type: "SET_SELECT_ORG", payload: item.id });
              dispatch({ type: "OPEN_ORG_MODAL", payload: true });
            }}
          />
          <IconButton
            iconProps={{ iconName: "Delete" }}
            title={translate("DeleteOrganization")}
            ariaLabel={translate("Delete")}
            data-automation-id = 'org-delete-icon'
            onClick={() => {
              trackEvent({
                name: IEventNames.deleteOrganizationClick,
                pageName: IEventPages.organizationAdministrators,
                eventType: IEventTypes.click,
                metadata: { organization_id: item.id },
              });
              setOrgId(item.id);
              setHideDeleteDialog(false);
            }}
          />
        </div>
      ),
    },
  ];

  const commandBarControls = [
    {
      key: "addOrganization",
      name: translate("AddOrganization"),
      iconProps: {
        iconName: "Add",
      },
      'data-automation-id' : 'add-org-btn',
      title: translate("AddOrganization"),
      onClick: () => dispatch({ type: "OPEN_ORG_MODAL", payload: false }),
    },
  ];

  return (
    <div className="main-wrapper-manage-organization ms-bgColor-white">
      {onRenderPanelHeader()}
      <CommandBar isSearchBoxVisible={false} items={commandBarControls} />
      <div className="organizationListContainer">
        <DetailsList
          items={state.organizations}
          columns={organizationListColumns}
          layoutMode={DetailsListLayoutMode.justified}
          selectionMode={SelectionMode.none}
        />
      </div>
      <OrganizationModal />
      <ConfirmDialog
        title={translate("DeleteCertificateString")}
        content={translate("DeleteOrganizationConfirmInfo")}
        hideDialog={hideDeleteDialog}
        onConfirm={() => {
          deleteOrganization(orgId, dispatch, translate);
          setHideDeleteDialog(true);
        }}
        onDismiss={() => setHideDeleteDialog(true)}
      />
    </div>
  );
};

export default withLocalize(OrganizationPanel);
