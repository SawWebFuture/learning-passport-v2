export default (state, action) => {
  switch (action.type) {
    case 'FETCH_TEMPLATES': {
      const templates = action.payload;      
      return {
        ...state,
        templates: templates.map(t => { return { ...t, editMode: false } })
      };
    }

    case 'DELETE_TEMPLATE': {      
      return {
        ...state,
        templates: state.templates.filter(t => t.templateId !== action.payload)
      }
    }

    case 'UPDATE_TEMPLATE': {
      const updatedTemplate = action.payload;
      return {
        ...state,
        templates: state.templates.map(t => 
            t.templateId === updatedTemplate.templateId ? updatedTemplate : t
          )
      };
    }

    case 'ADD_TEMPLATE': {
      const templates = state.templates;
      templates.push(action.payload);
      return {
        ...state,
        showAddCard: false,
        templates
      }
    }

    case 'SHOW_ADD_CARD': {
      return {
        ...state,
        showAddCard: true
      }
    }

    case 'HIDE_ADD_CARD': {
      return {
        ...state,
        showAddCard: false
      }
    }
  }
};