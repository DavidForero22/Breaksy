// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Lee ../version.json directamente desde el repositorio: no se copia.
export default defineConfig({
  plugins: [react()],
  server: { port: 5173, fs: { allow: [".."] } },
  optimizeDeps: { entries: ["index.html"] },
});
