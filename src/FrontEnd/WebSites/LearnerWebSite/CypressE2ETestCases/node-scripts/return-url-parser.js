const fs = require('fs');
const url = require('url');

fs.readFile("./tmp/url-to-parse.tmp", 'utf8', (err, data) => { 
	const queryObject = url.parse(data,true).query;
	fs.writeFile("./tmp/ReturnUrl.tmp", queryObject.ReturnUrl, (err) => { 
	  if (err) 
		console.log(err); 
	  else { 
		console.log("File written successfully\n");  
	  } 
	});
})