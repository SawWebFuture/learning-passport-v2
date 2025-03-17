import React, { useState, useEffect, useMemo } from 'react';
import { Dialog, DialogType, DialogFooter } from '@fluentui/react/lib/Dialog';
import { PrimaryButton, DefaultButton } from '@fluentui/react/lib/Button';
import { toastHelper } from '../utilities/toastHelper';
import AddRule from './AddRule.jsx';

const AddRuleDialog = ({
  showAddRule, closeAddRuleDialog, rule, rules, updateRules, dropdownOptions, translate,
}) => {
  const [ruleDialog, setRuleDialog] = useState(null);

  useEffect(() => {
    setRuleDialog({
      ...rule,
      Expr: {
        ...rule.Expr,
        Operands: [],
      }
    });
  }, []);

  const UpdateTags = (items) => {
    const updatedRule = { ...ruleDialog, Expr: { ...ruleDialog.Expr, Operands: items.map(tag => tag.name) } };
    setRuleDialog(updatedRule);
  };

  const addNewRules = () => {
    if (ruleDialog.Expr.Operands.length === 0 || ruleDialog.Expr.Operands == null) {
      toastHelper(translate('EmptyRuleError'), 'error');
      return;
    }
    updateRules({
      ...ruleDialog,
      Expr: {
        ...ruleDialog.Expr,
        Operands: [
          ...rule.Expr.Operands,
          ...ruleDialog.Expr.Operands,
        ],
      }
    });
  };

  const options = useMemo(() => dropdownOptions.find(i => (i.key === parseInt(rule.FieldKey))), [dropdownOptions]);

  return (
    <Dialog
      hidden={!showAddRule}
      onDismiss={closeAddRuleDialog}
      dialogContentProps={{ type: DialogType.normal, title: translate('AutomaticallyAddUsers') }}
      modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMain600 add-rule-dialog' }}
    >
      {ruleDialog && (
        <AddRule
          ruleIdx={ruleDialog.FieldKey}
          rule={{
            field: ruleDialog.Field,
            fieldKey: ruleDialog.FieldKey,
            expr: {
              operator: ruleDialog.Expr.Operator,
              operands: ruleDialog.Expr.Operands,
            }
          }}
          rules={rules.map(i => (
            {
              field: i.Field,
              fieldKey: i.FieldKey,
              expr: {
                operator: i.Expr.Operator,
                operands: i.Expr.Operands,
              }
            }
          ))}
          options={options ? [{ ...options }] : []}
          UpdateTags={UpdateTags}
          storedOptions={rule.Expr.Operands || []}
        />
      )}
      <DialogFooter className="btn-custom-bgcolor">
        <DefaultButton ariaLabel="Cancel" onClick={closeAddRuleDialog} text={translate('CancelSmall')} />
        <PrimaryButton ariaLabel="Done" className="ms-button-yellow" text={translate('Done')} onClick={() => addNewRules()} />
      </DialogFooter>
    </Dialog>
  );
}

export default AddRuleDialog;
