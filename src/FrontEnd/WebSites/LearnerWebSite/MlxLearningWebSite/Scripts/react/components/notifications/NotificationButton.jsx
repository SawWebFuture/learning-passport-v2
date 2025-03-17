import React, { useState, useEffect, useRef } from "react";
import NotificationDropdown from "./NotificationDropdown";
import { NotificationButtonDiv, NotificationButtonImg } from "./styles";
import notificationIcon from "../../assets/notificationIcon.svg";
import { withLocalize } from "react-localize-redux";

function NotificationButton(props) {
  const [showNotifications, setShowNotifications] = useState(false);
  const dropdownRef = useRef(null);

  useEffect(() => {
    const handleClickOutside = (event) => {
      if (dropdownRef.current && !dropdownRef.current.contains(event.target)) {
        setShowNotifications(false);
      }
    };

    window.addEventListener("click", handleClickOutside);

    return () => {
      window.removeEventListener("click", handleClickOutside);
    };
  }, [dropdownRef]);

  const toggleNotifications = () => {
    setShowNotifications(!showNotifications);
  };

  window.addEventListener("storage", () => {
    setShowNotifications(JSON.parse(localStorage.getItem("showNotifications")));
  });

  return (
    <div tabIndex="0" ref={dropdownRef}>
      <div onClick={toggleNotifications} style={NotificationButtonDiv}>
        <img
          src={notificationIcon}
          alt={props.translate("Notify_Title_Text")}
          style={NotificationButtonImg}
        />
      </div>
      {showNotifications && (
        <NotificationDropdown toggleNotifications={toggleNotifications} translate={props.translate} />
      )}
    </div>
  );
}

export default withLocalize(NotificationButton);
