import ui from '@nuxt/ui/vite';
import vue from '@vitejs/plugin-vue';
import { defineConfig } from 'vite';

// https://vite.dev/config/
export default defineConfig({
  plugins: [
    vue(),
    ui({
      // Today's look: a blue brand on slate greys, and fully rounded controls. Panels and dialogs keep
      // softer corners so they don't turn into pills.
      ui: {
        colors: { primary: 'blue', neutral: 'slate' },
        button: { slots: { base: 'rounded-full' } },
        input: { slots: { base: 'rounded-full' } },
        inputMenu: { slots: { base: 'rounded-full' } },
        select: { slots: { base: 'rounded-full' } },
        selectMenu: { slots: { base: 'rounded-full' } },
        textarea: { slots: { base: 'rounded-2xl' } },
        badge: { slots: { base: 'rounded-full' } },
        alert: { slots: { root: 'rounded-2xl' } },
        modal: { slots: { content: 'sm:rounded-2xl' } },
      },
    }),
  ],
  build: {
    rolldownOptions: {
      output: {
        // Libraries in their own files, by package: they change only on upgrades, so browsers keep
        // them cached across releases of the app, and no file grows past the 500 kB warning.
        codeSplitting: {
          groups: [
            { name: 'vue', test: /[\\/]node_modules[\\/](@vue|vue|vue-router)[\\/]/ },
            { name: 'reka', test: /[\\/]node_modules[\\/](reka-ui|@floating-ui|@internationalized)[\\/]/ },
            { name: 'table', test: /[\\/]node_modules[\\/]@tanstack[\\/]/ },
            { name: 'vueuse', test: /[\\/]node_modules[\\/]@vueuse[\\/]/ },
            { name: 'vendor', test: /[\\/]node_modules[\\/]/ },
          ],
        },
      },
    },
  },
  server: {
    // Send API calls to Sarcio.Api (its "http" launch profile), so no CORS setup is needed in development.
    // Set SARCIO_API_URL to use an API running elsewhere.
    proxy: {
      '/api': process.env.SARCIO_API_URL ?? 'http://localhost:5136',
    },
  },
});
