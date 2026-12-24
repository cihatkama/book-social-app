import { languageCodes, languages, type Language } from "@book-social/i18n";
import { useEffect } from "react";
import { I18nextProvider, useTranslation } from "react-i18next";
import { Link, Outlet, ScrollRestoration, useLocation } from "react-router";
import i18n from "../i18n";
import { LanguageContext } from "../language";
import { paths, translatePath } from "../paths";

/** The frame around every page. The address decides the language. */
export function Layout({ lang }: { lang: Language }) {
  useEffect(() => {
    document.documentElement.lang = lang;
    void i18n.changeLanguage(lang);
  }, [lang]);

  return (
    <I18nextProvider i18n={i18n}>
      <LanguageContext value={lang}>
        <Header lang={lang} />
        <main id="content" className="page">
          <Outlet />
        </main>
        <ScrollRestoration />
      </LanguageContext>
    </I18nextProvider>
  );
}

function Header({ lang }: { lang: Language }) {
  const { t } = useTranslation(undefined, { lng: lang });
  const { pathname, search } = useLocation();

  return (
    <header className="site-header">
      <a href="#content" className="skip-link">
        {t("nav.skipToContent")}
      </a>
      <Link to={paths.home(lang)} className="brand">
        {t("app.name")}
      </Link>
      <nav aria-label={t("nav.language")} className="languages">
        {languageCodes.map((code) => (
          <Link
            key={code}
            to={translatePath(pathname, lang, code) + search}
            lang={code}
            aria-current={code === lang ? "true" : undefined}
          >
            {languages[code].name}
          </Link>
        ))}
      </nav>
    </header>
  );
}
