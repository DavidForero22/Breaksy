// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { defineConfig, type Plugin } from "vite";
import react from "@vitejs/plugin-react";

// Pide las fuentes principales desde el HTML, a la vez que el JavaScript. Sus nombres llevan
// un hash, así que las etiquetas se añaden al compilar.
const preloadFonts: Plugin = {
  name: "preload-fonts",
  transformIndexHtml: (_html, ctx) =>
    Object.keys(ctx.bundle ?? {})
      .filter((file) => /(bricolage-grotesque-latin-opsz|figtree-latin-wght)-normal.*\.woff2$/.test(file))
      .map((file) => ({
        tag: "link",
        attrs: { rel: "preload", as: "font", type: "font/woff2", href: `/${file}`, crossorigin: "" },
        injectTo: "head" as const,
      })),
};

// Lee ../version.json directamente desde el repositorio: no se copia.
export default defineConfig({
  plugins: [react(), preloadFonts],
  server: { port: 5173, fs: { allow: [".."] } },
  optimizeDeps: { entries: ["index.html"] },
});
