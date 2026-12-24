import type { WorkSummary } from "@book-social/api-client";
import { Link } from "react-router";
import { useLanguage } from "../language";
import { paths } from "../paths";
import { Cover } from "./Cover";

export function WorkList({ works }: { works: WorkSummary[] }) {
  const { lang } = useLanguage();

  return (
    <ul className="work-list">
      {works.map((work) => (
        <li key={work.id}>
          <Link to={paths.work(lang, work.id)} className="work-row">
            <Cover title={work.title} author={work.authors[0]?.name} url={work.coverUrl} />
            <span className="work-text">
              <strong>{work.title}</strong>
              <span>{work.authors.map((author) => author.name).join(", ")}</span>
              {work.firstPublishYear && <span className="muted">{work.firstPublishYear}</span>}
            </span>
          </Link>
        </li>
      ))}
    </ul>
  );
}
