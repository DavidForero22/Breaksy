import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { BrowserRouter } from "react-router-dom";
import "@fontsource-variable/bricolage-grotesque/opsz.css";
import "@fontsource-variable/figtree/index.css";
import "@fontsource/patrick-hand/400.css";
import "./styles/tokens.css";
import "./styles/base.css";
import "./styles/notebook.css";
import "./styles/docs.css";
import { App } from "./app/App";
import { PrefsProvider } from "./app/prefs";

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <BrowserRouter>
      <PrefsProvider>
        <App />
      </PrefsProvider>
    </BrowserRouter>
  </StrictMode>,
);
