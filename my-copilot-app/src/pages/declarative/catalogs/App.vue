<script setup lang="ts">
// ADDED: the page gives only the provider tag; its imports and <slot />.
import { CopilotKitProvider } from "@copilotkit/vue/v2";
import { shopUI } from "./shop-ui";
</script>

<template>
  <!-- CHANGED: doc runtime-url="/api/copilotkit" 404s on Vite; harness runtime 8680, /catalogs prefix = HttpAgent to the MS Agent Framework quickstart agent on 8681 (backend/main.py). -->
  <CopilotKitProvider runtime-url="http://localhost:8680/catalogs/api/copilotkit" :generativeUI="{ ui: shopUI }">
    <slot />
  </CopilotKitProvider>
</template>
