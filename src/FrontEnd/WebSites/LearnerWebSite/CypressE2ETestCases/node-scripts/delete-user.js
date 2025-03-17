const { Connection, Request } = require("tedious");
const args = process.argv.slice(2);
const dbAdmin = args[0];
const password = args[1];
const learnerEmailAddress = "+91 "+args[2];

// Create connection to database
const config = {
  authentication: {
    options: {
      userName: dbAdmin, // update me
      password: password // update me
    },
    type: "default"
  },
  server: "testsangam-sqlsrv.database.windows.net", // update me
  options: {
    database: "testsangam-db", //update me
    encrypt: true,
    validateBulkLoadParameters: true
  }
};

const connection = new Connection(config);
connection.connect();

console.log("conection successfull");
// Attempt to connect and execute queries if connection goes through
connection.on("connect", err => {
  if (err) {
    console.error(err.message);
  } else {
    queryDatabase();
  }
});

function queryDatabase() {
  console.log("Reading rows from the Table...");

  // Read all rows from table
  const request = new Request(
    "delete FROM [MSLCatalog].[MLXUser] where EmailAddress='"+learnerEmailAddress+"'",
    (err, rowCount) => {
      if (err) {
        console.error(err.message);
      } else {
        console.log(`${rowCount} row(s) returned`);
        connection.close();
      }
    }
  );

  request.on("row", columns => {
    columns.forEach(column => {
      console.log("%s\t%s", column.metadata.colName, column.value);
    });
  });

  connection.execSql(request);
}