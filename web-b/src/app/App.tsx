import { Route, Routes } from "react-router-dom";
import { Home } from "../pages/Home";
import { More } from "../pages/More";
import { NotFound } from "../pages/NotFound";
import { WhyRest } from "../pages/WhyRest";
import { Layout } from "./Layout";

export function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<Home />} />
        <Route path="por-que-descansar" element={<WhyRest />} />
        <Route path="saber-mas" element={<More />} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  );
}
