import React, { Component } from 'react';
import { Panel, PanelType } from 'office-ui-fabric-react/lib/Panel';
import { Pivot, PivotItem } from '@fluentui/react/lib/Pivot';
import CalloutCommandBar from './calloutCommandBar.jsx';
import { DetailsList, DetailsListLayoutMode, SelectionMode } from 'office-ui-fabric-react/lib/DetailsList';
import { SearchBox } from 'office-ui-fabric-react/lib/SearchBox';
import { Spinner, SpinnerSize } from '@fluentui/react/lib/Spinner';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';

const gridCellStyles = {
  root: {
    selectors: {
      '.ms-DetailsRow-cell': {
        color: '#000000',
      }
    }
  }
}

const pivotStyles = {
  root: {
      borderBottom: '1px solid #ECECEC',
      margin: '0px 25px'
  }
};

const {
  IsProfileFieldsMaskEnabled,
} = window;

class ContentUsersPanel extends Component {
  constructor(props) {
    super(props);
    this.onScrollListener = this.onScrollListener.bind(this);
    this.state = {
      showCommandBar: true,
      showSearchValidationError:false
    };
    this.onPivotItemChanged = this.onPivotItemChanged.bind(this);
    this.searchedInput = '';
  }

  onScrollListener(e) {
    const bottom = e.target.scrollHeight - e.target.scrollTop === e.target.clientHeight;
    if (bottom && this.props.nextPageLink !== null) {
      this.props.scrollBottomCall();
    }
  }

  onPivotItemChanged(item){
    this.setState({ showCommandBar: item.props.itemKey === "Users"});
  }

   handleManageUserSearch = (searchedString) => {
    trackEvent({
      name: IEventNames.userSearchChange,
      pageName: IEventPages.content,
      eventType: IEventTypes.search,
      metadata: { searchValue: searchedString, 'component': 'content-user-panel' }
    });
    this.searchedInput = searchedString;
    if(searchedString.length<=2)
    this.setState({showSearchValidationError:true})

    else{
      this.props.onSearch(searchedString);
      this.setState({showSearchValidationError:false})

    }
  }

  render() {
    const { items, columns, name, open, onDismiss, onRenderHeader, onRenderFooterContent, adminData, userData, downloadUsers, showDownload, showBulkUpload, saveUserData, isAutoEnrolled, adminContactErrorMessage, FirstNameErrorMessage, LastNameErrorMessage, noUserText, isDownloadDisabled, searchValue, isSearchLoading, translate, groupData, groupDataColumns, noGroupDataText, count } = this.props;
    const { showCommandBar,showSearchValidationError } = this.state;
    return (
      <Panel
        className="custom-panel scrollId"
        closeButtonAriaLabel="Close panel"
        isFooterAtBottom={true}
        isLightDismiss={true}
        onRenderHeader={onRenderHeader}
        onRenderFooterContent={onRenderFooterContent}
        isOpen={open}
        onDismiss={onDismiss}
        type={PanelType.medium}>
        {showCommandBar && (
          <CalloutCommandBar
            firstTab={false}
            secondTab={true}
            adminData={adminData}
            userData={userData}
            downloadUsers={downloadUsers}
            showDownload={showDownload}
            showBulkUpload={showBulkUpload}
            saveUserData={saveUserData}
            isAutoEnrolled={isAutoEnrolled}
            adminContactErrorMessage={adminContactErrorMessage}
            FirstNameErrorMessage={FirstNameErrorMessage}
            LastNameErrorMessage={LastNameErrorMessage}
            isDownloadDisabled={isDownloadDisabled}
            translate={translate}
            currentCourse={this.props?.currentCourse}
          />
        )}
        <Pivot styles={pivotStyles} onLinkClick={this.onPivotItemChanged}>
          <PivotItem itemKey="Users" headerText={name} itemCount={count}>
            <div className="admin-panel-content-body" onScroll={this.onScrollListener}>
              {!IsProfileFieldsMaskEnabled && <div className="searchBox">
                <SearchBox
                  placeholder="Search"
                  onSearch={newValue => this.handleManageUserSearch(newValue)}
                  onChange={(ev, newValue) => this.props.onchangeSearch(newValue)}
                  ariaLabel="course user search"
                  aria-controls="course-user-search"
                  value={searchValue}
                />
              </div>}
              {showSearchValidationError && <div className='ms-error-message-text' role='alert' aria-label={this.props.translate('EnterThreeCharacters')}>{this.props.translate('EnterThreeCharacters')}</div>}
            {isSearchLoading ? <Spinner label={translate('Loading')} size={SpinnerSize.large} /> :
              items.length > 0 ?
              <div id="course-user-search">
                {this.searchedInput && !showSearchValidationError && <div className='ms-success-message-text' aria-label={`Found ${items.length} user matching search term`} role='alert'>{translate('SearchResultText', { 0: items.length })}</div>}
                <DetailsList
                  styles={gridCellStyles}
                  setKey='set' items={items}
                  columns={columns}
                  layoutMode={DetailsListLayoutMode.justified}
                  selectionMode={SelectionMode.none}
                  ariaLabelForGrid="manage-users-grid"
                  ariaLabelForSelectionColumn="Toggle selection"
                  ariaLabelForSelectAllCheckbox="Toggle selection for all items"
                  checkButtonAriaLabel="Row checkbox"
                /></div> : !showSearchValidationError && <div role='alert' aria-label="No Course Users available">{noUserText}</div>}
            </div>
          </PivotItem>
          {groupData && (
            <PivotItem itemKey="Groups" headerText={translate("GroupsText")} itemCount={groupData.length}>
              <div className="admin-panel-content-body">
                {groupData.length > 0 ? (
                  <DetailsList
                    styles={gridCellStyles}
                    items={groupData}
                    columns={groupDataColumns}
                    layoutMode={DetailsListLayoutMode.justified}
                    selectionMode={SelectionMode.none}
                    ariaLabelForGrid="course-groups-grid"
                  />
                ) : <span>
                      {noGroupDataText}
                    </span>}
              </div>
            </PivotItem>
          )}
        </Pivot>
      </Panel>
    )
  }
}

export default ContentUsersPanel;
