// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import raw from "../../../version.json";
import type { Lang } from "../content/docs";

type Changes = string[] | Partial<Record<"es" | "en", string[]>>;
interface RawVersion { version: number | string; date: string; changes: Changes }

export interface Version { version: string; date: Date; changes: string[] }

// version.json guarda las fechas como MM/DD/YYYY.
function parseDate(s: string): Date {
  const [m, d, y] = s.split("/").map(Number);
  return new Date(y, m - 1, d);
}

function pickChanges(c: Changes, lang: Lang): string[] {
  if (Array.isArray(c)) return c;
  return c[lang] ?? c.es ?? c.en ?? [];
}

export function getVersions(lang: Lang = "es"): Version[] {
  return (raw as RawVersion[])
    .map((v) => ({
      version: typeof v.version === "number" ? v.version.toFixed(1) : String(v.version),
      date: parseDate(v.date),
      changes: pickChanges(v.changes, lang),
    }))
    .sort((a, b) => b.date.getTime() - a.date.getTime());
}

export function latestVersion(lang: Lang = "es"): Version {
  return getVersions(lang)[0];
}

export const formatDate = (d: Date, lang: Lang = "es") =>
  d.toLocaleDateString(lang, { day: "numeric", month: "long", year: "numeric" });
