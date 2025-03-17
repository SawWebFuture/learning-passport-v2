import { themeRulesStandardCreator, ThemeGenerator, IThemeRules, BaseSlots } from 'office-ui-fabric-react/lib/ThemeGenerator';
import { isDark } from 'office-ui-fabric-react/lib/Color';

export const CreateCustomPalette = (color: string) => {
  const themeRules = themeRulesStandardCreator();
  const currentIsDark = isDark(themeRules[BaseSlots[BaseSlots.backgroundColor]].color!);
  ThemeGenerator.setSlot(themeRules.primaryColor, color, currentIsDark, true, true);
  ThemeGenerator.setSlot(themeRules.backgroundColor, '#ffffff', currentIsDark, true, true);
  ThemeGenerator.setSlot(themeRules.foregroundColor, '#333333', currentIsDark, true, true);
  const abridgedTheme: IThemeRules = {};

  for (const ruleName in themeRules) {
    if (themeRules.hasOwnProperty(ruleName)) {
      if (
        ruleName.indexOf('ColorShade') === -1 &&
        ruleName !== 'primaryColor' &&
        ruleName !== 'backgroundColor' &&
        ruleName !== 'foregroundColor'
      ) {
        abridgedTheme[ruleName] = themeRules[ruleName];
      }
    }
  }
  return ThemeGenerator.getThemeAsJson(abridgedTheme);
};