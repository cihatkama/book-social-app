import { cleanup } from "@testing-library/react";
import { afterEach } from "vitest";
import "./i18n";

window.scrollTo = () => {};
afterEach(cleanup);
