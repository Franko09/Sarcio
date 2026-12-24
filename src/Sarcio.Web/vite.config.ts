import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // Send API calls to Sarcio.Api (its "http" launch profile), so no CORS setup is needed in development.
    // Set SARCIO_API_URL to use an API running elsewhere.
    proxy: {
      '/api': process.env.SARCIO_API_URL ?? 'http://localhost:5136',
    },
  },
})
