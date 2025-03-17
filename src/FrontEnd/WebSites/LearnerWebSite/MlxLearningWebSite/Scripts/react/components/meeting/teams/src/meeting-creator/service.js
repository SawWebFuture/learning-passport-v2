import { loginRequest } from "../auth/msalApp";
import axios from "axios";
import moment from "moment";

async function getToken(instance, accounts) {
  let token;

  try {
    token = await instance.acquireTokenSilent({
      ...loginRequest,
      account: accounts[0],
    });
  } catch (ex) {
    token = await instance.acquireTokenPopup({
      ...loginRequest,
      account: accounts[0],
    });
  }

  return token;
}

function getRequestBody(meeting, items, updateMeeting = false) {
  let requestBody;
  var contact = [];

  if (window.idpType !== "2" && !!items) {
    var contactDetails = items.map(function(item) {
      if (item.ContactInfo) {
        return {
          contact: item.ContactInfo,
          name: item.Name ?? "",
        };
      }

      if (item.EmailAddress) {
        return {
          contact: item.EmailAddress,
          name: item.Name ?? "",
        };
      }
      if (item.contact) {
        return {
          contact: item.contact,
          name: item.Name ?? "",
        };
      }
    });

    contact = contactDetails.map((item) => {
      return {
        emailAddress: {
          address: item.contact,
          name: item.name,
        },
        type: "required",
      };
    });
  }

  requestBody = {
    subject: meeting.subject,
    ...(!updateMeeting && {
      body: {
        contentType: "HTML",
        content: meeting.body,
      },
    }),
    start: {
      dateTime: meeting.startDateTime?.toISOString(),
      timeZone: "Etc/GMT",
    },
    end: {
      dateTime: meeting.endDateTime?.toISOString(),
      timeZone: "Etc/GMT",
    },
    attendees: contact,
    isOnlineMeeting: true,
    onlineMeetingProvider: "teamsForBusiness",
  };

  return requestBody;
}

function getCreatedMeeting(response) {
  const preview = decodeURIComponent(
    (response.data.body.content?.split(",")?.[1] ?? "").replace(/\+/g, "%20")
  );

  const createdMeeting = {
    id: response.data.id,
    creationDateTime: moment(response.data.createdDateTime),
    subject: response.data.subject,
    joinUrl: response.data.onlineMeeting?.joinUrl,
    joinWebUrl: response.data.onlineMeeting?.joinUrl,
    startDateTime: moment.utc(response.data.start.dateTime),
    endDateTime: moment.utc(response.data.end.dateTime),
    conferenceId: response.data.audioConferencing?.conferenceId || "",
    tollNumber: response.data.audioConferencing?.tollNumber || "",
    tollFreeNumber: response.data.audioConferencing?.tollFreeNumber || "",
    dialinUrl: response.data.audioConferencing?.dialinUrl || "",
    videoTeleconferenceId: response.data.videoTeleconferenceId ?? "",
    preview,
  };

  return createdMeeting;
}

export function createMeetingService() {
  return {
    async createMeeting(meeting, items, instance, accounts) {
      var token = await getToken(instance, accounts);
      const requestBody = getRequestBody(meeting, items);

      const response = await axios.post(
        "https://graph.microsoft.com/v1.0/me/calendar/events",
        requestBody,
        {
          headers: {
            Authorization: `Bearer ${token.accessToken}`,
            "Content-type": "application/json",
          },
        }
      );

      return getCreatedMeeting(response);
    },
  };
}

export function updateMeetingService() {
  return {
    async updateMeeting(meeting, items, id, instance, accounts) {
      var token = await getToken(instance, accounts);
      const requestBody = getRequestBody(meeting, items, true);

      const response = await axios.patch(
        "https://graph.microsoft.com/v1.0/me/events/" + id,
        requestBody,
        {
          headers: {
            Authorization: `Bearer ${token.accessToken}`,
            "Content-type": "application/json",
          },
        }
      );

      return getCreatedMeeting(response);
    },
  };
}
