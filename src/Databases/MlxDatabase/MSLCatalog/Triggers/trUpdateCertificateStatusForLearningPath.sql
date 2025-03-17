CREATE TRIGGER [MSLCatalog].[TR_LearningPath_AfterUpdate] ON [MSLCatalog].[LearningPath] AFTER UPDATE
AS 
BEGIN
	DECLARE @LearningPathIDs TABLE(
		LearningPathID int
	)
	INSERT INTO @LearningPathIDs (LearningPathID)
	SELECT i.LearningPathID
		FROM INSERTED i JOIN DELETED d
			ON i.LearningPathID = d.LearningPathID
			AND (i.Name <> d.Name OR i.CertificateStatus <> d.CertificateStatus)
	IF EXISTS (SELECT 1 FROM @LearningPathIDs)
		BEGIN
			UPDATE [MSLCatalog].[LearningPathUserActivity]
			SET CertificateStatus = 1 
				FROM [MSLCatalog].[LearningPathUserActivity] lpua JOIN @LearningPathIDs learningPathIds
					ON lpua.LearningPathID = learningPathIds.LearningPathID
		END
END