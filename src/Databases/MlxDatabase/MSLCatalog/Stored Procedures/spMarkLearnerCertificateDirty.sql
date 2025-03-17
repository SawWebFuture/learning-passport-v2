/*
The reason to make an SP for this is that Bulk update queries through Entity Framework using Linq query is very non performant.
*/
CREATE PROCEDURE [MSLCatalog].[spMarkLearnerCertificateDirty]
AS
BEGIN
	-- Mark Certificate Status as dirty (i.e. value 1) for which it is not dirty already (i.e. value 0)
	UPDATE MSLCatalog.LearnerCourseActivity
		SET CertificateStatus = 1
	WHERE CertificateStatus = 0

	RETURN 0
END

GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spMarkLearnerCertificateDirty] TO [MLXSQLService]
    AS [MLXOwner];