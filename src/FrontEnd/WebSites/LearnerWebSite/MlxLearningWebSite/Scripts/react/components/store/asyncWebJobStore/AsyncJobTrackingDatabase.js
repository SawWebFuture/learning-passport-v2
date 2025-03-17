import Dexie from 'dexie';

class AsyncJobTrackingDatabase extends Dexie {
  constructor() {
    super("AsyncJobTrackingDatabase");
    this.version(1).stores({
      asyncJobs: '++id, trackingId, userAction, createDateTime'
    });
  }
}

export default AsyncJobTrackingDatabase;