# pdf-engine-dotnet

**pdf-engine-dotnet** is a **.NET 10 Minimal API** designed to generate **PDF documents from web pages**, whether public or authenticated, including **dynamic, JavaScript-driven content** such as SPAs built with **Angular, React, Vue**, and similar frameworks.

The API uses **Puppeteer with headless Chromium** to ensure pixel-perfect rendering and full JavaScript execution before exporting the page to PDF.

---

## ✨ Key Features

- ✅ Generate PDFs from:
  - Public URLs
  - Authenticated URLs (headers, cookies, tokens)
  - Static HTML pages
  - Dynamic JavaScript-rendered content
  - Single Page Applications (SPA)
- ✅ Full JavaScript execution before rendering
- ✅ Authentication support (headers, cookies)
- ✅ PDF layout control (page size, margins, orientation)
- ✅ Lightweight architecture using **ASP.NET Minimal API**
- ✅ Chromium headless rendering via **Puppeteer**

---

## 🧱 Architecture (Initial Overview)

```text
pdf-engine-dotnet/
 ├─ src/
 │   ├─ PdfEngine.Api              # .NET 10 Minimal API
 │   ├─ PdfEngine.Core             # Domain models and contracts
 │   ├─ PdfEngine.Rendering        # Puppeteer / Chromium integration
 ├─ docs/
 └─ README.md
