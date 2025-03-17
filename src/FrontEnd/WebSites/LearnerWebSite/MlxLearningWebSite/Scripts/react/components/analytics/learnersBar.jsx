import React from 'react';
import DOMPurify from 'dompurify';

class LearnersBar extends React.Component {
  constructor(props) {
    super(props);
  }
  
  render() {
    let { name, value, maxValue, ariaLabel } = this.props;
    name = DOMPurify.sanitize(name);
    value = DOMPurify.sanitize(value);
    const widthPercent = Math.round(( value / maxValue ) * 100);
    return (
      <div tabIndex="0" aria-label={ariaLabel} className="top-course-container">{name}
        <div className="top-course-bar-section">
          <div className="top-course-bar">
            <div className="top-course-bar-status" style={{ width: `${widthPercent}%` }}></div>
          </div>
          <div className="top-course-bar-count">{value}</div>
        </div>
      </div>)
  }

}
export default LearnersBar;