import React, { useState, useEffect, useContext } from 'react';
import { withLocalize } from 'react-localize-redux';
import { CommandBar } from '@fluentui/react/lib/CommandBar';
import { DetailsListLayoutMode, SelectionMode } from '@fluentui/react/lib/DetailsList';
import { ShimmeredDetailsList } from '@fluentui/react/lib/ShimmeredDetailsList';
import { IconButton } from '@fluentui/react/lib/Button';
import EmptyStateNote from './EmptyStateNote';
import OrganizationAdminModal from './OrganizationAdminModal';
import { OrganizationContext } from '../../store/organizationStore/OrganizationState';
import { fetchOrganizationAdmins, deleteOrganizationAdmin, fetchOrganizationsForAdmin } from '../../utilities/OrganizationAdminHelper';
import { getListCoumnWidth } from '../../utilities/analyticshelper';
import { styles } from '../../utilities/styles';
import './OrganizationAdmin.css';
import ConfirmDialog from '../../common/ConfirmDialog';

const { SuperAdministrator, currentUserContact, isMultiOrgDeployment } = window;

const OrganizationAdmin = ({ translate }) => {
  const [state, dispatch] = useContext(OrganizationContext);
  const [isPanelOpen, setIsPanelOpen] = useState(false);
  const [deleteOrgContact, setDeleteOrgContact] = useState(null);

  const organizationAdminColumns = [
    {
      key: 'icon',
      name: null,
      isIconOnly: true,
      minWidth: 32,
      maxWidth: 32
    },
    {
      key: 'name',
      name: translate('Name'),
      fieldName: 'name',
      minWidth: 75,
      maxWidth: getListCoumnWidth(25),
      isResizable: true,
      data: 'string',
      ariaLabel: 'Organization Administrator Name',
      onRender: (item) => (
        <div className="organizationAdminCell">{!item.name.trim() ? translate('NotAvailable') : item.name}</div>
      )
    },
    {
      key: 'contact',
      name: translate('Contact'),
      fieldName: 'contact',
      minWidth: 150,
      maxWidth: getListCoumnWidth(25),
      isResizable: true,
      data: 'string',
      ariaLabel: `Organization Administrator Contact`
    },
    {
      key: 'organizations',
      name: translate('Organizations'),
      fieldName: 'organizations',
      minWidth: 200,
      maxWidth: getListCoumnWidth(23),
      isResizable: true,
      data: 'string',
      ariaLabel: 'Organizations',
      onRender: (item) => {
        const organizationNames = item.organizations.map(d => d.name);
        return (
          <div>{organizationNames.join(', ')}</div>
        )
      }
    },
    {
      key: 'actions',
      name: null,
      fieldName: 'actions',
      minWidth: 150,
      maxWidth: 150,
      isResizable: true,
      ariaLabel: 'Actions for Organization',
      onRender: (item) => {
        const disableDeleteIcon = item.contact === currentUserContact;
        return (
        <div className="organizationAdminActions">
          <IconButton
            iconProps={{ iconName: 'Edit' }}
            title={translate('EditOrganizationAdmin')}
            ariaLabel="Edit Organization Administrator"
            onClick={() => {
              dispatch({ type: 'SET_CURR_ORG_ADMIN', payload: item })
              dispatch({ type: 'OPEN_ORG_ADMIN_MODAL', payload: true })
            }}
          />
          {SuperAdministrator === 'True' && <IconButton
            className='org-admin-delete-btn'
            data-automation-id = 'org-admin-delete-btn'
            iconProps={{ iconName: 'Delete' }}
            title={disableDeleteIcon ? translate("SelfAdminRemoveInfo") : translate('DeleteOrganizationAdmin')}
            ariaLabel="Delete Organization Administrator"
            onClick={() => setDeleteOrgContact(item.contact)}
            disabled={disableDeleteIcon}
          />}
        </div>
      )}
    }
  ]

  const commandBarControls = [
    {
      key: "addOrganizationAdmin",
      name: translate('AddAdmin'),
      iconProps: {
        iconName: "AddFriend"
      },
      disabled: state.organizations.length === 0,
      title: translate('AddAdmin'),
      onClick: () => dispatch({ type: 'OPEN_ORG_ADMIN_MODAL', payload: false }),
      'data-automation-id' : 'add-org-admin'
    },
  ];

  useEffect(() => {
    const fetchOrganizationsAndAdminsAsync = async () => {
      dispatch({ type: 'IS_ORG_LOADING ' });
      await Promise.all([
        fetchOrganizationsForAdmin().then((res) =>
          dispatch({ type: "SET_ORGS", payload: res })
        ),
        fetchOrganizationAdmins(dispatch),
      ]);
      dispatch({ type: 'IS_ORG_LOADED ' });
    }

    fetchOrganizationsAndAdminsAsync();
  }, []);

  const dismissOrgAdminDelete = () => {
    setDeleteOrgContact(null);
  }

  const confirmOrgAdminDelete = () => {
    deleteOrganizationAdmin(deleteOrgContact, dispatch, translate);
    dismissOrgAdminDelete();
  }

  return (
    <div className="main-wrapper bg-white">
      <div className="main-top-head-sticky">
        <div className="head-title-top ms-fontColor-white" style={{ background: styles.background }}>
          <div className="captionTitle">
            <h4 className="ms-fontSize-xl ms-fontWeight-regular text-trucate">{translate('OrganizationAdministrators')}</h4>
          </div>
        </div>
        <CommandBar
          styles={{ root: { borderBottom: '2px solid #f3f2f2' } }}
          isSearchBoxVisible={false}
          items={commandBarControls}
        />
      </div>
      <div id="organization-admin-list" className="main-body-content pad-ver-10">
        {!state.isLoading && state.organizationAdmins.length === 0 &&
          <EmptyStateNote
            infoText={state.organizations.length === 0 ? translate('EmptyOrganizationInfo') : translate('EmptyOrganizationAdminInfo')}
            translate={translate}
          />
        }
        {state.organizationAdmins.length > 0 &&
          <ShimmeredDetailsList
            items={state.organizationAdmins}
            columns={organizationAdminColumns}
            layoutMode={DetailsListLayoutMode.justified}
            selectionMode={SelectionMode.none}
            enableShimmer={state.isLoading}
            shimmerLines={5}
            className="org-admin-list"
          />
        }
        <OrganizationAdminModal />
        {!!deleteOrgContact && (
          <ConfirmDialog
            confirmDialogProp={!deleteOrgContact}
            title={translate('AdminConformation')}
            dismissDialog={() => dismissOrgAdminDelete()}
            saveDialog={() => confirmOrgAdminDelete()}
          />
        )}
      </div>
    </div>
  );
}

export default withLocalize(OrganizationAdmin);
