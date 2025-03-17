import React from 'react';
import { Panel, PanelType } from 'office-ui-fabric-react/lib/Panel';
import { TagPicker } from 'office-ui-fabric-react/lib/components/pickers/TagPicker/TagPicker';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import { PrimaryButton, DefaultButton } from 'office-ui-fabric-react/lib/Button';
import {formatElapsedTime} from '../utilities/commonhelper.jsx';
import {sanitizeHTML} from './../utilities/HtmlHelper.jsx';
import { ButtonAsLinkStyles } from '../utilities/styles';
import { Label } from '@fluentui/react';

const SendAnnouncement = (props) => {
    
    const {isOpen, onDismiss, pickerItems, panelHeader, SendClick, ShowMoreClick, pastAnnouncements, translate } = props;
    let PickerDataItems = pickerItems;
    
    const _onFilterChanged = (filterText,tagList) => {
        return [];
        //return filterText ? pickerItems.filter(tag => tag.name.toLowerCase().indexOf(filterText.toLowerCase()) === 0).filter(tag => !_listContainsDocument(tag, tagList)) : [];
    };

    const _getTextFromItem = (item) => {
        return item.name;
    };

    const _onInputChange = () => {
        return "";
    };
    
    const _onChange = (items) => {
        PickerDataItems = items;
    }

    const _listContainsDocument = (tag, tagList) => {
        if (!tagList || !tagList.length || tagList.length === 0) {
          return false;
        }
        return tagList.filter(compareTag => compareTag.key === tag.key).length > 0;      
    };

    const userName = (announcement) => {
        var object = JSON.parse(announcement);
        return ((object.adminDetails && object.adminDetails.adminFirstName)? object.adminDetails.adminFirstName : "Admin") + " " + ((object.adminDetails && object.adminDetails.adminLastName)? object.adminDetails.adminLastName : "User");
    }
   
    return (
        <Panel 
            className="custom-panel"  
            isFooterAtBottom={ true } 
            isLightDismiss={ true }
            onRenderHeader={ panelHeader } 
            onRenderFooterContent={ false } 
            isOpen={ isOpen } 
            onDismiss={ onDismiss } 
            closeButtonAriaLabel="Close panel"
            type={ PanelType.medium }>
            <div className="admin-panel-content-body">    
            <Label htmlFor="send-notification-group-picker">{translate('To')}</Label>             
                <TagPicker
                    onResolveSuggestions={_onFilterChanged}
                    getTextFromItem={_getTextFromItem}
                    onInputChange = {_onInputChange}
                    removeButtonAriaLabel = "Close"
                    defaultSelectedItems={pickerItems}
                    itemLimit = {pickerItems.length}
                    onChange = {_onChange}
                    pickerSuggestionsProps={{
                        suggestionsHeaderText: translate('SuggestedTags'),
                        noResultsFoundText: translate('NoUsersFound')
                    }}
                    inputProps={{ 'aria-label': 'To' }} />
                <TextField data-automation-id={'send-announcement-msg-box'} label={translate('Message')} id="txtnotification"  multiline rows={4}  />
                <label id="lblerrortext" aria-live="polite" className="ms-fontColor-red" aria-label="Senders list and Message fields are should not be empty"></label> 
                <div className="ms-textAlignRight btn-spacing btn-custom-bgcolor">
                    <DefaultButton onClick={ onDismiss }>{translate('CancelSmall')}</DefaultButton>
                    <PrimaryButton data-automation-id="announcement-dialog-send-btn" className="ms-button-yellow" onClick={ () => SendClick(PickerDataItems)}>{translate('Send')}</PrimaryButton>                
                </div>
                <div>
                    {pastAnnouncements && pastAnnouncements.Notifications &&
                    <div className="panel-btm-box">
                        <h5 className="ms-fontSize-sPlus ms-fontWeight-semibold ms-fontColor-neutralPrimary">{translate('Pastannouncements')}</h5>
                        {pastAnnouncements.Notifications.map((announcement, index) => (
                            <div className="col-box" key={index}>
                            <span className="ms-fontColor-neutralPrimary ms-fontSize-mi ms-fontWeight-semibold">{userName(announcement.DetailsJSON) }</span>
                            <p className="ms-fontSize-xs ms-fontWeight-semilight ms-fontColor-neutralSecondary" dangerouslySetInnerHTML={{__html: sanitizeHTML(announcement.Message)}}></p>
                            <span className="ms-fontSize-mi ms-fontWeight-semilight ms-fontColor-neutralSecondary">{formatElapsedTime(announcement.CreateDateTime)}</span>
                            </div>
                        ))
                        }
                        {pastAnnouncements.NextPageEntity && pastAnnouncements.NextPageEntity!='' && pastAnnouncements.NextPageEntity.NextPageLink &&
                            <DefaultButton onClick={() => ShowMoreClick(pastAnnouncements.NextPageEntity.NextPageLink)} styles={ButtonAsLinkStyles}>
                                {translate('ShowMore')}
                            </DefaultButton>
                        }
                    </div>
                    }
                </div>
            </div> 
        </Panel>
    );
}
export default SendAnnouncement;