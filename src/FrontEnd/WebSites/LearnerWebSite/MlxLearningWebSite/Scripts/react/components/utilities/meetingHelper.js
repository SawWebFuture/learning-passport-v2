export function formatDuration(duration) {
  let str = "";
  if (Math.floor(duration.asDays()) > 0) {
    var days = Math.floor(duration.asDays());
    str += `${days}d`;
  }
  if (duration.hours() > 0) {
    var hours = duration.hours();
    str += `${hours}h`;
  }
  if (duration.minutes() > 0) {
    var minutes = duration.minutes();
    str += `${minutes}m`;
  }
  return str;
}