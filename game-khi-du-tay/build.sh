#!/bin/sh
# Dựng lại game: gói mã JS, chép vào exe/web, biên dịch TheDeadlyMonkey.exe cho Windows và nén thành zip.
# Cần: node_modules (three, three-mesh-bvh, esbuild) ở $NODE_PATH, Go 1.22+.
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
rm -f TheDeadlyMonkey_Windows.zip
(cd package && zip -qr ../TheDeadlyMonkey_Windows.zip TheDeadlyMonkey)
echo "Xong: TheDeadlyMonkey_Windows.zip"
