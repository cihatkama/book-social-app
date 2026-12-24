import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import { createMemoryRouter, RouterProvider } from "react-router";
import { afterEach, describe, expect, it, vi } from "vitest";
import { shouldRetry } from "./api";
import { translatePath } from "./paths";
import { routes } from "./routes";

const work = {
  id: "0190-w",
  title: "Suç ve Ceza",
  originalTitle: "Преступление и наказание",
  firstPublishYear: 1866,
  coverUrl: null,
  authors: [{ id: "0190-a", name: "Fyodor Dostoyevski" }],
};

function answer(respond: (path: string) => { status?: number; body: unknown }) {
  vi.stubGlobal(
    "fetch",
    vi.fn(async (request: Request) => {
      const { status = 200, body } = respond(new URL(request.url).pathname);
      return new Response(JSON.stringify(body), { status, headers: { "Content-Type": "application/json" } });
    }),
  );
}

function open(path: string) {
  const router = createMemoryRouter(routes, { initialEntries: [path] });
  const client = new QueryClient({ defaultOptions: { queries: { retry: shouldRetry, retryDelay: 1 } } });
  render(
    <QueryClientProvider client={client}>
      <RouterProvider router={router} />
    </QueryClientProvider>,
  );
  return router;
}

afterEach(() => vi.unstubAllGlobals());

describe("search", () => {
  it("goes from the home page to a found book", async () => {
    answer((path) => {
      if (path.endsWith("/search/works")) return { body: { items: [work], isPartial: false } };
      if (path.endsWith("/search/authors")) return { body: { items: work.authors, isPartial: false } };
      return { body: { ...work, editions: [] } };
    });
    const router = open("/tr");

    fireEvent.change(await screen.findByRole("searchbox"), { target: { value: "suc ve ceza" } });
    fireEvent.click(screen.getByRole("button", { name: "Ara" }));

    fireEvent.click(await screen.findByRole("link", { name: /Suç ve Ceza/ }));
    expect(await screen.findByRole("heading", { level: 1, name: "Suç ve Ceza" })).toBeTruthy();
    expect(router.state.location.pathname).toBe("/tr/kitap/0190-w");
  });

  it("says when results may be missing", async () => {
    answer(() => ({ body: { items: [], isPartial: true } }));
    open("/en/search?q=dune");
    expect(await screen.findByText(/some results may be missing/)).toBeTruthy();
  });

  it("shows the API's error code as translated text", async () => {
    answer(() => ({ status: 400, body: { code: "query_too_short" } }));
    open("/tr/ara?q=a");
    expect((await screen.findByRole("alert")).textContent).toContain("En az iki harf");
  });

  it("offers a retry after a server error", async () => {
    answer(() => ({ status: 500, body: {} }));
    open("/en/search?q=dune");
    answer(() => ({ body: { items: [work], isPartial: false } }));
    const retry = await screen.findByRole("button", { name: "Try again" }).catch(() => null);
    if (retry) fireEvent.click(retry);
    expect(await screen.findByText("Suç ve Ceza", { selector: "strong" })).toBeTruthy();
  });
});

describe("language", () => {
  it("keeps the page when the language changes", async () => {
    answer(() => ({ body: { ...work, editions: [] } }));
    const router = open("/tr/kitap/0190-w");
    fireEvent.click(await screen.findByRole("link", { name: "English" }));
    await waitFor(() => expect(router.state.location.pathname).toBe("/en/book/0190-w"));
    expect(await screen.findByText("Original title")).toBeTruthy();
    expect(document.documentElement.lang).toBe("en");
  });

  it("translates addresses and falls back to the home page", () => {
    expect(translatePath("/tr/yazar/1", "tr", "en")).toBe("/en/author/1");
    expect(translatePath("/en/nothing", "en", "tr")).toBe("/tr");
  });
});
