# CertificateMessagesFix Function

- This job requeues unprocessed certificate generation messages back to Azure Queue dedicated for certificate flow. 

- It is a queue triggered Azure Function which takes input of following shape.
```js
{
   "ClearQueue": false,
   "LearningPathCertificatesLimit": 2,
   "CourseCertificatesLimit": 2
} 
```

ClearQueue: If true, clears the certificate Azure queue before enqueuing messages.
LearningPathCertificatesLimit: Max LearningPath Certificates to enqueue
CourseCertificatesLimit: Max Course Certificates to enqueue

## Important Points
- Keep ClearQueue flag false every time other than the first time.
- Also script logic is resumable, if it is ran multiple times, the operation to converge to completion.
- It takes the most recent updated LCAs and LPUAs.