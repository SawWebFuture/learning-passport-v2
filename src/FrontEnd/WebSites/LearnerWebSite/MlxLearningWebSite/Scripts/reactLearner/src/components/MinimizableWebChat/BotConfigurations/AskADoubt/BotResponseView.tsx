import { Spinner } from '@fluentui/react';
import { translate } from '../../../../utils/TranslationsHelper';
import React from 'react';

interface BotResponseViewProps {
  responseData: string;
}

const BotResponseView: React.FC<BotResponseViewProps> = ({ responseData }) => {

  return (
    responseData !== "" ? (
      <div className="react-chatbot-kit-chat-bot-message-container">
        <div className="react-chatbot-kit-chat-bot-message" style={{ backgroundColor: '#A1C3F0' }} >
          {responseData}
        </div>
      </div>
    ) : (
      <div className="react-chatbot-kit-chat-bot-message-container">
        <Spinner label={translate("StudyBuddyAskADoubtLoaderString")} />
      </div>
    )
  );
};


export default BotResponseView;
