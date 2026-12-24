import en from "../locales/en/common.json" with { type: "json" };
import tr from "../locales/tr/common.json" with { type: "json" };

/** Released languages. To add one: add its file under locales/, then list it here. */
export const languages = {
  tr: { name: "Türkçe", messages: tr },
  en: { name: "English", messages: en },
} as const;

export type Language = keyof typeof languages;

export const languageCodes = Object.keys(languages) as Language[];
export const fallbackLanguage: Language = "en";

export function isLanguage(value: string | undefined): value is Language {
  return value !== undefined && Object.hasOwn(languages, value);
}

/** Picks the first supported language from the browser's or phone's preferences. */
export function detectLanguage(preferences: readonly string[]): Language {
  for (const preference of preferences) {
    const code = preference.toLowerCase().split("-")[0];
    if (isLanguage(code)) return code;
  }
  return fallbackLanguage;
}
