import React from 'react';
import DOMPurify from 'dompurify';
import * as d3 from 'd3';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react/lib/Spinner';
import { getFormattedResource } from './../utilities/commonhelper.jsx';

const getGraphWidth = () => {
  const screenWidth = window.innerWidth;
  switch(true) {
    case screenWidth > 1920 : return (screenWidth - 380);
    case screenWidth >= 1500 : return (screenWidth - 270);
    case screenWidth >= 1366 : return 1140;
    case screenWidth >= 1280: return 1000;
    default: return 700;
  }
}

const fullWidth = getGraphWidth();
const fullHeight = 450;
const margin = { top: 10, right: 10, bottom: 50, left: 60 };
const width = fullWidth - margin.left - margin.right;
const height = fullHeight - margin.top - margin.bottom;
const lineAnimationDelay = 500;

export default class LineChart extends React.Component {

  constructor(props) {
    super(props);

    this.state = {
      paths: [],
      hoverCount: 0,
      focusClassName: 'hide-focus',
      selectedPath: 0,
      hoverDate: '',
      startDate: '',
      endDate: ''
    }
  }

  xScale = d3.scaleTime().range([0, width]);
  yScale = d3.scaleLinear().range([height, 0]);
  xAxis = d3.axisBottom(this.xScale);
  yAxis = d3.axisLeft(this.yScale).ticks(8).tickSize(-(width));
  lineGenerator = d3.line();

  animate = (path) => {
    const line = d3.select(path);
    const totalLength = line.node() && line.node().getTotalLength();
    line.attr("stroke-dasharray", totalLength + " " + totalLength)
      .attr("stroke-dashoffset", totalLength)
      .transition()
      .duration(lineAnimationDelay)
      .ease(d3.easeLinear)
      .attr("stroke-dashoffset", 0);
  }

  generatePath = (DataSource, field, categoryField) => {
    this.lineGenerator.x((d) => this.xScale(d[categoryField]));
    this.lineGenerator.y((d) => this.yScale(d[field]));
    const path = this.lineGenerator(DataSource);
    return path;
  }

  drawLine = () => {
    const { DataSource, series: { series } } = this.props;

    const paths = series.map(element => {
      return this.generatePath(DataSource, element.field, element.categoryField);
    })

    this.setState({ paths }, () => {
      this.animate(this.refs.path0);
      if (paths.length > 1) {
        this.animate(this.refs.path1);
      }
    });
  }

  getTickSize = (diff) => {
    switch (true) {
      case diff < 15: return d3.timeDay;
      case (diff > 15 && diff < 120): return d3.timeWeek;
      case diff > 120: return d3.timeMonth;
      default:
        return d3.timeMonth;
    }
  }

  updateScales = () => {
    const { DataSource, series: { series } } = this.props;

    const ymaxArray = series.map(element => {
      return d3.max(DataSource, d => d[element.field]);
    });
    const ymax = d3.max(ymaxArray);

    const categoryField = series[0].categoryField;
    const timeDomain = d3.extent(DataSource, d => d[categoryField]);



    const startDate = moment(timeDomain[0]);
    const endDate = moment(timeDomain[1]);

    this.setState({ 
      startDate: moment(startDate).format('ll'), 
      endDate: moment(endDate).format('ll')
    });

    const diff = endDate.diff(startDate, "days");

    const tickSize = this.getTickSize(diff);
    const tickFormat = tickSize === d3.timeMonth ? "%b '%y" : "%d %b '%y";
    this.xAxis.ticks(tickSize).tickFormat(d3.timeFormat(tickFormat));

    this.xScale.domain(timeDomain);
    this.yScale.domain([0, ymax]);
    this.drawLine();
  }

  createAxis = () => {
    d3.select(this.refs.xAxis).call(this.xAxis);
    d3.select(this.refs.yAxis).call(this.yAxis).call(g => g.select(".domain").remove());
  }


  bisect = d3.bisector((d) => { return d[this.props.series.series[0].categoryField]; }).left;

  onMouseMoveHandler = (e, pathNumber) => {
    this.setState({ selectedPath: pathNumber })
    const { DataSource, series: { series } } = this.props;
    const categoryField = series[pathNumber].categoryField;
    const field = series[pathNumber].field;
    const pathRef = pathNumber === 0 ? this.refs.path0 : this.refs.path1;
    const xValue = this.xScale.invert(d3.clientPoint(pathRef, e)[0]);
    const xPosition = this.bisect(DataSource, xValue);
    const d0 = DataSource[xPosition - 1];
    const d1 = xPosition > DataSource.length - 1 ? DataSource[xPosition - 1] : DataSource[xPosition];
    const d = xValue - d0[categoryField] > d1[categoryField] - xValue ? d1 : d0;
    this.setState({ hoverCount: Math.round(d[field]) });
    this.setState({ hoverDate: Math.round(d[categoryField]) });
    d3.select('.show-focus').attr("transform", "translate(" + (this.xScale(d[categoryField]) + margin.left) + "," + (this.yScale(d[field]) + margin.top) + ")");
    d3.select('.show-focus foreignObject').attr("x", ((this.xScale(d[categoryField]) + margin.left) > (fullWidth/2)) ? `-${(width + 10)/2}` : '5');
    d3.select('.show-focus foreignObject label').style("float", ((this.xScale(d[categoryField]) + margin.left) > (fullWidth/2)) ? 'right' : 'left');
  }

  componentDidMount() {
    const { DataSource } = this.props;
    if (DataSource && DataSource.length > 0) {
      this.updateScales();
      this.createAxis();
    }
  }

  componentDidUpdate(prevProps) {
    if (prevProps.DataSource !== this.props.DataSource) {
      this.updateScales();
      this.createAxis();
    }
  }
  render() {
    const { selectedPath, paths, hoverCount, focusClassName, hoverDate, startDate, endDate } = this.state;
    const { series, DataSource, translate } = this.props;

    return (
      <React.Fragment>
        {
          DataSource &&
          (DataSource.length <= 1 ?
            <div tabIndex="0" className="lineChart-NoData" style={{ height: fullHeight, width: fullWidth }}>
              <label className="lineChart-NoData-text">
                {translate('NoDataGraphMsg')} <br />
                {translate('CheckAgainMsg')}
              </label>
            </div> :
            <div className="lineChart">
              <svg focusable="true" height={height + margin.top + margin.bottom} width={width + margin.left + margin.right} style={{ overflow: "visible" }} aria-labelledby="description">
                {paths.length > 1 ?
                  <desc id="description">{getFormattedResource(translate('CompletionsLineChartAriaLabel'),[startDate, endDate])}</desc> :
                  <desc id="description">{getFormattedResource(translate('EnrollmentsLineChartAriaLabel'),[startDate, endDate])}</desc>
                }
                <g transform={`translate(${margin.left},${margin.top})`}>
                  <g>
                    <text className="lineChart-yLabel" y={-(margin.left)} x={0 - (height / 2)}>
                      {series.valueAxis && DOMPurify.sanitize(series.valueAxis.title.text)}
                    </text>
                    <g ref="xAxis" className="lineChart-xAxis" transform={`translate(0,${height})`} />
                    <g ref="yAxis" className="lineChart-yAxis" />
                  </g>
                  {paths.length > 0 && paths.map((path, i) => {
                    return (
                      <path
                        tabIndex={i}
                        key={`path${i}`}
                        ref={`path${i}`}
                        className="lineChart-path"
                        d={path}
                        onMouseOver={() => { this.setState({ focusClassName: 'show-focus' }) }}
                        onMouseOut={() => { this.setState({ focusClassName: 'hide-focus' }) }}
                        onMouseMove={(e) => { this.onMouseMoveHandler(e, i) }} />
                    );
                  })}
                </g>
                {series.series &&
                  <g className={focusClassName}>
                    <circle r={5} className={selectedPath % 2 ? "lineChart-tooltip-circle-path1" : "lineChart-tooltip-circle-path0"} />
                    <foreignObject x="5" y="10" width={width/2} height={height}>
                      <label className={selectedPath % 2 ? "lineChart-tooltip-label-path1" : "lineChart-tooltip-label-path0"}>
                        {`${series.series[selectedPath].name} : ${hoverCount}`}
                        <br />
                        {`${translate('DateString')} : ${moment(hoverDate).format('ll')}`}
                      </label>
                    </foreignObject>
                  </g>}
              </svg>
              {series.series &&
                <div className="linechart-legends">
                  {series.series.map((element, i) => {
                    return (
                      <React.Fragment key={element.name}>
                        <hr className="linechart-legend-bar" />
                        <label>{element.name}</label>
                      </React.Fragment>
                    );
                  })}
                </div>
              }
            </div>)
        }
        {
          !DataSource &&
          <Spinner className="linechart-spinner" size={SpinnerSize.large} />
        }
      </React.Fragment>
    )
  }
}
