import React from 'react';
import DOMPurify from 'dompurify';
import { withLocalize } from 'react-localize-redux';
import { DetailsList, ConstrainMode, SelectionMode, DetailsRow } from 'office-ui-fabric-react/lib/DetailsList';
import { ScrollablePane } from 'office-ui-fabric-react/lib/ScrollablePane';
import { Sticky, StickyPositionType } from 'office-ui-fabric-react/lib/Sticky';
import DetailsGridHeader from './DetailsGridHeader.jsx';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/Tooltip';
import { getNewSortedGridData } from './../utilities/analyticshelper.jsx';
import { MsLearnContentId } from '../utilities/constants';
import { getMslearnTooltip } from '../utilities/commonhelper';

const maxTableHeight = 330;
const columnHeaderHeight = 61;
const rowHeight = 45;

class ScrollableDetailsGrid extends React.Component {
  constructor(props) {
    super(props);
  }

  _onColumnClick = (e, column) => {
    const { columns, items } = this.state;
    var { newColumns, newItems } = getNewSortedGridData(columns, column, items);
    this.setState({
      columns: newColumns,
      items: newItems
    });
  };

  _onRenderDetailsHeader = (props, defaultRender) => {
    return (<Sticky stickyPosition={StickyPositionType.Header} isScrollSynced={true}>
      {defaultRender({
        ...props,
        onRenderColumnHeaderTooltip: (tooltipHostProps) => {
          return (<TooltipHost {...
            {
              ...tooltipHostProps,
              content: <span dangerouslySetInnerHTML={{ __html: DOMPurify.sanitize(tooltipHostProps.content) }}></span>
            }
          } />
          );
        }
      })}
    </Sticky>)
  }

  _renderRow = (props) => {
    const { rowsClickable, enableRowTooltip, rowTooltip='' } = this.props;
    const isRowEnabled = props.item.ImportContentType != MsLearnContentId;
    const row = <DetailsRow
      {...props}
      className={(rowsClickable && isRowEnabled) ? "" : "nonClickable"}
      onFocus={(e) => e.stopPropagation()}
      onClick={() => isRowEnabled && this.props.onActiveItemChanged && this.props.onActiveItemChanged(props.item, props.itemIndex)}
      onKeyDown={(e) => isRowEnabled && e.keyCode === 13 && this.props.onActiveItemChanged && this.props.onActiveItemChanged(props.item, props.itemIndex)}
    />;
    return enableRowTooltip ? <TooltipHost
      content={isRowEnabled ? rowTooltip : getMslearnTooltip(this.props.translate)}
      directionalHint={DirectionalHint.topCenter}
      calloutProps={{ gapSpace: 0 }}
    >
      {row}
    </TooltipHost> : row;
  }

  render() {
    let { title, count, downloadUrl, onActiveItemChanged, ariaLabelForGrid, isHeaderInfoIcon } = this.props;
    title = DOMPurify.sanitize(title);
    count = DOMPurify.sanitize(count);
    downloadUrl = DOMPurify.sanitize(downloadUrl);
    
    const { items } = this.props; 
    let columns = this.props.columns.map(col => { return { ...col, onColumnClick: this._onColumnClick } });
    const totalRowHeight = columnHeaderHeight + items.length * rowHeight;
    const height = totalRowHeight < maxTableHeight ? totalRowHeight : maxTableHeight;
    return (
      <React.Fragment>
        <DetailsGridHeader title={title} count={count} downloadUrl={downloadUrl} isHeaderInfoIcon={isHeaderInfoIcon}/>
        <div className="scrollable-table-container" style={{ height }}>
          <ScrollablePane>
            <DetailsList
              className="ms-custom-detailslist"
              items={items}
              selectionMode={SelectionMode.none}
              onActiveItemChanged={onActiveItemChanged}
              columns={columns}
              setKey="set"
              constrainMode={ConstrainMode.unconstrained}
              onRenderDetailsHeader={this._onRenderDetailsHeader}
              ariaLabelForGrid={ariaLabelForGrid}
              onRenderRow={this._renderRow}
            />
          </ScrollablePane>
        </div>
      </React.Fragment>)
  }
}
export default withLocalize(ScrollableDetailsGrid);