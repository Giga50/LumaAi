# LumaAI Compatibility Proxy

Node.js proxy for the LumaAI Cloudflare Worker.

## Deploy on Render

1. Create a new Web Service.
2. Connect the Giga50/LumaAi repository.
3. Set Root Directory to `compat-proxy`.
4. Set Runtime to Node.
5. Set Build Command to `npm install`.
6. Set Start Command to `npm start`.
7. Deploy.

## Endpoints

GET /health

POST /chat

POST body:
{"message":"Hello"}
