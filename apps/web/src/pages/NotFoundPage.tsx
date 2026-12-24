import { Link } from "react-router";
import { useLanguage } from "../language";
import { paths } from "../paths";

export function NotFoundPage() {
  const { lang, t } = useLanguage();
  return (
    <>
      <title>{t("app.name")}</title>
      <h1>{t("errors.page_not_found")}</h1>
      <Link to={paths.home(lang)}>{t("status.backHome")}</Link>
    </>
  );
}
