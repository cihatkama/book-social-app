import { useState } from "react";
import { useLanguage } from "../language";

interface CoverProps {
  title: string;
  author?: string;
  url: string | null;
}

/** The book's cover, or a drawn one with its title when there is no image or it fails to load. */
export function Cover({ title, author, url }: CoverProps) {
  const { t } = useLanguage();
  const [failedUrl, setFailedUrl] = useState<string>();

  if (url && url !== failedUrl) {
    return (
      <img
        className="cover"
        src={url}
        alt={t("work.coverAlt", { title })}
        loading="lazy"
        onError={() => setFailedUrl(url)}
      />
    );
  }

  return (
    <div className="cover cover-drawn" data-tone={toneOf(title)} aria-hidden="true">
      <span>{title}</span>
      {author && <small>{author}</small>}
    </div>
  );
}

/** The same title always gets the same color. */
function toneOf(title: string): number {
  let sum = 0;
  for (const char of title) sum += char.codePointAt(0)!;
  return sum % 5;
}
