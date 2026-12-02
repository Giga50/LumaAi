LumaAI conversation history fix

Files:
- index.html -> replace repository root index.html
- compat-proxy/server.js -> replace compat-proxy/server.js
- LumaAI/MainPage.xaml.cs -> replace LumaAI/MainPage.xaml.cs

After updating GitHub:
1. Render should redeploy the compat-proxy service from the repository.
2. GitHub Pages should serve the updated root index.html if Pages is configured for main / root.
3. Rebuild the UWP APPX with the existing GitHub Actions workflow.

The GitHub repository was not changed automatically because the connected GitHub integration returned HTTP 403.
