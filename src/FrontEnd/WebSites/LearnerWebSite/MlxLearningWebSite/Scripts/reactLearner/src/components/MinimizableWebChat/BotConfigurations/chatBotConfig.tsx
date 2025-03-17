import React from "react";
import { createChatBotMessage } from "react-chatbot-kit";
import { translate } from '../../../utils/TranslationsHelper';

import BotActions from "./BotActions";
import ActionProvider from "./ActionProvider";
import CustomMessage from "./CustomMessage";
import BotResponseProvider from "./AskADoubt/BotResponseProvider";

const config = {
  initialMessages: [
    createChatBotMessage(
      translate("StudyBuddyBotWelcomeText"),
      {
        widget: "botActions"
      },
    )
  ],
  customStyles: {
    botMessageBox: {
      backgroundColor: "#a1c3f0"
    },
    chatButton: {
      backgroundColor: "#ccdbfd"
    }
  },
  widgets: [
    {
      widgetName: "botActions",
      widgetFunc: (props: any) => <BotActions { ...props}/>,
      props: {ActionProvider}
    },
    {
      widgetName: "askADoubtResponse",
      widgetFunc: (props: any) => <BotResponseProvider {...props} />,
      mapStateToProps: ["askADoubtQuery"],
    }
  ],
  customMessages: {
    custom: (props: any) => <CustomMessage {...props} />
  },
  state: {
    askADoubtQuery: ""
  }
};

export default config;
