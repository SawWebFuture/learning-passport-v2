# Certificate Health Check Function App
This function app runs every 15 minutes and check all deployment's certificate health API and send email report if there's a failure.

---
## Logic for senidn mail in each failure?

Config Key: UnhealthyQuery
Config Value: CertificateHealthCheckFailures ge 1 and (StatusCode eq '1' or StatusCode eq '2')

CertificateHealthCheckFailures
> 1 -> every single time get email for failure
= 1 -> send for the first time

---