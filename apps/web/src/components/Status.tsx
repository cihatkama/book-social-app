import { ApiError } from "@book-social/api-client";
import { useLanguage } from "../language";

export function Loading() {
  const { t } = useLanguage();
  return (
    <p role="status" className="muted">
      {t("status.loading")}
    </p>
  );
}

export function ErrorMessage({ error, onRetry }: { error: Error; onRetry: () => void }) {
  const { t } = useLanguage();
  const code = error instanceof ApiError ? error.code : "unknown";
  const canRetry = !(error instanceof ApiError) || error.status >= 500;

  return (
    <div role="alert" className="notice">
      <p>{t([`errors.${code}`, "errors.unknown"])}</p>
      {canRetry && (
        <button type="button" onClick={onRetry}>
          {t("status.retry")}
        </button>
      )}
    </div>
  );
}
