import { Navigate, Route, Routes } from "react-router-dom";
import { Downloads } from "../pages/Downloads";
import { Home } from "../pages/Home";
import { More } from "../pages/More";
import { NotFound } from "../pages/NotFound";
import { Personalization } from "../pages/Personalization";
import { Layout } from "./Layout";

export function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<Home />} />
        <Route path="personalizacion" element={<Personalization />} />
        <Route path="saber-mas" element={<More />} />
        <Route path="descargas" element={<Downloads />} />
        {/* La antigua página de salud visual vive ahora dentro de Saber más. */}
        <Route path="por-que-descansar" element={<Navigate to="/saber-mas#molestias" replace />} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  );
}
