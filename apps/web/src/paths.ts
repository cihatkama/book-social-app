import type { Language } from "@book-social/i18n";

/** Address words per language: /tr/kitap/… and /en/book/… open the same page. */
export const slugs: Record<Language, { search: string; work: string; author: string }> = {
  tr: { search: "ara", work: "kitap", author: "yazar" },
  en: { search: "search", work: "book", author: "author" },
};

export const paths = {
  home: (lang: Language) => `/${lang}`,
  search: (lang: Language, query: string) => `/${lang}/${slugs[lang].search}?${new URLSearchParams({ q: query })}`,
  work: (lang: Language, id: string) => `/${lang}/${slugs[lang].work}/${id}`,
  author: (lang: Language, id: string) => `/${lang}/${slugs[lang].author}/${id}`,
};

/** The address of the current page in another language. */
export function translatePath(pathname: string, from: Language, to: Language): string {
  const [, , slug, ...rest] = pathname.split("/");
  const page = (Object.keys(slugs[from]) as (keyof typeof slugs.en)[]).find((key) => slugs[from][key] === slug);
  return page ? ["", to, slugs[to][page], ...rest].join("/") : paths.home(to);
}
