# Production readiness

| Control | Expected evidence | Status |
| --- | --- | --- |
| Deployment and SQL authority | Approved subscription, actual service inventory, narrow network rules, separate runtime and schema/operator permissions | Pending Azure target |
| Authentication | Identity hashes, secure HTTPS cookie, per-account lockout, public account request limit, authorized role membership, and persistent key-ring verification | Application code present. Hosted verification pending. |
| Concurrency | Isolated last-seat test and coordinated Event edit, cancellation and registration results | Pending SQL Server execution |
| Logging and faults | Request method, path, status and duration only. Generic fault response with trace reference. Review log retention and effective access. | Hosted verification pending |
| Campus time | Confirm campus policy and form labels. Verify boundaries at the exact event start. Default is Puerto Rico wall time, UTC−04 year-round. | Puerto Rico time conversion tested offline. Policy approval and deployed boundary checks pending. |
| Recovery | Agreed restore point, isolated restore rehearsal and reviewed release recovery procedure | Pending designated operator and Azure target |
| Release provenance | Successful CI and test report, migration inspection, exact artifact digest and deployment run | Pending GitHub and Azure configuration |
