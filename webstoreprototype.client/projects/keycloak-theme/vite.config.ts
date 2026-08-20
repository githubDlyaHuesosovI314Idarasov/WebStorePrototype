/// <reference types="vitest/config" />
import { defineConfig } from 'vite';
import angular from '@analogjs/vite-plugin-angular';
import { keycloakify } from 'keycloakify/vite-plugin';
import path from 'node:path';
import { fileURLToPath } from 'node:url';


const dirname = typeof __dirname !== 'undefined' ? __dirname : path.dirname(fileURLToPath(import.meta.url));

// More info at: https://storybook.js.org/docs/next/writing-tests/integrations/vitest-addon
export default defineConfig(({
  mode
}) => ({
  build: {
    target: ['es2022']
  },
  root: 'projects/keycloak-theme',
  resolve: {
    mainFields: ['module']
  },
  plugins: [angular(), keycloakify({
    accountThemeImplementation: 'none',
    themeName: 'keycloak-theme',
    keycloakifyBuildDirPath: '../../dist/keycloak-theme'
  })],
  define: {
    'import.meta.vitest': mode !== 'production'
  },
  
    
  }
));