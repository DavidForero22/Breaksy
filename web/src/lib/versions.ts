import raw from "../../../version.json";
import type { Lang } from "../content";

type Changes = string[] | Partial<Record<Lang, string[]>>;
interface RawVersion { version: number | string; date: string; changes: Changes }

export interface Version { version: string; date: Date; changes: string[] }

// version.json guarda las fechas como MM/DD/YYYY.
function parseDate(s: string): Date {
  const [m, d, y] = s.split("/").map(Number);
  return new Date(y, m - 1, d);
}

function pickChanges(c: Changes, lang: Lang): string[] {
  if (Array.isArray(c)) return c;
  return c[lang] ?? c.en ?? c.es ?? [];
}

export function getVersions(lang: Lang): Version[] {
  return (raw as RawVersion[])
    .map((v) => ({
      version: typeof v.version === "number" ? v.version.toFixed(1) : String(v.version),
      date: parseDate(v.date),
      changes: pickChanges(v.changes, lang),
    }))
    .sort((a, b) => b.date.getTime() - a.date.getTime());
}

export function latestVersion(lang: Lang): Version {
  return getVersions(lang)[0];
}
