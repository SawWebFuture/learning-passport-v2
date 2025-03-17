import React from 'react';
import { DetailsList, DetailsListLayoutMode } from 'office-ui-fabric-react/lib/DetailsList';
import { TooltipHost } from 'office-ui-fabric-react/lib/Tooltip';
import { PrimaryButton } from 'office-ui-fabric-react';
import * as constants from './../utilities/constants.jsx'; 
import {sanitizeHTML} from './../utilities/HtmlHelper.jsx';

const { CoursesMap, deploymentType } = window;
const isMsTeams = (deploymentType === constants.MicrosoftTeams);
class DetailslistComponent extends React.Component {

    constructor() {
        super();
        this._RenderUserDetails = this._RenderUserDetails.bind(this);
    }
    
    componentWillReceiveProps(newProps) {
        if (newProps.rowItems !== this.props.rowItems) {
            this.props.selection.setItems(newProps.rowItems, true);
        }
    }

    _onRenderRow = (props, defaultRender) => {
        return (
          <div
            onMouseEnter={() => {
              if (
                this.props.onHoverStart != null &&
                this.props.onHoverStart != undefined
              )
                this.props.onHoverStart(props.item.Id);
            }}
            onMouseLeave={() => {
              if (
                this.props.onHoverEnd != null &&
                this.props.onHoverEnd != undefined
              )
                this.props.onHoverEnd();
            }}
          >
            {defaultRender(props)}
          </div>
        );
      };
    
   
    render(){
        return (
            <div className="ms-clearfix">
                {/* { rowItems.length != 0 && <span className="pull-right">
                    <a href="javascript:void(0);" onClick={downloadUsers}  className="ms-fontColor-black ms-fontColor-black--hover">
                        <Icon iconName="Download" className='ms-IconExample ms-fontSize-xl' title="Download" /> 
                    </a>
                </span> }
                <h4 className="ms-fontSize-l ms-fontWeight-regular text-ftcolor-regular">{this.props.translate('Users')} ({rowItems.length})</h4> */}
                {this._RenderUserDetails()}
            </div>
        )
    }

    _RenderUserDetails() {
        const {rowItems, columns, selection, downloadUsers, Key, translate} = this.props;
        return rowItems.length > 0 ? (
          <div className="ms-border-rect">
            <DetailsList
              styles={{
                root: {
                  selectors: {
                    ".ms-DetailsRow-cell": {
                      color: "#000000",
                    },
                  },
                },
              }}
              className="ms-custom-detailslist"
              setKey={Key}
              items={rowItems}
              columns={columns}
              layoutMode={DetailsListLayoutMode.justified}
              selectionPreservedOnEmptyClick={true}
              selection={selection}
              ariaLabelForSelectionColumn="Toggle selection"
              ariaLabelForSelectAllCheckbox="Toggle selection for all items"
              checkButtonAriaLabel="Row checkbox"
              ariaLabelForGrid="user-list-componenet"
              onRenderDetailsHeader={this.onRenderDetailsHeader.bind(this)}
              onRenderRow={(props, defaultRender) => this._onRenderRow(props, defaultRender)
              }
            />
          </div>
        ) : !isMsTeams ? (
          <div className="ms-textAlignCenter empty-state">
            <img src="/Content/images/no_module.png" alt={translate('NoUsersInGroups', { 0: translate(CoursesMap) })} />
            <p>{translate('NoUsersInGroups', { 0: translate(CoursesMap) })}</p>
          </div>
        ) : (
          <div className="ms-textAlignCenter empty-state">
            <img src="/Content/images/no_module.png" alt={translate('NoUsersInMsTeamsGroups', { 0: translate(CoursesMap) })} />
            <p>{translate('NoUsersInMsTeamsGroups', { 0: translate(CoursesMap) })}</p>
            <PrimaryButton
              disabled={this.props.syncingGroupsForAdmin}
              styles={{
                root: {
                  backgroundColor: "rgb(82, 25, 124)",
                },
              }}
              text="Enable"
              onClick={() => this.props.syncUsers()}
            />
          </div>
        );
    }

    onRenderDetailsHeader(detailsHeaderProps, defaultRender) {
        var mergeProps = $.extend(detailsHeaderProps, {
            onRenderColumnHeaderTooltip: (tooltipHostProps) => (
                <TooltipHost {...tooltipHostProps} content="" tooltipProps={{
                    onRenderContent: () => {
                      return <div>{tooltipHostProps.content == "" || tooltipHostProps.content == null ? null : <div dangerouslySetInnerHTML={{__html: sanitizeHTML(tooltipHostProps.content)}} className="ms-custom-tooltips"></div>}</div>;
                    }
                  }} />
            )
        });
        return (
            <div>
                {defaultRender(mergeProps)}
            </div>
        )
    }
}
export default DetailslistComponent;