import type { StorybookConfig } from '@storybook/angular-vite';

const config: StorybookConfig = {
  "stories": [
    "../src/**/*.mdx",
    "../src/**/*.stories.@(js|jsx|mjs|ts|tsx)",
    "../projects/keycloak-theme/src/**/*.stories.@(js|jsx|mjs|ts|tsx)"
  ],
  "addons": [
    "@chromatic-com/storybook",
    "@storybook/addon-vitest",
    "@storybook/addon-a11y",
    "@storybook/addon-docs"
  ],
  "staticDirs": [
    '../projects/keycloak-theme/public'
  ],
  "framework": {
    "name": "@storybook/angular-vite",
    "options": {
      "compodoc": true,
      "compodocArgs": [
        "-e",
        "json",
        "-d",
        "."
      ]
    }
  }
};
export default config;