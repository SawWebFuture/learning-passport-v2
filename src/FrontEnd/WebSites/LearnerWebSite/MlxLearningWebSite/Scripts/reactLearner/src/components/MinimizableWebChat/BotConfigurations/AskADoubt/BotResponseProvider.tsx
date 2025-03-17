import React, { useEffect, useState } from 'react';
import { StudyBuddyBotRequest } from '../../../../redux/course/models';
import { GetAnswerForStudyBuddyBotApiPromise } from '../../../../api/index';
import { trackException } from '../../../../utils/AppInsightHelper';
import BotResponseView from './BotResponseView';
import { translate } from '../../../../utils/TranslationsHelper';

const BotResponseProvider = (props: any) => {
  const [responseData, setResponseData] = useState<string>("");

  useEffect(() => {
    if(responseData === "") {

    const fetchData = async () => {
      try {
        const messages = JSON.parse(sessionStorage.getItem("messages") || "[]");

        const getTypeFromUrl = () => {
          const url = window.location.href;
          const regex = /\/course\/(\d+)/;
          const match = url.match(regex);
          return match && match[1] ? match[1] : "";
        };

        const relevantStrings = messages.filter((message: string) => {
          const defaultMessages = new Set([
            translate("AskQuestion"),
            translate("StudyBuddyPleaseWaitMessage"),
            translate("AssessYourselfError"),
            "token rate limit exceeded",
            "Hmm, I'm not sure. Make sure the question is within the course content."
          ]);
        
          if (typeof message === 'string') {
            return (
              message.trim() !== "" &&
              !defaultMessages.has(message) &&
              message !== null
            );
          }
        
          return false;
        });
        
        const request: StudyBuddyBotRequest = {
          Query: props.askADoubtQuery || "",
          ChatHistory: relevantStrings,
        };
        const CourseId = parseInt(getTypeFromUrl(), 10) || 0;

        const response = await GetAnswerForStudyBuddyBotApiPromise(request, CourseId);
        props.actionProvider.updateChatbotState(response.toString());
        setResponseData(response.toString());
      } catch (error: any) {
        trackException(error.toString(), "Get_ANSWER_FROM_BOT_ERROR");
      }
    };
    fetchData();
  }

  }, [props.askADoubtQuery]);
  
  return (
    <BotResponseView responseData={responseData} />
  );  
};

export default BotResponseProvider;
