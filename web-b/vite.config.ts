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
