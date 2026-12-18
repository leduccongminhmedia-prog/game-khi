// Gói máy chủ thành một tệp duy nhất server/dist/tdm-server.mjs để chép lên máy chủ thuê (chỉ cần Node 22.13+).
import { build } from 'esbuild';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
await build({
  entryPoints: [path.join(here, 'main.mjs')],
  outfile: path.join(here, 'dist', 'tdm-server.mjs'),
  bundle: true, platform: 'node', format: 'esm', target: 'node22', minify: true, legalComments: 'none',
  external: ['bufferutil', 'utf-8-validate'],
  banner: { js: "import { createRequire as __cr } from 'node:module'; const require = __cr(import.meta.url);" },
  logLevel: 'warning',
});
console.log('Xong: server/dist/tdm-server.mjs');
