# WebSample client

Use Node.js 24 or later. From this directory run `npm ci`, then `npm test`, `npm run lint`, or `npm run build`. The production build goes into `build/`, which ASP.NET Core publishes under `wwwroot/`.

For development, follow the [WebSample instructions](../../README.md#running-the-reactwebapi-websample-project). The ASP.NET Core development profile starts Vite via `npm start`. It uses the local ASP.NET Core development certificate on https://localhost:44482 and proxies `/weatherforecast` to ASP.NET Core. When started separately the client defaults to https://localhost:5001 for the API.
