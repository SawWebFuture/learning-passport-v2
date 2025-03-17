var fs = require('fs'); 
var HTMLParser = require('node-html-parser');
fs.readFile("./tmp/token-page.tmp", 'utf8', (err, data) => { 
    var root = HTMLParser.parse(data);
	var input = root.querySelector('html').querySelector('body').querySelector('input').toString();
	var dataNode=HTMLParser.parse(input);
	var token = dataNode.firstChild.getAttribute('value');
	fs.writeFile("./tmp/RequestVerificationToken.tmp", token, (err) => { 
	  if (err) 
		console.log(err); 
	  else { 
		console.log("File written successfully\n");  
	  } 
	}); 
 }) 