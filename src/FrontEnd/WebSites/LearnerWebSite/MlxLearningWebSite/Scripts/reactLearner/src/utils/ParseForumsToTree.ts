import { IForum } from '../redux/forum/model';

export function ParseForumToTree(forums: IForum[]): IForum[] {
  let node: IForum; let i;
  const map = {};
  const roots: IForum[] = [];

  for (i = 0; i < forums.length; i += 1) {
      forums[i].isOpened = false;
      map[forums[i].Id] = i; // initialize the map
      forums[i].threadPosts = []; // initialize the children
  }
  for (i = 0; i < forums.length; i += 1) {
      node = forums[i];
      if (node.ParentPost && node.ParentPost !== '0') {
          // if you have dangling branches check that map[node.parentId] exists
          forums[map[node.ParentPost]].threadPosts.push(node);
      } else {
          roots.push(node);
      }
  }
  return roots;
}