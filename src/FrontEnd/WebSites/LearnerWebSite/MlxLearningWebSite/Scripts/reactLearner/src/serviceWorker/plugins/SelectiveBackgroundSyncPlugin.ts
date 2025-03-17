import { Queue } from "workbox-background-sync";
import { WorkboxPlugin } from "workbox-core";
import { AppRuntimeContext } from "../../redux/ui/models";

export class SelectiveBackgroundSyncPlugin implements WorkboxPlugin {

  /**
   * The background sync queue object to be used for
   * storing requests that need to be replayed
   */
  private readonly _bgSyncQueue: Queue;

  /**
   * 
   * @param queue The background sync queue constructed in service worker
   * global closure (The plugin maybe initialized multiple times,
   * we need to keep the queue object same)
   */
  constructor(queue: Queue) {
    this._bgSyncQueue = queue;
  }

  /**
   * When fetch fails, append the request to background sync queue
   */
  fetchDidFail: WorkboxPlugin['fetchDidFail'] = async ({ request }) => {
    const applicationContext = request.clone().headers.get('x-application-context');
    
    if (applicationContext && applicationContext === AppRuntimeContext.PWA) {
      await this._bgSyncQueue.pushRequest({ request: request });
    }
  }
}