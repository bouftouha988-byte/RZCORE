@echo off
rem Copy this file to config.bat (config.bat is ignored by git) and fill in your own values.
set DISCORD_CLIENT_ID=1486434070723301396
set DISCORD_CLIENT_SECRET=8Au1tx072BvTAR4DMrjl1E3I8mdClgMI
set SESSION_SECRET=put-a-long-random-text-here
set BASE_URL=http://localhost:3000
rem Optional: keep members/roles after restarts (free Upstash Redis)
rem set UPSTASH_REDIS_REST_URL=
rem set UPSTASH_REDIS_REST_TOKEN=
rem Optional: show Discord names + avatars for IDs that never signed in
rem set DISCORD_BOT_TOKEN=
