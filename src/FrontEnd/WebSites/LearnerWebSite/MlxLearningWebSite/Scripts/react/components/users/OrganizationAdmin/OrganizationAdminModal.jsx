import React, { useContext, useState, useEffect } from 'react';
import { Translate } from 'react-localize-redux';
import { Label } from '@fluentui/react/lib/Label';
import { DefaultButton, PrimaryButton } from '@fluentui/react/lib/Button';
import { Dialog, DialogFooter } from '@fluentui/react/lib/Dialog';
import { TagPicker, TagItemSuggestion } from '@fluentui/react/lib/Pickers'
import { IdentityInput } from '../../utilities/IdentityInput';
import { OrganizationContext } from '../../store/organizationStore/OrganizationState';
import { addOrganizationAdmin, updateOrganizationAdmin } from '../../utilities/OrganizationAdminHelper';
import { AuthenticationIdentityType_Phone } from '../../utilities/constants';
import { contactString, adminContactErrorMessage } from '../../utilities/commonhelper.jsx';
import { TextField } from '@fluentui/react/lib/TextField';

const organizationLabelStyles = {
  root: {
    paddingTop: 16
  }
}
const contactLabelStyles = {
  root: {
    paddingBottom: 10
  }
}

const OrganizationAdminModal = () => {
  const [state, dispatch] = useContext(OrganizationContext);
  const [contact, setContact] = useState(state.currentAdminContact);
  const [organizations, setOrganizations] = useState(state.currentAdminOrganizations)

  const organizationItems = state.organizations.map(d => ({ key: d.id, name: d.name }));

  useEffect(() => {
    setContact(state.currentAdminContact);
    setOrganizations(state.currentAdminOrganizations);
  }, [state.currentAdminContact, state.currentAdminOrganizations]);

  const getOrganizations = (filter, selectedItems) => {
    let items = organizationItems;
    if (organizations && organizations.length > 0) {
      organizations.forEach(d => {
        let index = items.findIndex(i => i.key === d.key);
        if (index > -1) {
          items.splice(index, 1);
        }
      });
    }
    return items;
  };

  return (
    <Translate>
      {({ translate }) => (
        <Dialog
          maxWidth={450}
          minWidth={450}
          hidden={!state.isOrganizationAdminModalOpen}
          onDismiss={() => dispatch({ type: 'CLOSE_ORG_ADMIN_MODAL' })}
          dialogContentProps={{ title: state.isOrganizationAdminEditMode ? translate('EditOrganizationAdmin') : translate('AddOrganizationAdmin') }}
          modalProps={{ isBlocking: true, containerClassName: 'ms-override-dialog' }}
        >
          {window.idpType == AuthenticationIdentityType_Phone &&
            <Label styles={contactLabelStyles}>{`${translate('Organization')} ${translate('Admin')} ${contactString(translate)}`}</Label>
          }
          {!state.isOrganizationAdminEditMode ?
            (
              <IdentityInput
                label={`${translate('Organization')} ${translate('Admin')} ${contactString(translate)}`}
                contact={contact}
                updateTextField={(value) => setContact(value)}
                required
                errorMessage={(value) => adminContactErrorMessage(value, window.idpType, translate)}
              />
            ) : (
              <TextField
                ariaLabel='Phone Number'
                disabled
                value={contact}
              />
            )
          }
          <Label styles={organizationLabelStyles} required>{translate('Organization')}</Label>
          <TagPicker
            onResolveSuggestions={getOrganizations}
            onEmptyResolveSuggestions={getOrganizations}
            onEmptyInputFocus={getOrganizations}
            selectedItems={organizations}
            onChange={(item) => setOrganizations([...item])}
            aria-label='Organization List'
            inputProps={{ 
              'data-automation-id' : 'add-org-admin-organization'
            }}
            ariaLabel={translate('OrganizationList')}
            onRenderSuggestionsItem ={(props)=> (
              <TagItemSuggestion>
                <span data-automation-id={`org-admin-organization-${props.key}`}> {props.name}</span>
              </TagItemSuggestion>
            )}
            required
          />
          <DialogFooter>
            <DefaultButton onClick={() => dispatch({ type: 'CLOSE_ORG_ADMIN_MODAL' })} text={translate('CancelSmall')} />
            <PrimaryButton
              disabled={!(contact && contact.trim()) || organizations.length === 0}
              className="ms-button-yellow"
              data-automation-id = {(state.isOrganizationAdminEditMode)? "org-admin-update-btn" :"org-admin-create-btn"}
              onClick={() => {
                state.isOrganizationAdminEditMode ?
                  updateOrganizationAdmin(contact.trim(), organizations, dispatch, translate)
                  : addOrganizationAdmin(contact.trim(), organizations, dispatch, translate)
              }}
              text={state.isOrganizationAdminEditMode ? translate('Update') : translate('Create')}
            />
          </DialogFooter>
        </Dialog>
      )}
    </Translate>    
  )
}

export default OrganizationAdminModal;
