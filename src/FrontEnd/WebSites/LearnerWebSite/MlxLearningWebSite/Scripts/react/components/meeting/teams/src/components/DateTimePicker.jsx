import React from "react";
import { Stack, Text, DatePicker, ComboBox, FontIcon } from "@fluentui/react";
import _ from "lodash";
import moment from "moment";
import "../Meeting.css";
import { formatDuration } from "../../../../utilities/meetingHelper";

const datePickerFormat = "ll";
const timePickerFormat = "LT";

function DateTimePicker(props) {
  function getDatePickerStrings() {
    const localeData = moment.localeData();
    return {
      months: localeData.months(),
      shortMonths: localeData.monthsShort(),
      days: localeData.weekdays(),
      shortDays: localeData.weekdaysMin(),
      goToToday: props.translate("DatePickerGoToToday"),
      prevMonthAriaLabel: "Go to previous month",
      nextMonthAriaLabel: "Go to next month",
      prevYearAriaLabel: "Go to previous year",
      nextYearAriaLabel: "Go to next year",
      closeButtonAriaLabel: "Close date picker",
    };
  }

  function onDayPicked(date) {
    const currentDateTime = moment(props.dateTime);

    const offsetFromStartOfDay = currentDateTime.diff(
      moment(currentDateTime).startOf("day")
    );
    const newDateTime = moment(date ?? currentDateTime)
      .startOf("day")
      .add(offsetFromStartOfDay);

    props.onTimeUpdated(newDateTime);
  }

  function onTimePicked(event, option, index, value) {
    const currentDateTimeStartOfDay = moment(props.dateTime).startOf("day");

    let newDateTime;
    if (option) {
      const offsetFromStartOfDay = moment.duration(option.key, "minutes");
      newDateTime = currentDateTimeStartOfDay.add(offsetFromStartOfDay);
    } else {
      const enteredTime = moment(value, timePickerFormat);
      if (enteredTime.isValid()) {
        const offsetFromStartOfDay = enteredTime.diff(
          moment(enteredTime).startOf("day")
        );
        newDateTime = currentDateTimeStartOfDay.add(offsetFromStartOfDay);
      } else {
        newDateTime = moment(props.dateTime);
      }
    }

    props.onTimeUpdated(newDateTime);
  }

  function onFormatDate(dateToFormat) {
    return moment(dateToFormat).format(datePickerFormat);
  }

  function onParseDateFromString(value) {
    return moment(value, datePickerFormat).toDate();
  }

  const timeSuggestions = _.range(0, 1440, 30).map((minutes) => {
    const projectedEndTime = moment(props.dateTime)
      .startOf("day")
      .add(moment.duration(minutes, "minutes"));
    const isDisabled = moment(props.minDate).isAfter(projectedEndTime);
    const timeTag = moment()
      .startOf("day")
      .minutes(minutes)
      .format(timePickerFormat);
    const projectedDuration = moment.duration(
      moment(projectedEndTime).diff(props.minDate)
    );
    const projectedDurationString = _.trim(formatDuration(projectedDuration));

    return {
      key: minutes,
      text:
        props.includeDuration &&
        !isDisabled &&
        projectedDurationString.length > 0
          ? `${timeTag} (${projectedDurationString})`
          : timeTag,
      disabled: isDisabled,
    };
  });

  return (
    <Stack horizontal>
      <DatePicker
        className={"newMeetingDatePicker"}
        borderless
        firstDayOfWeek={moment.localeData().firstDayOfWeek()}
        strings={getDatePickerStrings()}
        value={props.dateTime?.toDate()}
        formatDate={onFormatDate}
        parseDateFromString={onParseDateFromString}
        onSelectDate={onDayPicked}
        minDate={props.minDate?.toDate()}
      />
      <ComboBox
        className={"newMeetingComboBox"}
        styles={{ root: { maxHeight: "500px" } }}
        useComboBoxAsMenuWidth={!props.includeDuration}
        scrollSelectedToTop={true}
        allowFreeform={true}
        autoComplete="on"
        options={timeSuggestions}
        onChange={onTimePicked}
        text={props.dateTime?.format(timePickerFormat)}
      />
      {props.iconName === "ReplyAlt" ? (
        <FontIcon
          className={"newMeetingPickerIcon"}
          iconName={props.iconName}
        />
      ) : (
        <Text className={"newMeetingPickerIncrement"} variant="smallPlus">
          {formatDuration(
            moment.duration(moment(props.dateTime).diff(moment(props.minDate)))
          )}
        </Text>
      )}
    </Stack>
  );
}

export default DateTimePicker;
