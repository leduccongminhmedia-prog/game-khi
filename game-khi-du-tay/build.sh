#!/bin/sh
# Dựng lại game: gói mã JS, chép vào exe/web, biên dịch TheDeadlyMonkey.exe cho Windows và nén thành zip.
# Cần: npm install (three, three-mesh-bvh, ws, esbuild), Go 1.22+.
set -e
cd "$(dirname "$0")"
npx esbuild src/main.js --bundle --format=iife --minify --target=es2020 --outfile=dist/game.js --log-level=warning
cp src/index.html dist/
rm -rf dist/snd dist/ui && cp -r src/snd src/ui dist/
rm -rf dist/mdl && mkdir -p dist/mdl && cp src/models/*.glb src/models/*.jpg dist/mdl/
rm -rf exe/web && mkdir -p exe/web && cp -r dist/* exe/web/
(cd exe && GOOS=windows GOARCH=amd64 go build -trimpath -ldflags "-H windowsgui -s -w" -o ../package/TheDeadlyMonkey/TheDeadlyMonkey.exe .)
mkdir -p package/TheDeadlyMonkey/models
cp package/HUONG_DAN.txt package/TheDeadlyMonkey/
cp package/HUONG_DAN_MODEL.txt package/TheDeadlyMonkey/models/
# máy chủ online gói thành một tệp, kèm hướng dẫn
node server/build.mjs
mkdir -p server/release && cp server/dist/tdm-server.mjs server/dist/tdm-admin.mjs server/release/
mkdir -p package/TheDeadlyMonkey/MayChu
cp server/dist/tdm-server.mjs package/TheDeadlyMonkey/MayChu/
cp server/README.md package/TheDeadlyMonkey/MayChu/HUONG_DAN_MAY_CHU.md
cp package/MayChu/chay_may_chu.bat package/TheDeadlyMonkey/MayChu/
[ -f package/TheDeadlyMonkey/server.txt ] || cp package/server.txt package/TheDeadlyMonkey/
rm -f TheDeadlyMonkey_Windows.zip
(cd package && zip -qr ../TheDeadlyMonkey_Windows.zip TheDeadlyMonkey)
echo "Xong: TheDeadlyMonkey_Windows.zip"
