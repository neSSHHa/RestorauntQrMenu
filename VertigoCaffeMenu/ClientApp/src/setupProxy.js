const { createProxyMiddleware } = require('http-proxy-middleware');
const { env } = require('process');

const normalizeUrl = (value) => (value || '').replace(/\/$/, '');
const explicitTarget = normalizeUrl(env.REACT_APP_API_BASE_URL || env.QR_MENU_API_PROXY_TARGET);
const aspNetTarget = env.ASPNETCORE_HTTPS_PORT ? `https://localhost:${env.ASPNETCORE_HTTPS_PORT}` :
  (env.ASPNETCORE_URLS ? env.ASPNETCORE_URLS.split(';')[0] : '');
const target = explicitTarget || normalizeUrl(aspNetTarget) || 'http://localhost:65411';

const context = [
  "/weatherforecast",
  "/customer/home/proizvodi",
  "/images",
];

const onError = (err, req, resp, target) => {
    console.error(`${err.message}`);
}

module.exports = function (app) {
  console.log(`[HPM] QR API proxy target: ${target}`);
  const appProxy = createProxyMiddleware(context, {
    target: target,
    // Handle errors to prevent the proxy middleware from crashing when
    // the ASP NET Core webserver is unavailable
    onError: onError,
    secure: false,
    // Uncomment this line to add support for proxying websockets
    //ws: true, 
    headers: {
      Connection: 'Keep-Alive'
    }
  });

  app.use(appProxy);
};
