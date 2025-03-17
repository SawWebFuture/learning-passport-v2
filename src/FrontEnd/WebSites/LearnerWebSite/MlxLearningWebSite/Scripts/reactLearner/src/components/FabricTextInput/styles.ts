import styled from '../../config/styled-components';
import { IStyleFunctionOrObject } from 'office-ui-fabric-react/lib/Utilities';
import {
  ITextFieldStyleProps,
  ITextFieldStyles
} from 'office-ui-fabric-react/lib/components/TextField';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { NeutralColors } from '@uifabric/fluent-theme/lib/fluent/FluentColors';

const { palette, fonts } = getTheme();

export const TextFieldStyles: IStyleFunctionOrObject<
  ITextFieldStyleProps,
  ITextFieldStyles
> = {
  root: {
    selectors: {
      '@media screen and (max-width: 425px)': {
          width: '100%'
      }
    }
  },
  field: {
    selectors: {
      'html[dir="rtl"] &': {
          unicodeBidi: 'plaintext'
      },
      '&:disabled': {
        backgroundColor: NeutralColors.gray20,
        color: palette.neutralSecondary,
      }
    }
  }
};

export const DisabledTextFieldStyles: IStyleFunctionOrObject<
  ITextFieldStyleProps,
  ITextFieldStyles
> = {
  fieldGroup:{
    border: '1px solid ${NeutralColors.gray20}',
    selectors: {
      '&:hover':{
        border: '1px solid ${NeutralColors.gray20}'
      }
    }
  },
  root: {
    selectors: {
      '@media screen and (max-width: 425px)': {
          width: '100%'
      }
    }
  },
  field: {
    backgroundColor: NeutralColors.gray20,
    color: palette.neutralSecondary,
    selectors: {
      'html[dir="rtl"] &': {
          unicodeBidi: 'plaintext'
      }
    }
  }
};

export const DisabledEmptyTextFieldStyles: IStyleFunctionOrObject<
  ITextFieldStyleProps,
  ITextFieldStyles
> = {
  fieldGroup:{
    border: '1px solid ${NeutralColors.gray20}',
    selectors: {
      '&:hover':{
        border: '1px solid ${NeutralColors.gray20}'
      }
    }
  },
  root: {
    selectors: {
      '@media screen and (max-width: 425px)': {
          width: '100%'
      }
    }
  },
  field: {
    backgroundColor: NeutralColors.gray20,
    color: palette.neutralSecondary,
    textAlign: "center",
    selectors: {
      'html[dir="rtl"] &': {
          unicodeBidi: 'plaintext'
      },
      '::placeholder':{
        color: NeutralColors.gray140
      }
    }
  }
};

export const OptionalLabel = styled.label`
    font-size: ${fonts.medium.fontSize};
    font-weight: 400;
    color: ${palette.neutralPrimary};
    box-sizing: border-box;
    box-shadow: none;
    display: block;
    padding-top: 5px;
    padding-bottom: 5px;
    overflow-wrap: break-word;
`;

export const OptionalLabelSpan = styled.span`
  color: ${palette.neutralSecondary};
  font-size: ${fonts.small.fontSize};
`;
