import { ApiError, createApi } from "@book-social/api-client";

// Same address as the page, so requests go to /api/... on our own domain.
export const api = createApi(window.location.origin);

/** A 4xx answer will not change by asking again. Network and server errors get two more tries. */
export function shouldRetry(failures: number, error: Error): boolean {
  if (error instanceof ApiError && error.status < 500) return false;
  return failures < 2;
}
