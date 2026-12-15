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
import { DocsSkeleton } from "../components/DocsSkeleton";
import { Layout } from "./Layout";
import { usePrefs } from "./prefs";

// La documentación (y sus textos) van en un archivo aparte. Suele llegar en
// milisegundos: la espera mínima evita que el esqueleto sea solo un parpadeo.
const SKELETON_MS = 600;
const Docs = lazy(() =>
  Promise.all([import("../pages/Docs"), new Promise((done) => setTimeout(done, SKELETON_MS))]).then(([page]) => page),
);

// /docs, /docs/<idioma> y /docs/<documento> completan lo que falta con el
// idioma elegido y la guía de usuario.
function DocsStart() {
  const { part } = useParams();
  const { lang } = usePrefs();
  const { hash } = useLocation();
  const path = part === "es" || part === "en" ? `${part}/user-guide` : `${lang}/${part ?? "user-guide"}`;
  // La redirección espera a que acabe la animación de entrada: que no se vea vacío.
  return <><Navigate to={`/docs/${path}${hash}`} replace /><DocsSkeleton /></>;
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
        <Route path="docs/:part" element={<DocsStart />} />
        <Route path="docs/:lang/:slug" element={<Suspense fallback={<DocsSkeleton />}><Docs /></Suspense>} />
        {/* La antigua página de salud visual vive ahora dentro de Investigación. */}
        <Route path="por-que-descansar" element={<Navigate to="/investigacion#molestias" replace />} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  );
}
