#!/bin/sh
# Dựng lại game: gói mã JS, chép vào exe/web, biên dịch KhiDuTay.exe cho Windows và nén thành zip.
# Cần: node_modules (three, three-mesh-bvh, esbuild) ở $NODE_PATH, Go 1.22+.
set -e
cd "$(dirname "$0")"
npx esbuild src/main.js --bundle --format=iife --minify --target=es2020 --outfile=dist/game.js --log-level=warning
cp src/index.html src/smiler.glb dist/
rm -rf dist/snd dist/ui && cp -r src/snd src/ui dist/
rm -rf dist/mdl && mkdir -p dist/mdl && cp src/models/*.glb src/models/*.jpg dist/mdl/
rm -rf exe/web && mkdir -p exe/web && cp -r dist/* exe/web/
(cd exe && GOOS=windows GOARCH=amd64 go build -trimpath -ldflags "-H windowsgui -s -w" -o ../package/KhiDuTay/KhiDuTay.exe .)
mkdir -p package/KhiDuTay/models
cp package/HUONG_DAN.txt package/KhiDuTay/
cp package/HUONG_DAN_MODEL.txt package/KhiDuTay/models/
rm -f KhiDuTay_Windows.zip
(cd package && zip -qr ../KhiDuTay_Windows.zip KhiDuTay)
echo "Xong: KhiDuTay_Windows.zip"
