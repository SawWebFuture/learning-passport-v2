import { Dispatch } from "redux";
import { SetCourseContentReload } from "../redux/lesson/actions";

export const setCourseContentReload = (dispatch: Dispatch, value: boolean) => {
    dispatch(SetCourseContentReload.create({ shouldReload: value }));
}