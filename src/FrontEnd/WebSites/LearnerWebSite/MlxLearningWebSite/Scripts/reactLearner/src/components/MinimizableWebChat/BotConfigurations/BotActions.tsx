import React from "react";
import "./styles.css";
import { translate } from "../../../utils/TranslationsHelper";

const BotActions = (props: any) => {
  const options: any = [
    {
      text: translate("AskAQuestion"),
      handler: props.actionProvider.handleAskQuestion,
      id: 1
    },
    {
      text: translate("AssessYourself"),
      handler: props.actionProvider.getQuestions,
      id: 2,
    },
  ];

  const optionsMarkup = options.map(function (option: any) {
    return React.createElement(
      "button",
      {
        className: "learning-option-button",
        key: option.id,
        onClick: option.handler,
        type: "button",
      },
      option.text
    );
  });

  return React.createElement(
    "div",
    { className: "learning-options-container" },
    optionsMarkup
  );
};

export default BotActions;
