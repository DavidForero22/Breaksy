// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Diseño B («Mirar lejos»). Vive junto a web/ para poder compararlos:
// corre en otro puerto y se despliega por separado.
// Lee ../version.json directamente desde el repositorio: no se copia.
export default defineConfig({
  plugins: [react()],
  server: { port: 5174, fs: { allow: [".."] } },
  preview: { port: 4174 },
  optimizeDeps: { entries: ["index.html"] },
});
