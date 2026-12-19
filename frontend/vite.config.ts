import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// The API has no CORS setup, so the browser never calls it on another origin.
// In development the Vite server forwards these paths to the API instead
// (in Docker, nginx does the same job: see nginx.conf).
//
// Default: the API from `docker compose up` on port 8080.
// API started from Visual Studio instead? Set API_URL first, e.g.
//   $env:API_URL = "http://localhost:5238"; npm run dev
const apiUrl = process.env.API_URL ?? 'http://localhost:8080'

const toApi = { target: apiUrl, changeOrigin: true, secure: false }

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': toApi,
      '/health': toApi,
      '/swagger': toApi,
    },
  },
})
