import { IForum } from '../redux/forum/model';

export default function(forums: IForum[], message: IForum): IForum[] {
  const newForum = Object.assign(forums);
  if (message.ParentPost) {
    const index = newForum.findIndex((item: IForum) => item.Id === message.ParentPost!);
    index > -1 && newForum[index].threadPosts.push(message);
  } else {
    newForum.push(message);
  }
  return newForum;
}