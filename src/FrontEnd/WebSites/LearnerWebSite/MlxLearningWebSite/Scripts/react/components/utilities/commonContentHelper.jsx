import React from 'react';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { Icon } from '@fluentui/react/lib/Icon';
import { uploadToBlobUrl } from "./ApiPathConstants.jsx";
import Alert from 'react-s-alert';

const {
    CollegeMap,
    CourseMap,
    SuperAdministrator,
    LearningPathAdministrator,
    Administrator,
    currentUserContact
} = window;
const moreIconStyle = {
    root: {
        float: 'right',
        marginRight: '5px'
    },
    icon: { 
        color: 'rgb(51, 51, 51)'
    }
};

export function uploadFile(fileRef, auxType, entityType) {
    let fd = new FormData();
    fd.append("file", fileRef);
    fd.append("courseId", ""); // send blank, so server will use some defaults
    fd.append("entityType", entityType);
    fd.append("uploadType", auxType);
    let xhr = new XMLHttpRequest();
    xhr.open("POST", uploadToBlobUrl, false);
    xhr.setRequestHeader(window.AntiforgeryHeaderName, window.Antiforgerytoken);
    xhr.send(fd);
    return JSON.parse(xhr.responseText).Url;
}

export function getIconUrl(self, entityType) {
    const { translate } = self.props;
    let fileRef = self.refs.imagefile.state.selectedImage;
    let url = "";
    if (fileRef) {
        url = uploadFile(fileRef, "image", entityType);
        if (url == "")
        {
            Alert.error(translate('ErrorUploadImage'));
            return;
        }
        else
        {
            return url;
        }
    }
    else{
        return "";
    }
}

export function parenticonbutton(props, item, isLearningPath) {
    const { translate } = props;
    const editItemText = isLearningPath ? translate('EditLearningPath') : translate('EditCategoryDetails', { 0: translate(CollegeMap) });
    const deleteItemText = isLearningPath ? translate('DeleteLearningPath') : translate('DeleteCategory', { 0: translate(CollegeMap) });
    const hasAccess = item.HasEditAccess;
    let menuItems = [
        ...(hasAccess ? [{
            key: 'newcourse',
            iconProps: {
                iconName: 'Add'
            },
            name: translate('NewCourse', { 0: translate(CourseMap) }),
            onClick: (e) => props.childDialog(e, item),
            "data-automation-id": "new-course-menu-item"
        },
        {
            key: 'bulk',
            iconProps: {
                iconName: 'CloudUpload'
            },
            name: translate('BulkUploadName', { 0: translate('Courses') }),
            onClick: () => props.BulkUploadCourses(item.Id),
            "data-automation-id": "bulk-upload-menu-item"
        },
        {
            key: 'manage',
            iconProps: {
                iconName: 'Badge',
            },
            name: translate('ManageAdmin'),
            onClick: (e) => isLearningPath ? props.manageAdmin(e, item) : props.manageAdmin(e, item, '', 'category'),
            "data-automation-id": "manage-administrators-menu-item"
        }] : []),
        {
            key: 'analytics',
            iconProps: {
                iconName: 'PieSingle'
            },
            name: translate('ViewAnalytics'),
            onClick: () => props.ShowCategoryAnalytics(item.Id, item.Name),
            "data-automation-id": "view-analytics-menu-item"
        },
        ...(hasAccess ? [{
            key: 'edit',
            iconProps: {
                iconName: 'Edit'
            },
            name: editItemText,
            onClick: () => props.EditParentDetails(item),
            "data-automation-id": "edit-category-menu-item"
        }] : []),
        {
            key: 'export',
            iconProps: {
                iconName: 'Download'
            },
            name: translate('DownloadCategoryContent'),
            onClick: () => props.OnExportCategoryClicked(item.Id),
            "data-automation-id": "download-category-menu-item"
        }
    ];

    if ((((SuperAdministrator === 'True' || (Administrator === 'True' && !isLearningPath))) || (LearningPathAdministrator === 'True' && isLearningPath)) && hasAccess) {
        menuItems.push(
            {
                key: 'delete',
                iconProps: {
                    iconName: 'Delete'
                },
                name: deleteItemText,
                onClick: () => props.DeleteParentDetails(item.Id),
                "data-automation-id": "delete-category-menu-item"
            }
        );
    }    

    if(isLearningPath){
        let filteredKeys = ['newcourse', 'bulk', 'analytics', 'export'];
        menuItems = menuItems.filter( word => filteredKeys.indexOf(word.key) == -1);
        menuItems.unshift(
            ...(hasAccess ? [{
                key: 'manageusers',
                iconProps: {
                    iconName: 'Group'
                },
                name: translate('ManageUsers'),
                onClick:  (e) => props.manageUser(e, item),
                "data-automation-id": "manage-users-menu-item"
            }] : []),
        );
    }
    
    return (
        !!menuItems.length && <IconButton
            className="icon-more"
            styles={moreIconStyle}
            iconProps={{ iconName: 'More' }}
            title={translate('More')}
            ariaLabel={translate('More')}
            menuProps={{
                shouldFocusOnMount: true,
                className: "ms-sidebar-callout",
                items: menuItems
            }}
            data-automation-id="more-options-btn"
        />
    );
}

export const fetchInstructorMenuIcon = (props, item) => {
    const { translate } = props;
    const hasAccess = item.HasEditAccess;
    const menuItems = [
        ...(hasAccess ? [{
            key: 'newcourse',
            iconProps: {
                iconName: 'Add'
            },
            name: translate('NewCourse', { 0: translate(CourseMap) }),
            onClick: (e) => props.childDialog(e, item)
        }] : []),
    ];
    
    return (
        !!menuItems.length && <IconButton
            className="icon-more"
            styles={moreIconStyle}
            iconProps={{ iconName: 'More' }}
            title={translate('More')}
            ariaLabel={translate('More')}
            menuProps={{
                shouldFocusOnMount: true,
                className: "ms-sidebar-callout",
                items: menuItems
            }}
        />
    );
}

const isDeleteDisabled = (item, keyName) => {
    const roleName = item.roleName || item.RoleName
    if(item[keyName] === currentUserContact) {
        return {
            disableDeleteIcon :true,
            disabledMsg : "SelfAdminRemoveInfo"
        };
    } else if (roleName === "SuperAdministrator") {
        return {
            disableDeleteIcon :true,
            disabledMsg : "SuperAdminRemoveInfo"
        };
    } else {
        return {
            disableDeleteIcon : false
        };
    }
};

export const getAdminColumns = (context,resource_Contact,resource_Dateadded,resource_RemoveAdmin, keyName = 'contact') => ([           
        {
          key: 'contact',
          name: resource_Contact,
          fieldName: 'contact',
          minWidth: 75,
          maxWidth: 150,
          isResizable: true,
          data: 'number',
          onColumnClick: context._onColumnClick,
          ariaLabel: 'Contact'
        },
        {
            key: 'date',
            name: resource_Dateadded,
            fieldName: 'date',
            minWidth: 50,
            maxWidth: 150,
            isResizable: true,
            data: 'number',
            onColumnClick: context._onColumnClick,
            ariaLabel: 'Date Added'
        },
        {
            key: 'delete',
            name: <span role="button" aria-label="Actions" />,
            fieldName: 'delete',
            minWidth: 50,
            maxWidth: 100,
            isResizable: true,
            onRender: (item) => {
                const { disableDeleteIcon , disabledMsg } = isDeleteDisabled(item, keyName);
                return (<div className="ms-textAlignCenter ms-hover-icon">
                    <IconButton data-automation-id="lp-remove-admin-iconbtn" disabled={disableDeleteIcon} iconProps={{ iconName: 'UserRemove'}} 
                        title={disableDeleteIcon ? context.props.translate(disabledMsg) : resource_RemoveAdmin} 
                        ariaLabel='Action Delete Admin' onClick={() => context.DeleteAdmin(item)} />
                </div>);
            }
        }
    ]);

export const getUserColumns = (context,courseEnrollmentType,resource_Contact,resource_Dateadded,resource_RemoveUser,resource_Name) => ([
        {
          key: 'Name',
          name: resource_Name,
          fieldName: 'name',
          minWidth: 75,
          maxWidth: 150,
          isResizable: true,
          isSorted: true,
          isSortedDescending: false,
          data: 'string',
          onColumnClick: context._onUserColumnClick,
          ariaLabel: 'Name'
        },
        {
          key: 'contact',
          name: resource_Contact,
          fieldName: 'contact',
          minWidth: 75,
          maxWidth: 150,
          isResizable: true,
          data: 'number',
          onColumnClick: context._onUserColumnClick,
          ariaLabel: 'Contact'
        },
        {
            key: 'date',
            name: resource_Dateadded,
            fieldName: 'date',
            minWidth: 50,
            maxWidth: 100,
            isResizable: true,
            data: 'number',
            onColumnClick: context._onUserColumnClick,
            ariaLabel: 'Date Added'
        },
        ...(courseEnrollmentType!==1 ?
        [{
            key: 'delete',
            name: <span />,
            fieldName: 'delete',
            minWidth: 50,
            maxWidth: 100,
            isResizable: true,
            onRender: (item) => {
                return (<div className="ms-textAlignCenter ms-hover-icon">
                    <IconButton data-automation-id="lp-remove-user-iconbtn" iconProps={{ iconName: 'UserRemove'}} title={resource_RemoveUser} ariaLabel="Action Delete User" onClick={ () => context.DeleteUser(item, context) } /> </div>  
                );
            }
        }] : []
        )
    ]);

export const getGroupColumns = (translate, isCourse, onColumnClick) => {
    let groupDataColumns = [];
    let groupName = {
        key: 'GroupName',
        name: translate('GroupName'),
        fieldName: 'GroupName',
        minWidth: 350,
        maxWidth: 400,
        isResizable: true,
        isSorted: false,
        isSortedDescending: false,
        data: 'string',
        ariaLabel: 'Group Name',
        onColumnClick: onColumnClick,
        onRender: (item) => {
            return (
                <div className="modal-group-item" key={item.GroupId}>
                    <span className="span-icon">{item.Rules && <Icon iconName="LightningBolt" />}</span>
                    <span className="content paddingLeft-10">{item.GroupName}</span>
                </div>
            );
        },
    }

    groupDataColumns = [groupName];

    if (isCourse) {
        const priorityColumn = {
            key: 'Priority',
            name: translate('Priority'),
            fieldName: 'Priority',
            minWidth: 50,
            maxWidth: 75,
            isResizable: true,
            isSorted: false,
            isSortedDescending: false,
            data: 'number',
            ariaLabel: 'Priority',
            onColumnClick: onColumnClick,
            onRender: (item) => {
                return <span className="font-size-16">{translate(item.Priority)}</span>
            },
        }
        groupDataColumns = [...groupDataColumns, priorityColumn];
    }

    return groupDataColumns;
}