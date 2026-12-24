import { fallbackLanguage, languages } from "@book-social/i18n";
import i18next from "i18next";
import { initReactI18next } from "react-i18next";

void i18next.use(initReactI18next).init({
  resources: Object.fromEntries(
    Object.entries(languages).map(([code, { messages }]) => [code, { translation: messages }]),
  ),
  fallbackLng: fallbackLanguage,
  interpolation: { escapeValue: false }, // React already escapes text.
});

export default i18next;
