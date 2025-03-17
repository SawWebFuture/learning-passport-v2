import { AjaxError } from 'rxjs/ajax';

export interface IForumsState {
  forumsById: {
    [key: string]: IForum[]
  };
  loading: boolean;
  loadingPost: boolean;
  hasGetError?: boolean;
  hasPutError?: boolean;
  error?: AjaxError;
}

export interface IForum {
  AuthorId: number;
  AuthorName: string;
  AuthorProfileImage: string;
  DatePosted: string;
  Id: string;
  ParentPost?: string;
  PostMessage: string;
  threadPosts: IForum[];
  isOpened: boolean;
}
