import http from "node:http";

const PORT = process.env.PORT || 3000;
const UPSTREAM = "https://lumaai-api.djdhhfjfjf887.workers.dev";
const MAX_BODY = 65536;
const MAX_HISTORY = 12;
const MAX_TEXT = 4000;

function cleanHistory(value) {
  if (!Array.isArray(value)) return [];

  return value
    .filter(item =>
      item &&
      (item.role === "user" || item.role === "assistant") &&
      typeof item.content === "string"
    )
    .slice(-MAX_HISTORY)
    .map(item => ({
      role: item.role,
      content: item.content.slice(0, MAX_TEXT)
    }));
}

const server = http.createServer(async (req, res) => {
  res.setHeader("Access-Control-Allow-Origin", "*");
  res.setHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
  res.setHeader("Access-Control-Allow-Headers", "Content-Type");

  if (req.method === "OPTIONS") {
    res.writeHead(204);
    return res.end();
  }

  if (req.method === "GET" && req.url === "/health") {
    res.writeHead(200, { "Content-Type": "application/json; charset=utf-8" });
    return res.end(JSON.stringify({
      ok: true,
      service: "LumaAI Compatibility Proxy",
      version: "1.1.0"
    }));
  }

  if (req.method !== "POST" || req.url !== "/chat") {
    res.writeHead(404, { "Content-Type": "application/json; charset=utf-8" });
    return res.end(JSON.stringify({ error: "Not found" }));
  }

  try {
    let body = "";

    for await (const chunk of req) {
      body += chunk.toString("utf8");

      if (body.length > MAX_BODY) {
        res.writeHead(413, { "Content-Type": "application/json; charset=utf-8" });
        return res.end(JSON.stringify({ error: "Request too large" }));
      }
    }

    const data = JSON.parse(body);

    if (typeof data.message !== "string" || !data.message.trim()) {
      res.writeHead(400, { "Content-Type": "application/json; charset=utf-8" });
      return res.end(JSON.stringify({ error: "Message is required" }));
    }

    const payload = {
      message: data.message.trim().slice(0, MAX_TEXT),
      history: cleanHistory(data.history)
    };

    const upstream = await fetch(`${UPSTREAM}/chat`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload),
      signal: AbortSignal.timeout(60000)
    });

    const responseText = await upstream.text();

    res.writeHead(upstream.status, {
      "Content-Type": upstream.headers.get("content-type") || "application/json; charset=utf-8"
    });

    return res.end(responseText);
  } catch (error) {
    console.error("LumaAI proxy error:", error.message);

    res.writeHead(502, { "Content-Type": "application/json; charset=utf-8" });
    return res.end(JSON.stringify({
      error: "Upstream connection failed"
    }));
  }
});

server.listen(PORT, "0.0.0.0", () => {
  console.log(`LumaAI proxy running on port ${PORT}`);
});
