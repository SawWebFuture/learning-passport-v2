## Steps to register a domain and create a certificate
More on domain registration can be found at [Registering a domain in OneCert (eng.ms)](https://eng.ms/docs/products/onecert-certificates-key-vault-and-dsms/onecert-customer-guide/docs/registering-a-domain-in-onecert)

### MCT Domain Details
Domain: '*.mct.azclinet.ms'
Issuer V2: Private Issuer: AME
Enabled for subscriptions (Key Values in these subscriptions can issue a certificate):
 1. 688a872e-7e18-43a3-b426-8d9bec1c868d
 2. 1a6a0aeb-fd1f-405c-ada5-540e1891b44d

**TODO**: Add MCT security group as 'domain owner' instead of individual users.

### MCT Domain Certificate Details
Once we are done with domain registration. Key vault in 'Enabled for subscriptions' can be used to issue AME certificate.
More on certificate creation can be found at [Requesting a OneCert Certificate with KeyVault](https://eng.ms/docs/products/onecert-certificates-key-vault-and-dsms/onecert-customer-guide/docs/requesting-a-onecert-certificate-with-keyvault)
MCT prod certificate details:
SubscriptionId: 688a872e-7e18-43a3-b426-8d9bec1c868d
KeyVaut: managedeployments-kv
CertificateName: IcMServiceAuthCertificateProd