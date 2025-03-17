/* This script is to insert Course content into database */

DECLARE @organizationId int, @offerId int, @subscriptionId int, @courseId int, @adminId int, @total int, @i int;

--> Check if 'Sangam Content Library' exists at Level1
SET @organizationId = (SELECT OrganizationID FROM MSLCatalog.Organization WHERE OrganizationName='Sangam Content Library')
IF @organizationId IS NULL
	BEGIN
	  INSERT INTO MSLCatalog.Organization (OrganizationName, Logo) 
	  VALUES ('Sangam Content Library', 'https://mlxstorageacc.blob.core.windows.net/sampleimages/sangam_logo.png')
	  SELECT @organizationId = @@IDENTITY
	END

--> Level2 Offer
SET @offerId = (SELECT OfferID FROM mslcatalog.Offer WHERE OfferName='Microsoft Virtual Academy')
IF @offerId IS NULL
	BEGIN
		insert into mslcatalog.Offer (OfferName, CreateDatetime, CreatedBy, ChangeDatetime, UpdatedBy, Logo) 
		values ('Microsoft Virtual Academy', getdate(), '-1', getdate(), '-1', 'https://mlxstorageacc.blob.core.windows.net/samplecourses/mvacourses/mva_logo.png')
		select @offerId = @@IDENTITY
	END

--> Level2 Subscription
SET @subscriptionId = (SELECT  SubscriptionID FROM mslcatalog.Subscription WHERE OrganizationID=@organizationId and OfferID=@offerId)
IF @subscriptionId IS NULL
	BEGIN
		insert into MSLCatalog.Subscription (SubscriptionName, OrganizationID, OfferID, CreateDatetime, CreatedBy, ChangeDatetime, UpdatedBy) 
		values ('Microsoft Virtual Academy', @organizationId, @offerId,  getdate(), '-1', getdate(), '-1')
		select @subscriptionId = @@IDENTITY
	END

--> Get the AdminID
select @adminId = userid from MSLCatalog.MLXUser where EmailAddress = 'SangamAdmin'
-- Without Admin No Course to be inserted, If Admin NULL then Script will Exit/RETURN
 IF @adminId IS NULL 
	BEGIN  
        PRINT 'You must give Admin ID'  
        RETURN  
    END

---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

-->> Create Course 'Introduction to Manufacturing Execution in Microsoft Dynamics 365 for Operations'
-- Call Create Course Stored Procedure
exec MSLCatalog.spCreateMasterCourse 'Introduction to Manufacturing Execution in Microsoft Dynamics 365 for Operations', 'Introduction to Manufacturing Execution in Microsoft Dynamics 365 for Operations', @offerId, '', @adminId, 2, 0, @courseId out

-- Lessons in JSON for Course 'Introduction to Manufacturing Execution in Microsoft Dynamics 365 for Operations'
DECLARE @Json nvarchar(MAX)='[
{"Title":"00 Course Introduction","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/fca6916b-680d-4a84-8f8b-e07add70158e\/00 Course Introduction.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-9c260795-0278-451f-ae7f-0ba2ac01a6f4\/00 Course Introduction.mp4","ThumbnailUrl":""},
{"Title":"01 Overview About Manufacturing Execution","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/90a1eca4-6df2-4c16-9b41-788e0980d0da\/01 Overview About Manufacturing .ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-2148f480-30ad-40b8-b5e4-eb8145da0fe6\/01 Overview About Manufacturing Execution.mp4","ThumbnailUrl":""},
{"Title":"02 Terminology and Concepts","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/23\/02%20Terminology%20and%20Concepts.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/23\/02%20Terminology%20and%20Concepts.pptx","ThumbnailUrl":""},
{"Title":"General Terminology and Concepts","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/c9b80c37-bbc9-4638-a45a-9323532cbf85\/02-a General Terminology and Con.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-39a71610-d1a3-4de4-85c4-ff7b6030a10a\/02-a General Terminology and Concepts.mp4","ThumbnailUrl":""},
{"Title":"Additional Terminology and Concepts","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/69003ed9-f817-4f53-bc38-8487a67fdbe8\/02-b Additional Terminology and .ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-f0f29b5b-e47e-4f6d-89a0-60b83659002c\/02-b Additional Terminology and Concepts.mp4","ThumbnailUrl":""},
{"Title":"Planning and Job Scheduling Terminology","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/4e1451fd-656a-4110-8656-69537704417c\/02-c Planning and Job Scheduling.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-4aa794e1-ac62-4e61-820f-2353f264f493\/02-c Planning and Job Scheduling Terminology.mp4","ThumbnailUrl":""},
{"Title":"03 Roles and Management","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/23\/03%20Roles%20and%20Management.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/23\/03%20Roles%20and%20Management.pptx","ThumbnailUrl":""},
{"Title":"Key Roles in Manufacturing Execution","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/3943f656-82e3-42d3-8afb-8164dc80e2e2\/03-a Key Roles in Manufacturing .ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-8a45879a-e9dc-4668-860b-a837462cebba\/03-a Key Roles in Manufacturing Execution.mp4","ThumbnailUrl":""},
{"Title":"Production Floor Management Workspace","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/db0b303f-8928-4755-9271-a3b9c72c79c6\/03-b Production Floor Management.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-127a0218-26fa-4ee8-bc7c-2ee4b4638308\/03-b Production Floor Management Workspace.mp4","ThumbnailUrl":""},
{"Title":"04 Planning","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/23\/04%20Planning.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/23\/04%20Planning.pptx","ThumbnailUrl":""},
{"Title":"Planning for Manufacturing Execution","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/6bd7a387-7585-43fc-a55d-8a1d28e41823\/04-a Planning for Manufacturing .ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-5100f49d-4276-4bdd-aae4-f66985e25dff\/04-a Planning for Manufacturing Execution.mp4","ThumbnailUrl":""},
{"Title":"Manufacturing Execution Integrations","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/0d271019-7307-40c9-a310-85002b9efec8\/04-b Manufacturing Execution Int.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-292e318a-7ef9-40ad-b3d4-91dba0f6fc3c\/04-b Manufacturing Execution Integrations.mp4","ThumbnailUrl":""}
]';

-- Get Total no of Lessons
SET @total = 0;
SET @i = 0;
SELECT @total =  Count(*) FROM OPENJSON(@Json) 

-- Loop thru the entire json array and insert row by row First in Lesson table then in CourseItem table
WHILE @i < @total
BEGIN
-- Insert into CourseItem table
    INSERT INTO mslcatalog.courseitems (courseid,  displayorder,  ispublished) values(@courseid, @i, 1)

	-- Insert into Lesson table (Title, Description, Url, DownloadUrl, ThumbnailUrl)
    INSERT INTO mslcatalog.Lesson (AuthorId,  Title, [Description], Url, DownloadUrl, ThumbnailUrl,CourseItemId)
       SELECT @adminId,
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Title')) as Title, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Description')) as Description, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Url')) as Url, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].DownloadUrl')) as DownloadUrl, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].ThumbnailUrl')) as ThumbnailUrl,
			@@IDENTITY;         

	

    SET @i = @i + 1;
END

---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

-->> Create Course 'Retail Basic Architecture and Navigation in Microsoft Dynamics 365 for Operations'
-- Call Create Course Stored Procedure
exec MSLCatalog.spCreateMasterCourse 'Retail Basic Architecture and Navigation in Microsoft Dynamics 365 for Operations', 'Retail Basic Architecture and Navigation in Microsoft Dynamics 365 for Operations', @offerId, '', @adminId, 2, 0, @courseId out

-- Lessons in JSON for Course 'Retail Basic Architecture and Navigation in Microsoft Dynamics 365 for Operations'
SET @Json = '[
{"Title":"00 Course Introduction","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/9cb1e250-accd-4df2-bb5f-9fd5a8734e63\/00 Course Introduction.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-eb11622b-c08f-4a83-aabe-2f874982f76a\/00 Course Introduction.mp4","ThumbnailUrl":""},
{"Title":"01 Features and Architecture","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/e9e2ed97-c153-4575-ba3c-2047ac0962b9\/01 Features and Architecture.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-eed57d7d-1e46-4f90-b4f6-5d92bcb58e38\/01 Features and Architecture.mp4","ThumbnailUrl":""},
{"Title":"02 Terminology and Definitions","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/348b2d6f-c0a4-4803-be28-efda4353c9f4\/02 Terminology and Definitions.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-457c04e7-aaf4-4882-9678-374b6314df46\/02 Terminology and Definitions.mp4","ThumbnailUrl":""},
{"Title":"03 Interfaces","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/4e8a44d5-451f-4a56-aabb-465ecff498ef\/03 Interfaces.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-2892e797-bde4-4a92-9955-c864448b7ecc\/03 Interfaces.mp4","ThumbnailUrl":""},
{"Title":"04 Terminology and Architecture","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/8283b2eb-eba4-4966-8a93-95558ac38555\/04 Terminology and Architecture.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-22284f5a-88b7-48e9-8dd9-02260c036ac6\/04 Terminology and Architecture.mp4","ThumbnailUrl":""}
]';

-- Get Total no of Lessons
SET @total = 0;
SET @i = 0;
SELECT @total =  Count(*) FROM OPENJSON(@Json) 

-- Loop thru the entire json array and insert row by row First in Lesson table then in CourseItem table
WHILE @i < @total
BEGIN
-- Insert into CourseItem table
    INSERT INTO mslcatalog.courseitems (courseid, displayorder,  ispublished) values(@courseid, @i, 1)

	-- Insert into Lesson table (Title, Description, Url, DownloadUrl, ThumbnailUrl)
    INSERT INTO mslcatalog.Lesson (AuthorId,  Title, [Description], Url, DownloadUrl, ThumbnailUrl,CourseItemId)
       SELECT @adminId,
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Title')) as Title, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Description')) as Description, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Url')) as Url, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].DownloadUrl')) as DownloadUrl, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].ThumbnailUrl')) as ThumbnailUrl,
			@@IDENTITY;         

	

    SET @i = @i + 1;
END

---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

-->> Create Course 'An Introduction to Process Manufacturing in Microsoft Dynamics 365 for Operations'
-- Call Create Course Stored Procedure
exec MSLCatalog.spCreateMasterCourse 'An Introduction to Process Manufacturing in Microsoft Dynamics 365 for Operations', 'An Introduction to Process Manufacturing in Microsoft Dynamics 365 for Operations', @offerId, '', @adminId, 2, 0, @courseId out

-- Lessons in JSON for Course 'An Introduction to Process Manufacturing in Microsoft Dynamics 365 for Operations'
SET @Json = '[
{"Title":"00 Course Introduction","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/ba7473be-bd38-47c9-9231-8bb78d851b2f\/00 Course Introduction.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-5fb16674-4250-4647-a414-3e60e0d27cf0\/00 Course Introduction.mp4","ThumbnailUrl":""},
{"Title":"01 Process Manufacturing Overview","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/49\/01%20Process%20Manufacturing%20Overview.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/49\/01%20Process%20Manufacturing%20Overview.pptx","ThumbnailUrl":""},
{"Title":"Module Overview","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/2f3dd47b-f82c-42f0-9f86-db2c88bf97c9\/01-a Module Overview.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-b973e238-940e-4e61-9ef3-62008cbca49d\/01-a Module Overview.mp4","ThumbnailUrl":""},
{"Title":"Overview of Process Manufacturing","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/39540fa8-1a06-4e1b-83ef-f2beb3a5229a\/01-b Overview of Process Manufac.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-dcfbd548-c74d-4474-be9b-396fecd759a9\/01-b Overview of Process Manufacturing.mp4","ThumbnailUrl":""},
{"Title":"Enterprise-Level Setup","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/a32e4b0f-54c2-4b7f-851c-d9d419995aa8\/01-c Enterprise-Level Setup.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-6e19a633-1d59-4a0d-b56a-8e3465ed88d8\/01-c Enterprise-Level Setup.mp4","ThumbnailUrl":""},
{"Title":"Item-Level Setup","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/569e8c94-5705-41bd-9137-36e714d1e592\/01-d Item-Level Setup.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-cb715cb0-40b9-4a5c-a212-4042d5e98d77\/01-d Item-Level Setup.mp4","ThumbnailUrl":""},
{"Title":"02 Course Review","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/367836aa-77c8-42f6-be9b-806951a66950\/02 Course Review.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-37e7dd31-683c-4b00-811c-177dabcf4d47\/02 Course Review.mp4","ThumbnailUrl":""}
]';

-- Get Total no of Lessons
SET @total = 0;
SET @i = 0;
SELECT @total =  Count(*) FROM OPENJSON(@Json) 

-- Loop thru the entire json array and insert row by row First in Lesson table then in CourseItem table
WHILE @i < @total
BEGIN
-- Insert into CourseItem table
    INSERT INTO mslcatalog.courseitems (courseid,  displayorder, ispublished) values(@courseid,  @i,  1)

	-- Insert into Lesson table (Title, Description, Url, DownloadUrl, ThumbnailUrl)
    INSERT INTO mslcatalog.Lesson (AuthorId,  Title, [Description], Url, DownloadUrl, ThumbnailUrl,CourseItemId)
       SELECT @adminId,
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Title')) as Title, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Description')) as Description, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Url')) as Url, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].DownloadUrl')) as DownloadUrl, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].ThumbnailUrl')) as ThumbnailUrl,
			@@IDENTITY;         

	
    SET @i = @i + 1;
END
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

-->> Create Course 'Introduction to Transportation Management in Microsoft Dynamics 365 for Operations'
-- Call Create Course Stored Procedure
exec MSLCatalog.spCreateMasterCourse 'Introduction to Transportation Management in Microsoft Dynamics 365 for Operations', 'Introduction to Transportation Management in Microsoft Dynamics 365 for Operations', @offerId, '', @adminId, 2, 0, @courseId out

-- Lessons in JSON for Course 'Introduction to Transportation Management in Microsoft Dynamics 365 for Operations'
SET @Json = '[
{"Title":"00 Course Introduction","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/f1d517f2-9dee-4cce-a836-f75111c255e0\/00 Course Introduction.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-5393cc65-ac2b-4064-8e29-73e8be168b8d\/00 Course Introduction.mp4","ThumbnailUrl":""},
{"Title":"01 Overview","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/48\/01%20Overview.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/48\/01%20Overview.pptx","ThumbnailUrl":""},
{"Title":"About Transportation Management","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/11310724-9780-4c45-bd4d-985beb567ce8\/01-a About Transportation Manage.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-234a48df-1c66-4ffd-9e0d-f646272b109d\/01-a About Transportation Management.mp4","ThumbnailUrl":""},
{"Title":"Transportation Functions","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/9ed16164-ee15-4f8d-9353-4236e148f39b\/01-b Transportation Functions.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-70df629d-be49-4128-ac6f-f0271e68b51e\/01-b Transportation Functions.mp4","ThumbnailUrl":""},
{"Title":"Benefits","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/3042bdb1-fac8-4f62-9ce1-43bd5b52f65f\/01-c Benefits.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-29bc1b21-46ad-46bd-80ca-5789c4db5898\/01-c Benefits.mp4","ThumbnailUrl":""},
{"Title":"Key Features","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/1324c1e0-be02-4799-9738-3fd75f463545\/01-d Key Features.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-12e7edf5-e04c-4445-8492-d0b6da60470f\/01-d Key Features.mp4","ThumbnailUrl":""},
{"Title":"02 Terminology and Concepts","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/48\/02%20Terminology%20and%20Concepts.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/48\/02%20Terminology%20and%20Concepts.pptx","ThumbnailUrl":""},
{"Title":"Transportation Concepts","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/a3050f56-0dad-44e0-8cd0-1071ef8daf51\/02-a Transportation Concepts.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-0ab916dc-a329-4f4e-8935-9a27d6932769\/02-a Transportation Concepts.mp4","ThumbnailUrl":""},
{"Title":"Transportation Terminology","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/a12b3398-0069-4136-b54e-fe1eb02b5804\/02-b Transportation Terminology.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-32c84e7c-2421-40ad-97bd-8c843db44bc2\/02-b Transportation Terminology.mp4","ThumbnailUrl":""},
{"Title":"03 Transportation Management Process","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/48\/03%20Transportation%20Management%20Process.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/48\/03%20Transportation%20Management%20Process.pptx","ThumbnailUrl":""},
{"Title":"Transportation Flows","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/4cd0a8a4-6061-4a88-b4cb-c2552adf6e29\/03-a Transportation Flows.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-d69a6a4b-d6b2-4457-ab07-51fd532b022a\/03-a Transportation Flows.mp4","ThumbnailUrl":""},
{"Title":"Load Processes","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/273a3979-ab39-46e4-abce-4693693216df\/03-b Load Processes.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-44c8c749-8acf-4169-b913-0ab85b25f385\/03-b Load Processes.mp4","ThumbnailUrl":""}
]';

-- Get Total no of Lessons
SET @total = 0;
SET @i = 0;
SELECT @total =  Count(*) FROM OPENJSON(@Json) 

-- Loop thru the entire json array and insert row by row First in Lesson table then in CourseItem table
WHILE @i < @total
BEGIN
-- Insert into CourseItem table
    INSERT INTO mslcatalog.courseitems (courseid,  displayorder,  ispublished) values(@courseid,  @i, 1)

	-- Insert into Lesson table (Title, Description, Url, DownloadUrl, ThumbnailUrl)
    INSERT INTO mslcatalog.Lesson (AuthorId,  Title, [Description], Url, DownloadUrl, ThumbnailUrl,CourseItemId)
       SELECT @adminId,
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Title')) as Title, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Description')) as Description, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Url')) as Url, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].DownloadUrl')) as DownloadUrl, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].ThumbnailUrl')) as ThumbnailUrl,
			@@IDENTITY;         

	

    SET @i = @i + 1;
END
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

-->> Create Course 'The Task Recorder in Microsoft Dynamics 365 for Operations'
-- Call Create Course Stored Procedure
exec MSLCatalog.spCreateMasterCourse 'The Task Recorder in Microsoft Dynamics 365 for Operations', 'The Task Recorder in Microsoft Dynamics 365 for Operations', @offerId, '', @adminId, 2, 0, @courseId out

-- Lessons in JSON for Course 'The Task Recorder in Microsoft Dynamics 365 for Operations'
SET @Json = '[
{"Title":"00 Course Introduction","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/47bfa51b-83a9-4a1a-a166-6d681ce9fee3\/00 Course Introduction.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-490c5fbd-3c2f-4241-937e-dc4c77522df7\/00 Course Introduction.mp4","ThumbnailUrl":""},
{"Title":"01 Task Recorder Overview","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/e58aadf2-02e2-46ab-8578-df1b15279cd0\/01 Task Recorder Overview.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-5e5927f6-efb5-4f81-8521-f5e7d152b442\/01 Task Recorder Overview.mp4","ThumbnailUrl":""},
{"Title":"02 Task Guides and LCS Integration","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/47\/02%20Task%20Guides%20and%20LCS%20Integration.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/47\/02%20Task%20Guides%20and%20LCS%20Integration.pptx","ThumbnailUrl":""},
{"Title":"Task Guides","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/d7d933e0-db89-4c14-99e4-7cabbf89fd86\/02-a Task Guides.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-6b65fdd3-f03b-4dcb-8678-438fe167f0bd\/02-a Task Guides.mp4","ThumbnailUrl":""},
{"Title":"LCS Integration","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/d7e0728e-2b44-4b9f-b691-a8a4becef7d4\/02-b LCS Integration.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-7ad9579a-c5e2-4aa1-bb57-d7bcb8f98771\/02-b LCS Integration.mp4","ThumbnailUrl":""},
{"Title":"03 Using the Task Recorder","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/47\/03%20Using%20the%20Task%20Recorder.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/47\/03%20Using%20the%20Task%20Recorder.pptx","ThumbnailUrl":""},
{"Title":"Task Recorder Menu","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/269c91ce-c95c-4622-8fa9-d7f815f845f6\/03-a Task Recorder Menu.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-cbecf662-066a-4e43-972c-f37d768e980d\/03-a Task Recorder Menu.mp4","ThumbnailUrl":""},
{"Title":"Playback Controls","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/ce923223-9697-4f76-8ce4-3904de6be000\/03-b Playback Controls.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-9c0c1583-8dc2-443c-9ae2-bee3bbedc187\/03-b Playback Controls.mp4","ThumbnailUrl":""},
{"Title":"Working with Task Recorder Steps","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/4a07ef46-b4be-48db-acc8-69519338eec5\/03-c Working with Task Recorder .ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-8adb5612-ebed-4963-bce4-e3df0057b11e\/03-c Working with Task Recorder Steps.mp4","ThumbnailUrl":""},
{"Title":"Working with Task Recorder Steps part 2","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/6e16a225-d49c-4e67-9fd3-517dd2d8121d\/03-d Working with Task Recorder .ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-420d67b7-0cc7-4772-9f6a-aa0b45415692\/03-d Working with Task Recorder Steps part 2.mp4","ThumbnailUrl":""},
{"Title":"Managing Task Recorder Steps","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/7afed6ae-e878-4fbd-81ca-2ed208145bc2\/03-e Managing Task Recorder Step.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-a4a49650-a805-4a6a-90e4-6778839d58f2\/03-e Managing Task Recorder Steps.mp4","ThumbnailUrl":""},
{"Title":"Open Options","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/e0102ac9-8c07-4276-b789-f9cc915ea166\/03-f Open Options.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-25287b1f-33b9-4457-8a4e-1b03c3c2421d\/03-f Open Options.mp4","ThumbnailUrl":""},
{"Title":"Save Options","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/4545a0bd-bc35-4d36-905d-6e642f0c32a7\/03-g Save Options.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-71dce2d3-b85e-4325-821e-50da5f23b221\/03-g Save Options.mp4","ThumbnailUrl":""}
]';

-- Get Total no of Lessons
SET @total = 0;
SET @i = 0;
SELECT @total =  Count(*) FROM OPENJSON(@Json) 

-- Loop thru the entire json array and insert row by row First in Lesson table then in CourseItem table
WHILE @i < @total
BEGIN
-- Insert into CourseItem table
    INSERT INTO mslcatalog.courseitems (courseid,  displayorder, ispublished) values(@courseid,  @i,  1)

	-- Insert into Lesson table (Title, Description, Url, DownloadUrl, ThumbnailUrl)
    INSERT INTO mslcatalog.Lesson (AuthorId,  Title, [Description], Url, DownloadUrl, ThumbnailUrl,CourseItemId)
       SELECT @adminId,
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Title')) as Title, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Description')) as Description, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Url')) as Url, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].DownloadUrl')) as DownloadUrl, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].ThumbnailUrl')) as ThumbnailUrl,
			@@IDENTITY;         

	

    SET @i = @i + 1;
END
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

-->> Create Course 'Introduction to Inventory Costs in Microsoft Dynamics 365 for Operations'
-- Call Create Course Stored Procedure
exec MSLCatalog.spCreateMasterCourse 'Introduction to Inventory Costs in Microsoft Dynamics 365 for Operations', 'Introduction to Inventory Costs in Microsoft Dynamics 365 for Operations', @offerId, '', @adminId, 2, 0, @courseId out

-- Lessons in JSON for Course 'Introduction to Inventory Costs in Microsoft Dynamics 365 for Operations'
SET @Json = '[
{"Title":"00 Course Introduction","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/7a48661f-56f9-420f-890e-e9f94214dca3\/00 Course Introduction.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-d7704fc7-497e-4fd6-9d71-8ecaacd80f84\/00 Course Introduction.mp4","ThumbnailUrl":""},
{"Title":"01 Managing Inventory Cost","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/24\/01%20Managing%20Inventory%20Cost.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/24\/01%20Managing%20Inventory%20Cost.pptx","ThumbnailUrl":""},
{"Title":"Costing Functionality","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/96723e79-6741-4e8f-ba90-bfb071339b9f\/01-a Costing Functionality.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-c0c41503-16eb-4b78-81c1-9892710fe525\/01-a Costing Functionality.mp4","ThumbnailUrl":""},
{"Title":"Set Up an Item Model Group","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/3586c0f4-89b8-4bcb-be52-73217be4fbfd\/01-b Set Up an Item Model Group.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-29ebb861-57d9-44c2-ab27-f0d049726b0e\/01-b Set Up an Item Model Group.mp4","ThumbnailUrl":""},
{"Title":"Inventory Costing Model Standard Cost","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/3846d7df-d7b0-4bae-9ddc-74c2e930f0c3\/01-c Inventory Costing Model Sta.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-f34009ac-a177-46e7-9907-8ba30283bc5f\/01-c Inventory Costing Model Standard Cost.mp4","ThumbnailUrl":""},
{"Title":"Inventory Costing Model Moving Average","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/135785ce-1df4-4fa8-ac02-5086cbf16dd0\/01-d Inventory Costing Model Mov.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-9d3be0ac-98cc-4471-9f11-1e2f154be9fb\/01-d Inventory Costing Model Moving Average.mp4","ThumbnailUrl":""},
{"Title":"Inventory Closing Concept","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/c39244b3-e4ed-4e34-acea-2e11d3dde2c3\/01-e Inventory Closing Concept.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-1a919791-f6ab-48c3-a0cb-402f159036db\/01-e Inventory Closing Concept.mp4","ThumbnailUrl":""},
{"Title":"Inventory Costing Model LIFO and LIFO Date","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/32b6d1d7-4186-4c50-8619-e4e5b4839e07\/01-f Inventory Costing Model LIF.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-fd41f55e-075b-4ae4-9293-04eb8eb665da\/01-f Inventory Costing Model LIFO and LIFO Date.mp4","ThumbnailUrl":""},
{"Title":"Inventory Costing Model FIFO","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/c794193c-41ce-4fe6-a115-3f8356bb3ac8\/01-g Inventory Costing Model FIF.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-af5646fe-b3a2-437f-9ee3-a63d9622d7f0\/01-g Inventory Costing Model FIFO.mp4","ThumbnailUrl":""},
{"Title":"Inventory Costing Model Weighted Average and Weighted Average Date","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/01a5b3b8-5bc9-4fdd-b647-8f69799eb12a\/01-h Inventory Costing Model Wei.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-0c01cc57-6558-4be8-b208-681846d9d483\/01-h Inventory Costing Model Weighted Average and Weighted Average Date.mp4","ThumbnailUrl":""},
{"Title":"Inventory Costing Model Fixed Receipt Costing","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/a6cb1f72-1661-4f27-afea-2ed44d219674\/01-i Inventory Costing Model Fix.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-8aadc261-e379-4f28-88fc-89ed03d5345d\/01-i Inventory Costing Model Fixed Receipt Costing.mp4","ThumbnailUrl":""},
{"Title":"02 Course Review","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/9f46b405-aeb8-4885-9703-d0cac332b18c\/02 Course Review.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-e5152ee0-6f9f-4e20-9f2a-35c9ae74c7c4\/02 Course Review.mp4","ThumbnailUrl":""}
]';

-- Get Total no of Lessons
SET @total = 0;
SET @i = 0;
SELECT @total =  Count(*) FROM OPENJSON(@Json) 

-- Loop thru the entire json array and insert row by row First in Lesson table then in CourseItem table
WHILE @i < @total
BEGIN

-- Insert into CourseItem table
    INSERT INTO mslcatalog.courseitems (courseid,  displayorder, ispublished) values(@courseid, @i, 1)

	-- Insert into Lesson table (Title, Description, Url, DownloadUrl, ThumbnailUrl)
    INSERT INTO mslcatalog.Lesson (AuthorId,  Title, [Description], Url, DownloadUrl, ThumbnailUrl)
       SELECT @adminId,
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Title')) as Title, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Description')) as Description, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Url')) as Url, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].DownloadUrl')) as DownloadUrl, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].ThumbnailUrl')) as ThumbnailUrl,
			@@IDENTITY;         

	

    SET @i = @i + 1;
END
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

-->> Create Course 'Navigating Microsoft Dynamics 365 for Finance and Operations'
-- Call Create Course Stored Procedure
exec MSLCatalog.spCreateMasterCourse 'Navigating Microsoft Dynamics 365 for Finance and Operations', 'Navigating Microsoft Dynamics 365 for Finance and Operations', @offerId, '', @adminId, 2, 0, @courseId out

-- Lessons in JSON for Course 'Navigating Microsoft Dynamics 365 for Finance and Operations'
SET @Json = '[
{"Title":"00 Course Introduction","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/c08f67df-411a-4859-851e-0ae73c482a7d\/00 Course Introduction.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-c0c6748c-77cd-4d14-935b-2634de498b35\/00 Course Introduction.mp4","ThumbnailUrl":""},
{"Title":"01 Basic Navigation","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/50\/01%20Basic%20Navigation.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/50\/01%20Basic%20Navigation.pptx","ThumbnailUrl":""},
{"Title":"Web Client Interface","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/063697a3-c559-4ef6-9b53-0d8f6c3ea89b\/01-a Web Client Interface.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-23b53b25-28b5-4b61-a614-5bf33066b97c\/01-a Web Client Interface.mp4","ThumbnailUrl":""},
{"Title":"Demo Navigate the Web Client Interface","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/f8dbdfca-3145-4273-b330-728fd3fb2854\/01-b Demo Navigate the Web Clien.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-82a70827-17ed-4dfa-b615-3e4e9ae5d44f\/01-b Demo Navigate the Web Client Interface.mp4","ThumbnailUrl":""},
{"Title":"Page Options","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/49224c8f-e063-4c57-a835-f25c993044fd\/01-c Page Options.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-344e0db5-3153-46f7-b1a4-46f1a651d8bb\/01-c Page Options.mp4","ThumbnailUrl":""},
{"Title":"Demo Use Page Options","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/04db8fe2-b016-4bfc-866f-167302efe4fb\/01-d Demo Use Page Options.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-d42f8395-9b6a-4cc5-8165-14fea67b45b1\/01-d Demo Use Page Options.mp4","ThumbnailUrl":""},
{"Title":"Attachments","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/8da3d0c6-57d9-4306-9b96-d0bd63394fb7\/01-e Attachments.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-4e4db91c-5a47-49e1-be48-84c0191ffde1\/01-e Attachments.mp4","ThumbnailUrl":""},
{"Title":"Demo Add an Attachment","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/5c8e1f81-6c22-4a8d-bab3-d05ffeb1a8ef\/01-f Demo Add an Attachment.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-0e25ba72-ddbb-4d0f-97c7-fe0bef0f232f\/01-f Demo Add an Attachment.mp4","ThumbnailUrl":""},
{"Title":"Help","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/bf3a0329-bdcc-4825-b284-0b440200238b\/01-g Help.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-af69a359-a633-4e0d-84c0-6e5abec939d3\/01-g Help.mp4","ThumbnailUrl":""},
{"Title":"Demo Using the Task Guide","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/124c0a00-5594-41c4-9e08-ec4ad082f593\/01-h Demo Using the Task Guide.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-841ed45c-6796-455f-9464-d41b635bfd65\/01-h Demo Using the Task Guide.mp4","ThumbnailUrl":""},
{"Title":"Favorites and Recent Locations","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/81179ec7-8391-4231-ae36-0ddb1e3be527\/01-i Favorites and Recent Locati.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-ad809e1c-0f31-4ef6-a251-fa0e69923ad1\/01-i Favorites and Recent Locations.mp4","ThumbnailUrl":""},
{"Title":"Demo Use Favorites and Recent Locations","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/2f442d6c-055c-482d-87fe-a9d7c2b65dd2\/01-j Demo Use Favorites and Rece.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-4e30d752-433a-44a2-bffa-08441470f4e4\/01-j Demo Use Favorites and Recent Locations.mp4","ThumbnailUrl":""},
{"Title":"Keyboard Shortcuts","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/2c0a7e1b-ad36-44ba-b948-4fe43dde16b3\/01-k Keyboard Shortcuts.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-e02e730c-0c1c-42db-b57b-29b2a3fe0704\/01-k Keyboard Shortcuts.mp4","ThumbnailUrl":""},
{"Title":"02 Finding and Filtering","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/50\/02%20Finding%20and%20Filtering.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/50\/02%20Finding%20and%20Filtering.pptx","ThumbnailUrl":""},
{"Title":"Finding and Filtering Techniques","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/89239be8-b4d3-4eab-a20c-0102f7d20c7b\/02-a Finding and Filtering Techn.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-5ca49996-d6d5-44ca-8c8c-f0ae89ad5968\/02-a Finding and Filtering Techniques.mp4","ThumbnailUrl":""},
{"Title":"Demo Find and Filter Data","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/10c2bd74-90cc-43ba-9820-2f14d6df704f\/02-b Demo Find and Filter Data.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-5980699b-0cba-44bf-8762-aa672dfc4d95\/02-b Demo Find and Filter Data.mp4","ThumbnailUrl":""},
{"Title":"Wildcards","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/002652e0-eb34-4f1a-b7b4-b6d6cc62753f\/02-c Wildcards.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-fc7fc551-a106-4770-90a2-9efbb0c9f12f\/02-c Wildcards.mp4","ThumbnailUrl":""},
{"Title":"Page and Action Searches","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/d9af62ac-daa9-45dd-b856-876d5c0bc5d2\/02-d Page and Action Searches.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-5be883e3-887c-40e0-bb98-ffea67957026\/02-d Page and Action Searches.mp4","ThumbnailUrl":""},
{"Title":"Demo Use Page and Action Searches","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/5d66d215-eda3-490c-bcb1-5121ea815383\/02-e Demo Use Page and Action Se.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-3663a805-1c51-4ba7-9dbb-6e30bedb35b8\/02-e Demo Use Page and Action Searches.mp4","ThumbnailUrl":""},
{"Title":"03 User Interface Views and Features","Description":"","Url":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/50\/03%20User%20Interface%20Views%20and%20Features.pptx","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/videos\/50\/03%20User%20Interface%20Views%20and%20Features.pptx","ThumbnailUrl":""},
{"Title":"Segmented Entry Control","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/d2e6ddab-916b-4472-9606-f32464ff47bf\/03-a Segmented Entry Control.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-cf47f897-afdf-44ba-8814-b10b29834204\/03-a Segmented Entry Control.mp4","ThumbnailUrl":""},
{"Title":"Demo Use the Segmented Entry Control","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/f4cb899e-3ed1-4870-9b4a-c7bbd1fc59d9\/03-b Demo Use the Segmented Entr.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-1d8879f9-7bb1-40f9-953f-2adac1bcf7e8\/03-b Demo Use the Segmented Entry Control.mp4","ThumbnailUrl":""},
{"Title":"Workspace Features","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/05010e89-a9a5-4252-89dc-28da5d65985b\/03-c Workspace Features.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-fb708470-3676-4f15-b047-47aa8a932ab4\/03-c Workspace Features.mp4","ThumbnailUrl":""},
{"Title":"Navigating Workspaces","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/a148359f-7068-4c0b-b6eb-1bd8da40747f\/03-d Navigating Workspaces.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-7ee8d178-3d3c-4f13-98b5-202a77a8bb33\/03-d Navigating Workspaces.mp4","ThumbnailUrl":""},
{"Title":"Demo Navigate Workspaces","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/e7924e2d-eb47-403d-b3c4-73961566f92d\/03-e Demo Navigate Workspaces.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-7f757958-ef4c-4eeb-9d51-de6767cae2e2\/03-e Demo Navigate Workspaces.mp4","ThumbnailUrl":""},
{"Title":"View and Edit Mode","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/1f670c9f-64b7-4688-86c6-4c9f23365dc8\/03-f View and Edit Mode.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-e8033135-8699-43af-91df-9d9f602fdad6\/03-f View and Edit Mode.mp4","ThumbnailUrl":""},
{"Title":"Demo Use View and Edit Modes","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/641b7385-33a2-45e5-9a5d-ad1abd245859\/03-g Demo Use View and Edit Mode.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-fac02874-ba8e-4fa7-873a-eb47d30d73f8\/03-g Demo Use View and Edit Modes.mp4","ThumbnailUrl":""},
{"Title":"Detail and Grid View","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/31a1e3fb-5b2c-4fdd-b741-f95ec12fb5fe\/03-h Detail and Grid View.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-e2582b8b-b11f-419a-ac7e-1f7f977337f9\/03-h Detail and Grid View.mp4","ThumbnailUrl":""},
{"Title":"Demo Use the Detail and Grid Views","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/7e564d4b-b932-4ea8-bbd8-2f10f4dd9782\/03-i Demo Use the Detail and Gri.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-e7dd08bb-dba2-4552-acd2-5dd8c8bcfcdb\/03-i Demo Use the Detail and Grid Views.mp4","ThumbnailUrl":""},
{"Title":"Header and Line View","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/1ed94bbe-bc19-4a72-b632-6e06b273df13\/03-j Header and Line View.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-bab62ec4-7d89-4bb7-99e7-e47c04d974af\/03-j Header and Line View.mp4","ThumbnailUrl":""},
{"Title":"Demo Use the Header and Line Views","Description":"","Url":"http:\/\/sangampartnersmediasvc.streaming.mediaservices.windows.net\/7125ef00-ba4a-422a-a5e7-f4727ae82216\/03-k Demo Use the Header and Lin.ism\/manifest(format=mpd-time-csf)","DownloadUrl":"https:\/\/sangampartnersstorage.blob.core.windows.net\/asset-6de509e5-4eca-4eb6-8672-d5a4548fd879\/03-k Demo Use the Header and Line Views.mp4","ThumbnailUrl":""}
]';

-- Get Total no of Lessons
SET @total = 0;
SET @i = 0;
SELECT @total =  Count(*) FROM OPENJSON(@Json) 

-- Loop thru the entire json array and insert row by row First in Lesson table then in CourseItem table
WHILE @i < @total
BEGIN

	-- Insert into CourseItem table
    INSERT INTO mslcatalog.courseitems (courseid,  displayorder,ispublished) values(@courseid,  @i,  1)

	-- Insert into Lesson table (Title, Description, Url, DownloadUrl, ThumbnailUrl)
    INSERT INTO mslcatalog.Lesson (AuthorId,  Title, [Description], Url, DownloadUrl, ThumbnailUrl,CourseItemId)
       SELECT @adminId,
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Title')) as Title, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Description')) as Description, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].Url')) as Url, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].DownloadUrl')) as DownloadUrl, 
            JSON_VALUE(@Json, CONCAT('$[', @i, '].ThumbnailUrl')) as ThumbnailUrl,
			@@IDENTITY;         


    SET @i = @i + 1;
END