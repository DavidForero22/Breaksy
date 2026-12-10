import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// La web lee los .md de ../docs, ../version.json y las imágenes de
// ../assets directamente desde el repositorio: no se copian.
export default defineConfig({
  plugins: [react()],
  server: { fs: { allow: [".."] } },
  // design/ guarda la exploración visual en HTML suelto: no forma parte del sitio.
  optimizeDeps: { entries: ["index.html"] },
});
