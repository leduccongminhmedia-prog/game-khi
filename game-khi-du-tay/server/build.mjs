// Gói máy chủ thành một tệp duy nhất server/dist/tdm-server.mjs (và công cụ quản trị tdm-admin.mjs) để chép lên máy chủ thuê (chỉ cần Node 22.13+).
import { build } from 'esbuild';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const one = (entry, out) => build({
  entryPoints: [path.join(here, entry)],
  outfile: path.join(here, 'dist', out),
  bundle: true, platform: 'node', format: 'esm', target: 'node22', minify: true, legalComments: 'none',
  external: ['bufferutil', 'utf-8-validate'],
  banner: { js: "import { createRequire as __cr } from 'node:module'; const require = __cr(import.meta.url);" },
  logLevel: 'warning',
});
await one('main.mjs', 'tdm-server.mjs');
await one('admin.mjs', 'tdm-admin.mjs');
console.log('Xong: server/dist/tdm-server.mjs, server/dist/tdm-admin.mjs');
