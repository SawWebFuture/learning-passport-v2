import React from 'react';

const CustomMessage = (props: any) => {

  const lines = props.state.messages[props.state.messages.length -1].message.split("\n\n");  

  return (
    <div className="react-chatbot-kit-chat-bot-message-container">
      <div className="react-chatbot-kit-chat-bot-message" style={{ backgroundColor: '#A1C3F0'}} >
       {...lines[0]} <br/> 
       {...lines[1]} <br/> 
       {...lines[2]} <br/> 
       {...lines[3]} <br/> 
       {...lines[4]} <br/>
       {...lines[5]} 
       </div>
    </div>
  );
};

export default CustomMessage;