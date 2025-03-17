export default (state, action) => {
  switch (action.type) {
    case "SET_ITEMS": {
      return {
        ...state,
        items: action.payload,
      };
    }
    case "SET_NAME": {
      return {
        ...state,
        groupName: action.payload,
      };
    }
    case "SET_USERS": {
      return {
        ...state,
        users: action.payload,
      };
    }
    case "SET_ID": {
      return {
        ...state,
        id: action.payload,
      };
    }
    case "SET_CREATED_MEETING": {
      return {
        ...state,
        createdMeeting: action.payload,
      };
    }
    case "SET_CONTEXT": {
      return {
        ...state,
        context: action.payload,
      };
    }
    case "SET_HISTORY_URL": {
      return {
        ...state,
        historyUrl: action.payload
      };
    }
  }
};
