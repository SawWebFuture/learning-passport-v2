import React from 'react';
import { DetailsList, DetailsListLayoutMode } from 'office-ui-fabric-react/lib/DetailsList';

class DetailsView extends React.Component {
    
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
        const {rowItems, columns, selection, Key, selectionMode, emptyListTitle} = this.props;
        let userDetailsList = null;
        if(rowItems.length > 0){
            userDetailsList =  <div className="ms-border-rect">
                <DetailsList
                    className="ms-custom-detailslist"
                    setKey={ Key }
                    items={ rowItems }
                    columns={ columns }
                    layoutMode={ DetailsListLayoutMode.justified }
                    selectionPreservedOnEmptyClick={true}
                    selection={selection}
                    selectionMode={selectionMode}
                    ariaLabelForSelectionColumn="Toggle selection"
                    ariaLabelForSelectAllCheckbox="Toggle selection for all items"
                    checkButtonAriaLabel="Row checkbox"
                    ariaLabelForGrid="user-list"
                    onRenderRow={(props, defaultRender) => this._onRenderRow(props, defaultRender)}
                    styles={{
                      headerWrapper: {
                        '.ms-DetailsHeader-cellIsCheck': {
                          visibility: 'hidden',
                          pointerEvents: 'none'
                        }
                      }
                    }}
            /></div>;
        } else {
            userDetailsList = <p className="ms-textAlignCenter">{emptyListTitle}</p>
        }
        return (
            <div className="ms-clearfix">
                {userDetailsList}
            </div>
        )
    }    
}
export default DetailsView;