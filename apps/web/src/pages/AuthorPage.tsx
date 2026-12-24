import { useQuery } from "@tanstack/react-query";
import { useParams } from "react-router";
import { api } from "../api";
import { ErrorMessage, Loading } from "../components/Status";
import { WorkList } from "../components/WorkList";
import { useLanguage } from "../language";

export function AuthorPage() {
  const { lang, t } = useLanguage();
  const { id = "" } = useParams();
  const author = useQuery({
    queryKey: ["author", id, lang],
    queryFn: ({ signal }) => api.getAuthor(id, lang, signal),
  });

  if (author.isPending) return <Loading />;
  if (author.error) return <ErrorMessage error={author.error} onRetry={() => void author.refetch()} />;

  return (
    <>
      <title>{`${author.data.name} · ${t("app.name")}`}</title>
      <h1>{author.data.name}</h1>
      <h2>{t("author.works")}</h2>
      {author.data.works.length > 0 ? <WorkList works={author.data.works} /> : <p>{t("author.noWorks")}</p>}
    </>
  );
}
