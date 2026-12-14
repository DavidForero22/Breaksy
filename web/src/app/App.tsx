// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Navigate, Route, Routes } from "react-router-dom";
import { Downloads } from "../pages/Downloads";
import { Home } from "../pages/Home";
import { More } from "../pages/More";
import { NotFound } from "../pages/NotFound";
import { Personalization } from "../pages/Personalization";
import { Research } from "../pages/Research";
import { Layout } from "./Layout";

export function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<Home />} />
        <Route path="personalizacion" element={<Personalization />} />
        <Route path="investigacion" element={<Research />} />
        <Route path="saber-mas" element={<More />} />
        <Route path="descargas" element={<Downloads />} />
        {/* La antigua página de salud visual vive ahora dentro de Investigación. */}
        <Route path="por-que-descansar" element={<Navigate to="/investigacion#molestias" replace />} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  );
}
