import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      "/api/orders": {
        target: "https://localhost:7009",
        changeOrigin: true,
        secure: false,
      },
      "/api/dishes": {
        target: "https://localhost:7148",
        changeOrigin: true,
        secure: false,
      },
    },
  },
});
