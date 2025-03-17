# Customer SAS Tokens

This project is used for maintaining a list of customers and their corresponding SAS tokens that are used by them to push their telemetry and error logs to our subscription. This list is stored in an Azure table residing inside a secure storage account. The table contains a customer guid and corresponding SAS tokens. The guid enables identification of the telemetry/error-logs from a source customer.

The core logic and implementation is wrapped inside an API that can be called during automated deployment processes.