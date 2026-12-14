// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { lazy, Suspense } from "react";
import { Navigate, Route, Routes, useLocation, useParams } from "react-router-dom";
import { Downloads } from "../pages/Downloads";
import { Home } from "../pages/Home";
import { More } from "../pages/More";
import { NotFound } from "../pages/NotFound";
import { Personalization } from "../pages/Personalization";
import { Research } from "../pages/Research";
import { storage } from "../lib/storage";
import { Layout } from "./Layout";

// La documentación (y sus textos) van en un archivo aparte.
const Docs = lazy(() => import("../pages/Docs"));

// /docs y /docs/<idioma> abren la guía de usuario en el último idioma usado.
function DocsStart() {
  const { lang } = useParams();
  const { hash } = useLocation();
  const chosen = lang ?? storage.get("breaksy.docsLang");
  return <Navigate to={`/docs/${chosen === "en" ? "en" : "es"}/user-guide${hash}`} replace />;
}

export function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<Home />} />
        <Route path="personalizacion" element={<Personalization />} />
        <Route path="investigacion" element={<Research />} />
        <Route path="saber-mas" element={<More />} />
        <Route path="descargas" element={<Downloads />} />
        <Route path="docs" element={<DocsStart />} />
        <Route path="docs/:lang" element={<DocsStart />} />
        <Route path="docs/:lang/:slug" element={<Suspense fallback={null}><Docs /></Suspense>} />
        {/* La antigua página de salud visual vive ahora dentro de Investigación. */}
        <Route path="por-que-descansar" element={<Navigate to="/investigacion#molestias" replace />} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  );
}
