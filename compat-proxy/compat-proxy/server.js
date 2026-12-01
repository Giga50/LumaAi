import http from "node:http";

const PORT = process.env.PORT || 3000;
const UPSTREAM = "https://lumaai-api.djdhhfjfjf887.workers.dev";

const server = http.createServer(async (req, res) => {
  res.setHeader("Access-Control-Allow-Origin", "*");
  res.setHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
  res.setHeader("Access-Control-Allow-Headers", "Content-Type");

  if (req.method === "OPTIONS") {
    res.writeHead(204);
    return res.end();
  }

  if (req.method === "GET" && req.url === "/health") {
    res.writeHead(200, { "Content-Type": "application/json" });
    return res.end(JSON.stringify({
      ok: true,
      service: "LumaAI Compatibility Proxy"
    }));
  }

  if (req.method !== "POST" || req.url !== "/chat") {
    res.writeHead(404);
    return res.end("Not found");
  }

  try {
    let body = "";
    for await (const chunk of req) {
      body += chunk;
      if (body.length > 65536) {
        res.writeHead(413);
        return res.end("Request too large");
      }
    }

    const data = JSON.parse(body);

    if (typeof data.message !== "string" || !data.message.trim()) {
      res.writeHead(400, { "Content-Type": "application/json" });
      return res.end(JSON.stringify({ error: "Message is required" }));
    }

    const upstream = await fetch(`${UPSTREAM}/chat`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ message: data.message }),
      signal: AbortSignal.timeout(60000)
    });

    const responseText = await upstream.text();

    res.writeHead(upstream.status, {
      "Content-Type": upstream.headers.get("content-type") || "application/json"
    });

    return res.end(responseText);
  } catch (error) {
    console.error(error);

    res.writeHead(502, { "Content-Type": "application/json" });
    return res.end(JSON.stringify({
      error: "Upstream connection failed"
    }));
  }
});

server.listen(PORT, "0.0.0.0", () => {
  console.log(`LumaAI proxy running on port ${PORT}`);
});
              
