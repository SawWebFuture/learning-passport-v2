import AsyncJobTrackingDatabase from '../store/asyncWebJobStore/AsyncJobTrackingDatabase';
import { apiConstants } from './ApiPathConstants.jsx';
import { trackException } from './AppInsighthelper';

// This function deletes any rows in the AsyncJobTrackingDatabase table that are more than 7 days old
export function deleteOldTrackingIds() {
  const db = new AsyncJobTrackingDatabase();
  const oneWeekAgo = new Date();
  oneWeekAgo.setDate(oneWeekAgo.getDate() - 7);
  db.asyncJobs.where('createDateTime').below(oneWeekAgo).delete()
    .then(() => console.log('Deleted old AsyncJobTrackingDatabase rows'))
    .catch((error) => trackException(error, 'DeleteOldTrackingIds'));
}

// Call deleteOldTrackingIds() on startup
deleteOldTrackingIds();

// This function adds a new row to the AsyncJobTrackingDatabase table
export function addTrackingIdForUserAction(trackingId, userAction) {
  const db = new AsyncJobTrackingDatabase();
  db.asyncJobs.add({
    trackingId: trackingId.toUpperCase(),
    userAction: userAction,
    createDateTime: new Date()
  });
  localStorage.setItem('showNotifications', true);
}

// Get all rows from the AsyncJobTrackingDatabase
export async function getAllTrackingIdsInfo() {
  try {
    const db = new AsyncJobTrackingDatabase();
    const trackingIdInfo = await db.asyncJobs.toArray();
    return trackingIdInfo;
  } catch (error) {
    trackException(error, 'GetAllTrackingIdsInfo');
  }
}

export const GetAllJobsForTrackingIds = (trackingIds) => {
  const url = `${apiConstants.getJobsStatuses}?trackingIds=${trackingIds.map(id => id.toUpperCase()).join(',')}`;
  return $.ajax({
    type: "GET",
    url: url,
    contentType: 'application/json',
    headers: window.AntiforgeryHeader,
    dataType: 'json',
    success: function (response) {
    },
    error: function (err) {
      trackException(err, 'GetAllJobsForTrackingIds');
    }
  });
}
