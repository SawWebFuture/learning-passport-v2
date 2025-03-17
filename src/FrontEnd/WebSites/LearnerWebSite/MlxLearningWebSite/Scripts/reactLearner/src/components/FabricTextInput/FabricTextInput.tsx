import * as React from 'react';
import DOMPurify from 'dompurify';
import { WrappedFieldProps } from 'redux-form';
import { Trans as Translate, Translation } from 'react-i18next';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import { OptionalLabel, OptionalLabelSpan, TextFieldStyles, DisabledEmptyTextFieldStyles, DisabledTextFieldStyles } from './styles';
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';

interface IProps extends WrappedFieldProps {
  disabled: boolean;
  mandatory: boolean;
  isEditable: boolean;
  label: string;
  placeholder: string;
  hasAssociationValue: boolean;
}

class FabricTextInput extends React.Component<IProps> {
  constructor(props: IProps) {
    super(props);
    this._OnChangeText = this._OnChangeText.bind(this);
    this.onFocusInput = this.onFocusInput.bind(this);
    this._onRenderLabel = this._onRenderLabel.bind(this);
  }

  public render(): JSX.Element {
    const { input, mandatory, isEditable, meta, disabled, placeholder, hasAssociationValue } = this.props;
    let value = '';
    if (Array.isArray(input.value)) {
      value = input.value.join(',');
    } else {
      value = input.value;
    }
  
    return (
      <Translation ns={translateNameSpaces}>
        {(translate) => (
          <TextField
            style={{fontSize:"16px"}}
            ariaLabel={`${input.name} ${mandatory ? '' : translate('Optional', engTranslateOption)}`}
            styles={(!isEditable) ? (value === '') ? DisabledEmptyTextFieldStyles : DisabledTextFieldStyles : TextFieldStyles}
            type="text"
            errorMessage={meta.error}
            value={DOMPurify.sanitize(value)}
            name={input.name}
            onFocus={this.onFocusInput}
            readOnly={disabled}
            disabled={!hasAssociationValue}
            onRenderLabel={this._onRenderLabel}
            onChange={this._OnChangeText}
            aria-required={mandatory}
            placeholder={placeholder}
            autoComplete="off"
            data-automation-id={`${input.name}-input`}
          />
        )}
      </Translation>
    );
  }

  /**
   * Render Label Handler
   *
   * @private
   * @param {(ITextFieldProps)} props
   * @memberof FabricTextInput
   */
  private _onRenderLabel = (): JSX.Element => {
    const { input, mandatory, isEditable } = this.props;
    const label = this.props.label || input.name;
    return (
      <OptionalLabel>
        {label}{' '}
        {!mandatory && isEditable && <OptionalLabelSpan>{<Translate i18nKey="Optional" />}</OptionalLabelSpan>}
      </OptionalLabel>
    );
  }

  /**
   * Focus Event Handler
   *
   * @private
   * @param {(React.FocusEvent<HTMLInputElement | HTMLTextAreaElement>)} event
   * @memberof FabricTextInput
   */
  private onFocusInput(event: React.FocusEvent<HTMLInputElement | HTMLTextAreaElement>): void {
    this.props.input.onFocus(event);
  }

  /**
   * Change Event handler
   *
   * @private
   * @param {(React.FormEvent<HTMLInputElement | HTMLTextAreaElement>)} event
   * @param {string} [newValue]
   * @memberof FabricTextInput
   */
  private _OnChangeText(event: React.FormEvent<HTMLInputElement | HTMLTextAreaElement>, newValue?: string): void {
    event.preventDefault();
    this.props.input.onChange(newValue);
  }
}

export default FabricTextInput;