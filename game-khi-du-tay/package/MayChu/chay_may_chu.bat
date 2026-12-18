@echo off
REM Chay may chu online cua The Deadly Monkey tren may nay (can Node.js 22.13 tro len: nodejs.org)
cd /d "%~dp0"
where node >nul 2>nul || (echo Chua cai Node.js. Tai ban LTS mien phi o https://nodejs.org roi chay lai. & pause & exit /b)
node --no-warnings tdm-server.mjs
pause
