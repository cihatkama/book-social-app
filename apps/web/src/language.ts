import type { Language } from "@book-social/i18n";
import { createContext, useContext } from "react";
import { useTranslation } from "react-i18next";

export const LanguageContext = createContext<Language>("en");

/** The page's language and its text function: const { lang, t } = useLanguage(); */
export function useLanguage() {
  const lang = useContext(LanguageContext);
  const { t } = useTranslation(undefined, { lng: lang });
  return { lang, t };
}
