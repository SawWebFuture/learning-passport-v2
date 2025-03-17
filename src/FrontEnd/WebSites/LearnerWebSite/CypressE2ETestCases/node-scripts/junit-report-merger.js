var junitMerge = require("../node_modules/junit-merge/lib");
const path = require('path');
const fs = require('fs');

const directoryPath = path.join(__dirname, '../cypress/results/');
//passing directoryPath and callback function
fs.readdir(directoryPath, function (err, files) {
    //handling error
    if (err) {
        return console.log('Unable to scan directory: ' + err);
    } 
	else {
		var filePaths = [];
		
		//listing all files using forEach
		files.forEach(function (file) {
			// Do whatever you want to do with the file
			filePaths.push("./cypress/results/"+file); 
		});

		console.log(filePaths);
		try {
			var res = junitMerge.mergeFiles(filePaths);
			fs.writeFile("./combined-report.xml", res, (err) => { 
				if (err) 
					console.log(err); 
				else { 
					console.log("File written successfully\n");  
				} 
			});
		}
		catch (err) {
			console.log(err);
		}
	}
});


