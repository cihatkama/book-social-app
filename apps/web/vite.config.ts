import react from "@vitejs/plugin-react";
import { defineConfig } from "vitest/config";

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    // During development the browser talks only to Vite, which forwards API calls to .NET.
    proxy: { "/api": "http://localhost:5080" },
  },
  test: { environment: "jsdom", setupFiles: "./src/test-setup.ts" },
});
