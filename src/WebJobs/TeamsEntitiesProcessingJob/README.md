# Teams Entities Processing WebJob
This is a storage queue triggered web job. It gets triggered by following storage queues:
- **userprocessing** - When a new user logs in, this queue gets populated with that user id and this web jobs syncs Teams' AD groups for that user in Sangam database.
- **groupprocessing** - When first sync request for an existing Teams' AD groups in Sangam is send this queue is populate with that group id and this web job  syncs users for that Teams' AD group in Sangam database.

---