import { useId, type FormEvent } from "react";
import { useNavigate } from "react-router";
import { useLanguage } from "../language";
import { paths } from "../paths";

export function SearchBox({ initialQuery = "" }: { initialQuery?: string }) {
  const { lang, t } = useLanguage();
  const navigate = useNavigate();
  const id = useId();

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const query = String(new FormData(event.currentTarget).get("q")).trim();
    if (query) void navigate(paths.search(lang, query));
  }

  return (
    <form role="search" className="search-box" onSubmit={submit}>
      <label htmlFor={id} className="visually-hidden">
        {t("search.label")}
      </label>
      {/* The key resets the field when the address changes, for example with the back button. */}
      <input
        key={initialQuery}
        id={id}
        name="q"
        type="search"
        defaultValue={initialQuery}
        placeholder={t("search.placeholder")}
        maxLength={200}
        autoComplete="off"
      />
      <button type="submit">{t("search.submit")}</button>
    </form>
  );
}
