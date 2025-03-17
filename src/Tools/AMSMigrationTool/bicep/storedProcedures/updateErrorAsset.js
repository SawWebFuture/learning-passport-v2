function updateErrorAsset(assetId, batchId, error) {
    var context = getContext();
    var collection = context.getCollection();
    var response = context.getResponse();
    var collectionLink = collection.getSelfLink();

    function createQueryWithParameters(queryString, parameters) {
        var query = {
            query: queryString,
            parameters: parameters
        };
        return query;
    }

    var updateAssetStatusQuery = createQueryWithParameters(  
        'SELECT * FROM c WHERE c.id = @assetId AND c.pk = @batchId',   
        [  
            { name: '@assetId', value: assetId },  
            { name: '@batchId', value: batchId }  
        ]  
    );

    var getBatchQuery = createQueryWithParameters(  
        'SELECT * FROM c WHERE c.id = @batchId AND c.pk = @batchId',  
        [  
            { name: '@batchId', value: batchId }  
        ]  
    );

    var getErrorCount = createQueryWithParameters(
        'SELECT * FROM c WHERE c.id = @counterId AND c.pk = @batchId',
        [
            { name: '@counterId', value: 'ERROR'},
            { name: '@batchId', value: batchId }
        ]
    )

    var isAccepted = collection.queryDocuments(
        collectionLink,
        updateAssetStatusQuery,
        function (err, documents, responseOptions) {
            if (err) throw err;
            if (documents.length !== 1) throw new Error("Could not find the batchAsset");
            var batchAssetDocument = documents[0];
            batchAssetDocument.status = 4;
            batchAssetDocument.error = error;

            var isAccepted = collection.replaceDocument(
                batchAssetDocument._self,
                batchAssetDocument,
                function (err) {
                    if (err) throw err;
                    updateCounter();
                }
            );
            if (!isAccepted) throw new Error("The call to replaceDocument (BatchAsset) was not accepted.");
        }
    );
    if (!isAccepted) throw new Error("The call to queryDocuments (BatchAsset) was not accepted.");

    function updateCounter() {
        var isAccepted = collection.queryDocuments(
            collectionLink,
            getErrorCount,
            function (err, counterDocuments, resposeOptions) {
                if (err) throw err;
                if (counterDocuments.length === 0) {
                    var newCounterDocument = {
                        id: "ERROR",
                        pk: batchId,
                        count: 1
                    }
    
                    isAccepted = collection.createDocument(  
                        collectionLink,  
                        newCounterDocument,  
                        function (err, createdCounterDocument) {  
                            if (err) throw err;  
                            var updatedBatchDocument = checkAndupdateBatch();
                            response.setBody(updatedBatchDocument);
                        }  
                    );
                    if (!isAccepted) throw new Error("The call to createDocument (BatchCounterError) was not accepted.");
                } else {
                    var counterDocument = counterDocuments[0];
                    counterDocument.count = (counterDocument.count || 0) + 1;
    
                    var isAccepted = collection.replaceDocument(
                        counterDocument._self,
                        counterDocument,
                        function (err, updatedCounterDocument) {
                            if (err) throw err;
    
                            var updatedBatchDocument = checkAndupdateBatch();
                            response.setBody(updatedBatchDocument);
                        }
                    );
                    if (!isAccepted) throw new Error("The call to replaceDocument (BatchCounterError) was not accepted.");
                }
            }
        );
        if (!isAccepted) throw new Error("The call to queryDocuments (BatchCounterError) was not accepted.");
    }

    function checkAndupdateBatch() {
        var isAccepted = collection.queryDocuments(
            collectionLink,
            getBatchQuery,
            function (err, batchDocuments, responseOptions) {
                if (err) throw err;
                if (batchDocuments.length !== 1) throw new Error("Could not find the batch");

                var batchDocument = batchDocuments[0];
                if (batchDocument.status === 2) { //batch is running
                    batchDocument.status = 4;

                    var isAccepted = collection.replaceDocument(
                        batchDocument._self,
                        batchDocument,
                        function (err, updatedBatchDocument) {
                            if (err) throw err;
                            
                            return updatedBatchDocument;
                        }
                    );
                    if (!isAccepted) throw new Error("The call to replaceDocument (Batch) was not accepted.");
                }
            }
        );
        if (!isAccepted) throw new Error("The call to queryDocuments (Batch) was not accepted.");
    }
}
