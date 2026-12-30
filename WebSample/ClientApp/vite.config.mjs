import { readFileSync } from 'node:fs';
import { homedir } from 'node:os';
import { join } from 'node:path';
import { defineConfig } from 'vite';

export default defineConfig(({ command, mode }) => {
  const build = { outDir: 'build' };
  if (command !== 'serve' || mode === 'test') return { build };

  const { APPDATA, ASPNETCORE_HTTPS_PORT, ASPNETCORE_URLS } = process.env;
  const folder = APPDATA ? join(APPDATA, 'ASP.NET', 'https') : join(homedir(), '.aspnet', 'https');
  const target = ASPNETCORE_HTTPS_PORT
    ? `https://localhost:${ASPNETCORE_HTTPS_PORT}`
    : ASPNETCORE_URLS?.split(';')[0] || 'https://localhost:5001';

  return {
    build,
    server: {
      port: 44482,
      strictPort: true,
      https: {
        cert: readFileSync(join(folder, 'websample.pem')),
        key: readFileSync(join(folder, 'websample.key')),
      },
      proxy: {
        '/weatherforecast': { target, secure: false, proxyTimeout: 10000 },
      },
    },
  };
});
