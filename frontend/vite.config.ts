import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";
import { VitePWA } from "vite-plugin-pwa";

export default defineConfig({
  plugins: [
    react(),
    VitePWA({
      registerType: "autoUpdate",
      devOptions: { enabled: false },
      manifest: {
        name: "Zerinho",
        short_name: "Zerinho",
        description: "Organize e divida despesas de qualquer evento com seus amigos.",
        theme_color: "#2E7D6B",
        background_color: "#F7F8FA",
        display: "standalone",
        start_url: "/",
        icons: [],
      },
      workbox: {
        navigateFallbackDenylist: [/^\/api/],
        runtimeCaching: [
          {
            urlPattern: ({ request, url }) => request.method === "GET" && url.pathname.startsWith("/api"),
            handler: "NetworkFirst",
            options: {
              cacheName: "api-get-cache",
              networkTimeoutSeconds: 5,
              cacheableResponse: { statuses: [0, 200] },
            },
          },
          {
            urlPattern: ({ request, url }) =>
              request.method === "POST" && /\/trips\/[^/]+\/expenses/.test(url.pathname),
            method: "POST",
            handler: "NetworkOnly",
            options: {
              backgroundSync: {
                name: "expense-mutations-queue",
                options: { maxRetentionTime: 24 * 60 },
              },
            },
          },
          {
            urlPattern: ({ request, url }) => request.method === "PUT" && /\/expenses\/[^/]+$/.test(url.pathname),
            method: "PUT",
            handler: "NetworkOnly",
            options: {
              backgroundSync: {
                name: "expense-mutations-queue",
                options: { maxRetentionTime: 24 * 60 },
              },
            },
          },
          {
            urlPattern: ({ request, url }) => request.method === "DELETE" && /\/expenses\/[^/]+$/.test(url.pathname),
            method: "DELETE",
            handler: "NetworkOnly",
            options: {
              backgroundSync: {
                name: "expense-mutations-queue",
                options: { maxRetentionTime: 24 * 60 },
              },
            },
          },
        ],
      },
    }),
  ],
  server: {
    port: 5173,
  },
  optimizeDeps: {
    // Pré-otimiza essas dependências no boot do dev server. Sem isso, o Vite só as
    // descobre na primeira vez que uma página que as importa é carregada (ex.: Dashboard,
    // exportação de PDF) e força um reload automático da aba nesse momento — o que pode
    // abandonar uma requisição em andamento se o usuário estiver no meio de um fluxo
    // (ex.: aceitando um convite por e-mail logo após se cadastrar).
    include: ["jspdf", "jspdf-autotable", "@mui/x-charts/BarChart", "@mui/x-charts/PieChart"],
  },
});
