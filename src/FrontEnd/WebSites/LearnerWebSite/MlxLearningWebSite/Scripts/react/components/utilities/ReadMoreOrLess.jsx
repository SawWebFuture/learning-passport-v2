import React, { useState } from 'react';

const ReadMoreOrLess = ({
  text = "",
  charLimit = 200,
  className = "show-more-less",
  handleClick,
  translate,
  maxCharLimit = 1350
}) => {
  const [showMore, setShowMore] = useState(false);

  const toggleText = (event) => {
    handleClick && handleClick(event, !showMore);
    setShowMore(!showMore);
  };

  return (
    <>
      {
        text ? (
          <span className={className}>
            {showMore ? (text.length > maxCharLimit ? text.slice(0, maxCharLimit) : text) : (text.length <= charLimit ? text : `${text.slice(0, charLimit)} `)}
            {(text.length > charLimit) && <a onClick={toggleText}>{showMore ? ` ${translate("ReadLess")}` : translate("ReadMore")}</a>}
          </span>
        ) : null
      }
    </>
  )
};

export default ReadMoreOrLess;