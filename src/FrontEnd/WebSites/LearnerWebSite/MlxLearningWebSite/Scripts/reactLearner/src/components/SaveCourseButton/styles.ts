import { IButtonStyles, getRTL } from "@fluentui/react"

export const SaveCourseButtonStyles = (): Partial<IButtonStyles> => {
  const rtl = getRTL();
  return rtl ?
    {
      root: {
        marginRight: 16
      }
    } : {
      root: {
        marginLeft: 16
      }
    }
}