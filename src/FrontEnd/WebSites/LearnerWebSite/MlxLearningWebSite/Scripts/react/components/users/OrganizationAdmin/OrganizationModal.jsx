import React, { useContext, useState, useEffect } from 'react'
import { Translate } from 'react-localize-redux';
import { Dialog, DialogFooter } from '@fluentui/react/lib/Dialog';
import { TextField } from '@fluentui/react/lib/TextField';
import { DefaultButton, PrimaryButton } from '@fluentui/react/lib/Button';
import { addOrganization, updateOrganization, validateTenant } from '../../utilities/OrganizationAdminHelper';
import { OrganizationContext } from '../../store/organizationStore/OrganizationState';
import { getTextFieldErrorMessage } from '../../utilities/commonhelper';
import * as constants from './../../utilities/constants.jsx';

const OrganizationModal = () => {
  const [state, dispatch] = useContext(OrganizationContext);
  const [organization, setOrganization] = useState(state.selectedOrganization);
  const isMsTeams = (window.deploymentType === constants.MicrosoftTeams);

  useEffect(() => {
    setOrganization(state.selectedOrganization);
  }, [state.selectedOrganization]);

  const { name, description, id, tenantId } = organization;

  return (
    <Translate>
      {({ translate }) => (
        <Dialog
          maxWidth={450}
          minWidth={450}
          hidden={!state.isOrganizationModalOpen}
          onDismiss={() => dispatch({ type: "CLOSE_ORG_MODAL" })}
          dialogContentProps={{ title: state.isOrganizationEditMode ? translate('EditOrganization') : translate('NewOrganization') }}
          modalProps={{ isBlocking: true, containerClassName: 'ms-override-dialog' }}
        >
          <TextField
            required
            validateOnFocusOut
            validateOnFocusIn
            validateOnLoad={false}
            className="label-text-field"
            value={name}
            data-automation-id = 'org-name-input'
            onChange={(e, value) => setOrganization(prevOrganization => { return { ...prevOrganization, name: value } })}
            label={translate('OrganizationName')}
            ariaLabel='Organization Name'
            onGetErrorMessage={(value) => getTextFieldErrorMessage(value, translate('EnterValidOrgName'))}
          />
          <TextField
            className="label-text-field"
            multiline
            rows={4}
            resizable={false}
            value={description}
            data-automation-id = 'org-description-input'
            label={translate('OrganizationDescription')}
            ariaLabel='Organization Description'
            onChange={(e, value) => setOrganization(prevOrganization => { return { ...prevOrganization, description: value } })}
          />
          {!isMsTeams ? undefined : [
            <TextField
              className="label-text-field"
              validateOnLoad={false}
              value={tenantId}
              label={translate('TenantId')}
              ariaLabel='Tenant Id'
              disabled={state.isOrganizationEditMode}
              onChange={(e, value) => setOrganization(prevOrganization => { return { ...prevOrganization, tenantId: value } })}
            />,
            <DefaultButton onClick={() => validateTenant( tenantId , dispatch, translate)} text={translate('ValidateTenantId')} />
          ]}
          <DialogFooter>
            <DefaultButton data-automation-id = 'save-org-cancel-btn' onClick={() => dispatch({ type: "CLOSE_ORG_MODAL" })} text={translate('CancelSmall')} />
            <PrimaryButton
              disabled={name.trim() === ""}
              className="ms-button-yellow"
              onClick={() => {
                state.isOrganizationEditMode ?
                  updateOrganization({ id, name: name.trim(), description, tenantId }, dispatch, translate)
                  : addOrganization({ name: name.trim(), description, tenantId }, dispatch, translate)
              }}
              data-automation-id = 'save-org-action-btn'
              text={state.isOrganizationEditMode ? translate('Update') : translate('Create')}
            />
          </DialogFooter>
        </Dialog>
      )}
    </Translate>
  );
}

export default OrganizationModal;
