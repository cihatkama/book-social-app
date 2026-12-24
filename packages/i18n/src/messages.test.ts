import { describe, expect, it } from "vitest";
import { detectLanguage, fallbackLanguage, languageCodes, languages } from "./index";

type Tree = { [key: string]: string | Tree };

function flatten(tree: Tree, prefix = ""): Map<string, string> {
  return new Map(
    Object.entries(tree).flatMap(([key, value]) =>
      typeof value === "string" ? [[prefix + key, value] as const] : [...flatten(value, `${prefix}${key}.`)],
    ),
  );
}

const pluralSuffix = /_(zero|one|two|few|many|other)$/;
const baseKeys = (messages: Map<string, string>) =>
  [...new Set([...messages.keys()].map((key) => key.replace(pluralSuffix, "")))].sort();
const variables = (text: string) => (text.match(/{{\w+}}/g) ?? []).sort();

const reference = flatten(languages[fallbackLanguage].messages);

describe.each(languageCodes)("%s messages", (code) => {
  const messages = flatten(languages[code].messages);

  it("has every key and nothing extra", () => expect(baseKeys(messages)).toEqual(baseKeys(reference)));

  it("has no empty text", () => expect([...messages].filter(([, text]) => !text.trim())).toEqual([]));

  it("has every plural form its language needs", () => {
    const forms = new Intl.PluralRules(code).resolvedOptions().pluralCategories;
    const plurals = [...messages.keys()].filter((key) => pluralSuffix.test(key)).map((key) => key.replace(pluralSuffix, ""));
    for (const key of new Set(plurals)) for (const form of forms) expect(messages.has(`${key}_${form}`), `${key}_${form}`).toBe(true);
  });

  it("uses the same variables as the reference language", () => {
    for (const [key, text] of messages) {
      const original = reference.get(key);
      if (original) expect(variables(text), key).toEqual(variables(original));
    }
  });
});

describe("detectLanguage", () => {
  it("uses the first supported preference", () => expect(detectLanguage(["de-DE", "tr-TR", "en"])).toBe("tr"));
  it("falls back to English", () => expect(detectLanguage(["ja"])).toBe("en"));
});
