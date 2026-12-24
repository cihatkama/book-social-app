import { SearchBox } from "../components/SearchBox";
import { useLanguage } from "../language";

export function HomePage() {
  const { t } = useLanguage();
  return (
    <section className="hero">
      <title>{t("app.name")}</title>
      <h1>{t("app.tagline")}</h1>
      <SearchBox />
    </section>
  );
}
