import React from 'react';
import ProfileFieldComponent from './profileField/ProfileFieldComponent';
import { FilterLanguages } from '../utilities/commonhelper';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';
import { hasDependentFields, getDependentFields } from '../utilities/settingshelper';

const { languagesEnabled } = window;

class ProfileFields extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      checkedValue: false,
      width: 0,
      unmount: true,
      showToolTip: true,
      draggedItemIndex: 0,
      currentLanguage: props.activeLanguage.code,
      supportedLanguages: FilterLanguages(languagesEnabled),
    }
    this.updateDimensions = this.updateDimensions.bind(this);
    this.EditField = this.EditField.bind(this);
    this.DeleteFieldItem = this.DeleteFieldItem.bind(this);
    this.StopPropagation = this.StopPropagation.bind(this);
    this.CheckToggleMandatory = this.CheckToggleMandatory.bind(this);
    this.CheckToggleReadOnly = this.CheckToggleReadOnly.bind(this);
    this.CheckToggleHidden = this.CheckToggleHidden.bind(this);
    this.HideToolTip = this.HideToolTip.bind(this);
  }
  updateDimensions() {
    let widthSorableList = $("#sortable-basic").width();
    this.setState({ width: widthSorableList });
  }
  componentWillMount() {
    this.updateDimensions();
  }
  componentDidMount() {
    this.updateDimensions();
    window.addEventListener("resize", this.updateDimensions);
  }
  componentWillUnmount() {
    window.removeEventListener("resize", this.updateDimensions);
    this.props.self.setState({
      unmount: false
    })
  }

  componentDidUpdate(prevProps) {
    if (prevProps.activeLanguage.code !== this.props.activeLanguage.code) {
      this.setState({ currentLanguage: this.props.activeLanguage.code });
    }
  }

  EditField(profilefield, index) {
    if (profilefield.Expand && profilefield.Name?.[index]?.Value?.trim() !== "" && profilefield.PossibleValues?.every(i => i.value.trim() !== '')) {
      profilefield.Expand = false;
    } else {
      profilefield.Expand = true;
    }
    trackEvent({
      name: IEventNames.editProfileFieldClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.extendedProfileSettings,
      metadata: { fieldIndex: index },
    });
    this.props.self.setState({
      profilefields: this.props.self.state.profilefields
    })
  }

  DeleteFieldItem(e, fieldindex) {
    const { self } = this.props;
    let profilefields = self.state.profilefields;
    profilefields.splice(fieldindex, 1);
    const displayorder = ((profilefields.length > 0) && (fieldindex > 0)) ? (profilefields[0].DisplayOrder - 1) : self.state.basicfieldslength;
    profilefields.map((field, index) =>
      field.DisplayOrder = displayorder + (index + 1)
    );
    trackEvent({
      name: IEventNames.deleteProfileFieldClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.extendedProfileSettings,
      metadata: { index: fieldindex },
    });
    self.setState({
      profilefields: self.state.profilefields,
      ShowZeroStateHelpText: profilefields.length === 0,
      ShowZeroStateHelpTextWithPublish: profilefields.length === 0,
      noNewChanges: self.state.existingdata.length === self.state.profilefields.length ? true : false
    }, () => {
      let element = document.querySelectorAll('.sortable');
      if (element.length !== 0) {
        element[0].focus();
      }
    });
  }

  HideToolTip() {
    this.setState({ showToolTip: true });
  }

  CheckToggleMandatory(event, profilefield) {
    const { self } = this.props;
    if (hasDependentFields(profilefield, self.state.profilefields)) {
      const dependentFields = getDependentFields(profilefield, self.state.profilefields);
      self.state.profilefields.map(i => {
        if (dependentFields.includes(i.MappingId)) {
          i.Mandatory = !profilefield.Mandatory
          if (i.Mandatory) {
            i.Editable = true;
            i.Hidden = false;
          }
        }
      })
    }
    profilefield.Mandatory = !profilefield.Mandatory;
    if (profilefield.Mandatory) {
      profilefield.Editable = true;
      profilefield.Hidden = false;
    }
    profilefield.Expand = true;
    trackEvent({
      name: IEventNames.toggleMandatoryProfileFieldClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.extendedProfileSettings,
      metadata: { selected: profilefield.Mandatory },
    });
    self.setState({
      profilefields: self.state.profilefields,
      noNewChanges: false
    });
    this.setState({
      showToolTip: false
    });
  }

  CheckToggleReadOnly(event, profilefield) {
    const { self } = this.props;
    if (hasDependentFields(profilefield, self.state.profilefields)) {
      const dependentFields = getDependentFields(profilefield, self.state.profilefields);
      self.state.profilefields.map(i => {
        if (dependentFields.includes(i.MappingId)) { 
          i.Editable = !profilefield.Editable
          if (!i.Editable) {
            i.Mandatory = false;
            i.Hidden = false;
          }
        }
      })
    }
    profilefield.Editable = !profilefield.Editable;
    if (!profilefield.Editable) {
      profilefield.Mandatory = false;
      profilefield.Hidden = false;
    }
    profilefield.Expand = true;
    trackEvent({
      name: IEventNames.toggleReadOnlyProfileFieldClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.extendedProfileSettings,
      metadata: { selected: profilefield.Editable },
    });
    self.setState({
      profilefields: self.state.profilefields,
      noNewChanges: false
    });
    this.setState({
      showToolTip: false
    });
  }

  CheckToggleHidden(event, profilefield) {
    const { self } = this.props;
    if (hasDependentFields(profilefield, self.state.profilefields)) {
      const dependentFields = getDependentFields(profilefield, self.state.profilefields);
      self.state.profilefields.map(i => {
        if (dependentFields.includes(i.MappingId)) { 
          i.Hidden = !profilefield.Hidden
          if (i.Hidden) {
            i.Mandatory = false;
            i.Editable = true;
          }
        }
      })
    }
    profilefield.Hidden = !profilefield.Hidden;
    profilefield.Expand = true;
    if (profilefield.Hidden) {
      profilefield.Mandatory = false;
      profilefield.Editable = true;
    }
    trackEvent({
      name: IEventNames.toggleHiddenProfileFieldClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.extendedProfileSettings,
      metadata: { selected: profilefield.Hidden },
    });
    self.setState({
      profilefields: self.state.profilefields,
      noNewChanges: false
    });
    this.setState({
      showToolTip: false
    });
  }

  StopPropagation(e, profilefield, index) {
    e.stopPropagation();
    if (profilefield.Expand && profilefield.Name?.[index]?.Value.trim() !== "" && profilefield.PossibleValues?.every(i => i.value.trim() !== '')) {
      profilefield.Expand = false;
    } else {
      profilefield.Expand = true;
    }
    this.props.self.setState({
      profilefields: this.props.self.state.profilefields,
      noNewChanges: false
    });
  }

  onDragStart = (index) => {
    this.setState({ draggedItemIndex: index });
  };

  onDropItem = index => {
    const { draggedItemIndex } = this.state;
    let { profilefields, self } = this.props;
    if (draggedItemIndex === index) {
      return false;
    }
    const draggedItem = profilefields.splice(draggedItemIndex, 1);
    profilefields.splice(index, 0, draggedItem[0]);
    profilefields.map((field, index) =>
      field.DisplayOrder = self.state.basicfieldslength + (index + 1)
    );
    self.setState({
      profilefields: profilefields,
      unmount: true,
      noNewChanges: false
    })
  }

  updateProfileFieldData = () => {
    this.props.self.setState({
      profilefields: this.props.self.state.profilefields,
      noNewChanges: false
    })
  };

  render() {
    const { checkedValue, showToolTip, currentLanguage, supportedLanguages, width } = this.state;
    const { profilefields, self, translate } = this.props;

    return (
      <ul id="sortable-basic">
        {profilefields.map((profilefield, fieldindex) => (
          <ProfileFieldComponent
            key={profilefield.MappingId}
            width={width}
            fieldindex={fieldindex}
            profilefield={profilefield}
            onDragStart={this.onDragStart}
            onDropItem={this.onDropItem}
            EditField={this.EditField}
            DeleteFieldItem={this.DeleteFieldItem}
            CheckToggleReadOnly={this.CheckToggleReadOnly}
            CheckToggleHidden={this.CheckToggleHidden}
            CheckToggleMandatory={this.CheckToggleMandatory}
            HideToolTip={this.HideToolTip}
            showToolTip={showToolTip}
            self={self}
            StopPropagation={this.StopPropagation}
            translate={translate}
            currentLanguage={currentLanguage}
            supportedLanguages={supportedLanguages}
            updateProfileFieldData={() => this.updateProfileFieldData()}
            automationId={profilefield?.automationId}
          />
        ))}
      </ul>
    );
  }
};

export default ProfileFields;
