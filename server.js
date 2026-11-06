// Launcher: the real server lives in server/server.js (this file only starts it, so there is no second copy to keep in sync).
process.chdir(require('path').join(__dirname, 'server'));
require('./server/server.js');
