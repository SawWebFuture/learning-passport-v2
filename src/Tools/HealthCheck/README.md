# Health Check Function App
This function app runs every 15 minutes and check all deployment's health API and send email report if there's a failure.

---
## Logic for senidn mail in each failure?

Config Key: UnhealthyQuery
Config Value: HealthCheckFailures ge 1 and (StatusCode eq '3xx' or StatusCode eq '4xx' or StatusCode eq '5xx')

HealthCheckFailures
> 1 -> every single time get email for failure
= 1 -> send for the first time

---