import { useContent } from "../content";
import { links } from "../lib/links";
import { latestVersion } from "../lib/versions";
import { Icon } from "./Icon";

export function DownloadButton() {
  const t = useContent();
  return (
    <a className="btn" href={links.installer}>
      <Icon name="download" />
      {t.download.button}
    </a>
  );
}

export function DownloadActions() {
  const t = useContent();
  const v = latestVersion(t.lang);
  return (
    <>
      <div className="actions">
        <DownloadButton />
        <span className="meta">{t.download.meta(v.version)}</span>
      </div>
      <p>{t.download.portable}</p>
    </>
  );
}
