import { lazy, Suspense } from "react";
import { Navigate, Route, Routes } from "react-router-dom";
import { Home } from "../pages/Home";
import { More } from "../pages/More";
import { NotFound } from "../pages/NotFound";
import { docs } from "../docs/registry";
import { Layout } from "./Layout";

// La documentación (markdown + diagramas) solo se descarga al entrar en ella.
const Docs = lazy(() => import("../pages/Docs").then((m) => ({ default: m.Docs })));

export function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<Home />} />
        <Route path="saber-mas" element={<More />} />
        <Route path="docs" element={<Navigate to={`/docs/${docs[0].slug}`} replace />} />
        <Route path="docs/:slug" element={<Suspense fallback={<div className="doc-loading" />}><Docs /></Suspense>} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  );
}
