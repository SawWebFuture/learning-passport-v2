function updateSuccessCounter() {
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

    var getCounter = createQueryWithParameters(  
        'SELECT * FROM c WHERE c.id = @counterId AND c.pk = @counterPk',   
        [  
            { name: '@counterId', value: "SUCCESS" },  
            { name: '@counterPk', value: "COUNTER" }  
        ]  
    );

    var isAccepted = collection.queryDocuments(
        collectionLink,
        getCounter,
        function (err, counterDocuments, resposeOptions) {
            if (err) throw err;
            if (counterDocuments.length === 0) {
                var newCounterDocument = {
                    id: "SUCCESS",
                    pk: "COUNTER",
                    count: 1
                }

                isAccepted = collection.createDocument(  
                    collectionLink,  
                    newCounterDocument,  
                    function (err, createdCounterDocument) {  
                        if (err) throw err;  
                        response.setBody(createdCounterDocument);  
                    }  
                );
                if (!isAccepted) throw new Error("The call to createDocument (CounterSuccess) was not accepted.");
            } else {
                var counterDocument = counterDocuments[0];
                counterDocument.count = (counterDocument.count || 0) + 1;
    
                var isAccepted = collection.replaceDocument(
                    counterDocument._self,
                    counterDocument,
                    function (err, updatedCounterDocument) {
                        if (err) throw err;
    
                        response.setBody(updatedCounterDocument);
                    }
                );
                if (!isAccepted) throw new Error("The call to replaceDocument (CounterSuccess) was not accepted.");
            }
        }
    );
    if (!isAccepted) throw new Error("The call to queryDocuments (CounterSuccess) was not accepted.");
}
