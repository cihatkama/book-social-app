import { detectLanguage, languageCodes } from "@book-social/i18n";
import { Navigate, type RouteObject } from "react-router";
import { Layout } from "./components/Layout";
import { AuthorPage } from "./pages/AuthorPage";
import { HomePage } from "./pages/HomePage";
import { NotFoundPage } from "./pages/NotFoundPage";
import { SearchPage } from "./pages/SearchPage";
import { WorkPage } from "./pages/WorkPage";
import { slugs } from "./paths";

export const routes: RouteObject[] = [
  ...languageCodes.map((lang) => ({
    path: lang,
    element: <Layout lang={lang} />,
    children: [
      { index: true, element: <HomePage /> },
      { path: slugs[lang].search, element: <SearchPage /> },
      { path: `${slugs[lang].work}/:id`, element: <WorkPage /> },
      { path: `${slugs[lang].author}/:id`, element: <AuthorPage /> },
      { path: "*", element: <NotFoundPage /> },
    ],
  })),
  { path: "*", element: <Navigate to={`/${detectLanguage(navigator.languages)}`} replace /> },
];
