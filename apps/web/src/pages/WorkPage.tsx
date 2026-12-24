import { useQuery } from "@tanstack/react-query";
import { Link, useParams } from "react-router";
import { api } from "../api";
import { Cover } from "../components/Cover";
import { ErrorMessage, Loading } from "../components/Status";
import { useLanguage } from "../language";
import { paths } from "../paths";

export function WorkPage() {
  const { lang, t } = useLanguage();
  const { id = "" } = useParams();
  const work = useQuery({
    queryKey: ["work", id, lang],
    queryFn: ({ signal }) => api.getWork(id, lang, signal),
  });

  if (work.isPending) return <Loading />;
  if (work.error) return <ErrorMessage error={work.error} onRetry={() => void work.refetch()} />;

  const { title, originalTitle, authors, coverUrl, firstPublishYear, editions } = work.data;
  const languageName = new Intl.DisplayNames([lang], { type: "language" });

  return (
    <article>
      <title>{`${title} · ${t("app.name")}`}</title>
      <div className="work-head">
        <Cover title={title} author={authors[0]?.name} url={coverUrl} />
        <div>
          <h1>{title}</h1>
          {authors.length > 0 && (
            <p>
              {t("work.by")}{" "}
              {authors.map((author, index) => (
                <span key={author.id}>
                  {index > 0 && ", "}
                  <Link to={paths.author(lang, author.id)}>{author.name}</Link>
                </span>
              ))}
            </p>
          )}
          <dl className="facts">
            {originalTitle !== title && (
              <>
                <dt>{t("work.originalTitle")}</dt>
                <dd>{originalTitle}</dd>
              </>
            )}
            {firstPublishYear && (
              <>
                <dt>{t("work.firstPublished")}</dt>
                <dd>{firstPublishYear}</dd>
              </>
            )}
          </dl>
        </div>
      </div>

      {editions.length > 0 && (
        <section>
          <h2>{t("work.editions")}</h2>
          <ul className="edition-list">
            {editions.map((edition) => (
              <li key={edition.id}>
                <strong>{edition.title}</strong>
                <dl className="facts">
                  <dt>{t("work.language")}</dt>
                  <dd>{edition.language ? languageName.of(edition.language) : t("work.unknown")}</dd>
                  <dt>{t("work.publisher")}</dt>
                  <dd>{edition.publisher ?? t("work.unknown")}</dd>
                  <dt>{t("work.isbn")}</dt>
                  <dd>{edition.isbn13 ?? t("work.unknown")}</dd>
                </dl>
              </li>
            ))}
          </ul>
        </section>
      )}
    </article>
  );
}
