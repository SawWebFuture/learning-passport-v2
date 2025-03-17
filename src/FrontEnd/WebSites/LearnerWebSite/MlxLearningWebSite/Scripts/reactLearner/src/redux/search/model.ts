import { AjaxError } from 'rxjs/ajax';
import { ICKBSearchResults } from '../course/models';

export interface ISearchState {
  loading: boolean;
  searchString?: string;
  error?: AjaxError;
  courses?: ICKBSearchResults;
  lessons?: ICKBSearchResults;
  currentPageName?: string;
}