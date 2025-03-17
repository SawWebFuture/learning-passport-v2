import classNames from 'classnames';
import React, { useCallback, useState } from 'react';

import './fabric-icons-inline.css';
import './MinimizableWebChat.css';
import "./BotConfigurations/styles.css";
import 'react-chatbot-kit/build/main.css';
import config from "./BotConfigurations/chatBotConfig";
import ActionProvider from "./BotConfigurations/ActionProvider";
import MessageParser from "./BotConfigurations/MessageParser";
import Chatbot from "react-chatbot-kit";
import { trackEvent, ITrackEventNames, IEventType, trackException } from '../../utils/AppInsightHelper';

const MinimizableWebChat = () => {

  const [loaded, setLoaded] = useState(false);
  const [minimized, setMinimized] = useState(true);
  const [newMessage, setNewMessage] = useState(false);
  const [side, setSide] = useState('right');

  const handleMaximizeButtonClick = useCallback(async () => {
    setLoaded(true);
    setMinimized(false);
    setNewMessage(false);
    trackEvent(ITrackEventNames.ChatbotClick, {
      type: IEventType.click,
    })
  }, [setMinimized, setNewMessage]);

  const handleMinimizeButtonClick = useCallback(() => {
    setMinimized(true);
    setNewMessage(false);
  }, [setMinimized, setNewMessage]);

  const handleSwitchButtonClick = useCallback(() => {
    setSide(side === 'left' ? 'right' : 'left');
  }, [setSide, side]);

try{
  return (
    <div className="minimizable-web-chat">
        <button aria-label="chat with study buddy" type="button" className="maximize" onClick={handleMaximizeButtonClick}>
          <span className='ms-Icon ms-Icon--Message' />
          {newMessage && <span className="ms-Icon ms-Icon--CircleShapeSolid red-dot" />}
        </button>
      {loaded && (
        <div className={classNames(side === 'left' ? 'chat-box left' : 'chat-box right', minimized ? 'hide' : '')}>
          <header>
            <div className="filler"> <h1>Study Buddy</h1> </div>
            <button title="B1" type="button" className="switch" onClick={handleSwitchButtonClick}>
              <span className="ms-Icon ms-Icon--Switch" />
            </button>
            <button title="B2" type="button" className="minimize" onClick={handleMinimizeButtonClick}>
              <span className="ms-Icon ms-Icon--ChromeMinimize" />
            </button>
          </header>
          <Chatbot
            config={config}
            actionProvider={ActionProvider}
            messageParser={MessageParser}
          />
        </div>
      )}
    </div>
  );
      }
      catch(err: any)
      {
        trackException(err, "CHATBOT_RENDER_ERROR")
        return <></>
      }
};

export default MinimizableWebChat;
