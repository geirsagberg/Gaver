import react from '@vitejs/plugin-react'
import { resolve } from 'node:path'
import license from 'rollup-plugin-license'
import { defineConfig } from 'vite'

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [
    react(),
    license({
      thirdParty: {
        output: resolve(import.meta.dirname, 'src/Gaver.Web/wwwroot/licenses.txt'),
      },
    }),
  ],
  root: 'frontend',
  resolve: {
    alias: {
      '~': resolve(import.meta.dirname, 'frontend/src'),
    },
  },
  server: {
    proxy: {
      '/api': 'http://0.0.0.0:5080',
      '/hub': { target: 'http://0.0.0.0:5080', ws: true },
    },
    port: 8080,
  },
  build: {
    minify: false,
    sourcemap: true,
    outDir: '../src/Gaver.Web/wwwroot',
    emptyOutDir: true,
    assetsInlineLimit: 0,
    rolldownOptions: {
      output: {
        codeSplitting: {
          groups: [{ name: 'mui', test: /node_modules[\\/](@mui|@emotion)[\\/]/ }],
        },
      },
    },
  },
})
