import createClient from "openapi-fetch";
import type { components, paths } from "./schema";

export type WorkSummary = components["schemas"]["WorkSummaryDto"];
export type WorkDetail = components["schemas"]["WorkDetailDto"];
export type AuthorDetail = components["schemas"]["AuthorDetailDto"];
export type AuthorRef = components["schemas"]["AuthorDto"];

/** The API answers errors with a stable code. The text shown to people is translated in the app. */
export class ApiError extends Error {
  constructor(
    readonly status: number,
    readonly code: string,
  ) {
    super(code);
  }
}

export function createApi(baseUrl: string) {
  const http = createClient<paths>({ baseUrl, fetch: (request) => fetch(request) });

  async function unwrap<T>(request: Promise<{ data?: T; error?: unknown; response: Response }>): Promise<T> {
    const { data, error, response } = await request;
    if (data !== undefined) return data;
    const code = (error as { code?: string } | undefined)?.code ?? "unknown";
    throw new ApiError(response.status, code);
  }

  return {
    searchWorks: (q: string, lang: string, signal?: AbortSignal) =>
      unwrap(http.GET("/api/v1/search/works", { params: { query: { q, lang } }, signal })),
    searchAuthors: (q: string, lang: string, signal?: AbortSignal) =>
      unwrap(http.GET("/api/v1/search/authors", { params: { query: { q, lang } }, signal })),
    getWork: (id: string, lang: string, signal?: AbortSignal) =>
      unwrap(http.GET("/api/v1/works/{id}", { params: { path: { id }, query: { lang } }, signal })),
    getAuthor: (id: string, lang: string, signal?: AbortSignal) =>
      unwrap(http.GET("/api/v1/authors/{id}", { params: { path: { id }, query: { lang } }, signal })),
  };
}
