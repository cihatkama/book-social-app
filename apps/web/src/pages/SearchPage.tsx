import { useQuery } from "@tanstack/react-query";
import { Link, useSearchParams } from "react-router";
import { api } from "../api";
import { SearchBox } from "../components/SearchBox";
import { ErrorMessage, Loading } from "../components/Status";
import { WorkList } from "../components/WorkList";
import { useLanguage } from "../language";
import { paths } from "../paths";

export function SearchPage() {
  const { lang, t } = useLanguage();
  const [params] = useSearchParams();
  const query = params.get("q")?.trim() ?? "";

  // Works first: that search also brings the authors into our catalog.
  const works = useQuery({
    queryKey: ["search", "works", query, lang],
    queryFn: ({ signal }) => api.searchWorks(query, lang, signal),
    enabled: query !== "",
  });
  const authors = useQuery({
    queryKey: ["search", "authors", query, lang],
    queryFn: ({ signal }) => api.searchAuthors(query, lang, signal),
    enabled: works.isSuccess,
  });

  return (
    <>
      <title>{`${query || t("search.submit")} · ${t("app.name")}`}</title>
      <SearchBox initialQuery={query} />
      {query && <h1>{t("search.resultsFor", { query })}</h1>}

      {works.isLoading && <Loading />}
      {works.error && <ErrorMessage error={works.error} onRetry={() => void works.refetch()} />}
      {works.data?.isPartial && (
        <p role="status" className="notice">
          {t("search.partial")}
        </p>
      )}

      {authors.data && authors.data.items.length > 0 && (
        <section>
          <h2>{t("search.authors")}</h2>
          <ul className="author-list">
            {authors.data.items.slice(0, 5).map((author) => (
              <li key={author.id}>
                <Link to={paths.author(lang, author.id)}>{author.name}</Link>
              </li>
            ))}
          </ul>
        </section>
      )}

      {works.data && works.data.items.length > 0 && (
        <section>
          <h2>
            {t("search.works")} <small className="muted">{t("search.count", { count: works.data.items.length })}</small>
          </h2>
          <WorkList works={works.data.items} />
        </section>
      )}
      {works.data?.items.length === 0 && !works.data.isPartial && <p>{t("search.empty")}</p>}
    </>
  );
}
