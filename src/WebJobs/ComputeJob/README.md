# Compute WebJob
This web job updates the course enrolment and course completion metrics for analytics on daily basis.

---

## How ?
**CourseEnrollmentsCompletionsOverTime** table in database maintains the number of course enrolments and course completions per course per day which is then used in analytics to show graphs for course enrolments and course completions over time. This web job fetches this data from the **Course** table and updates in **CourseEnrollmentsCompletionsOverTime** table.

---
