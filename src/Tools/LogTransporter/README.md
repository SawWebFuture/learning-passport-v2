# Log Transporter

This project is a console application hosted as a webjob. It parses error logs and Appinsight data received from customer instances and pushes them to an Application Insights (SangamDiagnostics) resource in our subscription.

# How it works 

Continuous Export is enabled for customers' Appinsight, so Appinsight data is pushed to customers' blobstore. Datapublisher job copies log and Appinsight data to Sangam telemetry store (this is a blobstore sitting on production subscription). LogTransporter copies the blob content first, then parses the data and pushes to Appinsight (SangamDiagnostics) hosted in sangam internal subscription.


# How to build and deploy

1. Populate these 3 values inside App.config and build the project. It will create LogTransporter.exe
```
 <appSettings>
    <add key="ApplicationInsightsInstrumentationKey" value="" />
    <add key="LogsStorageAccountName" value="" />
    <add key="LogsStorageAccountKey" value="" />
  </appSettings>
```
- ApplicationInsightsInstrumentationKey can be found in SangamDiagnostics AppInsight resource.
- Storage Account Name and Key can be retrieved from SangamDiagnostics blob store (SAW subscription).

2. Search "sangamdeploymentshealthcheck" AppService (Subscription : Project Sangam Internal).
3. Copy the CRON Expression from the job.
```
LogTransporter Triggered Running 0 30 */2 * * *
``` 
4. Delete the above webjob from the AppService.
5. Add a new webjob with same name using the exe.