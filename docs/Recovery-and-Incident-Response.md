# Recovery and incident response

1. Identify the affected deployment, time range and request references. Restrict administrative access to the designated operator and preserve relevant logs outside the public repository.
2. Pause promotion. Determine whether the failure affects the application build, database schema, runtime identity or live data before choosing a recovery path.
3. For release failure, confirm schema compatibility with the prior Release artifact and redeploy its verified ZIP if compatible. If the schema or stored data requires recovery, obtain operator approval and restore a known recovery point to an isolated database. Confirm schema, representative events, account access and registration counts before any production switch.
4. If credentials or a privileged account are involved, rotate the affected credentials, revoke affected sessions, review Organizer and Administrator membership, and verify restricted privileges before restoring access.
5. Record the recovery decision, test outcomes and approved reopening time. Assign an operator and perform the first isolated restore exercise before release acceptance.
