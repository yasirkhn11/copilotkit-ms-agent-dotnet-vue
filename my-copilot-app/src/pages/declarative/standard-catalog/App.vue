<script setup lang="ts">
import { CopilotKitProvider } from "@copilotkit/vue/v2";
import { standardUI } from "@copilotkit/vue/v2/generative-ui";
</script>

<template>
  <!-- CHANGED: doc runtime-url="/api/copilotkit" 404s on Vite; harness runtime 8680, /standard-catalog prefix = HttpAgent to the MS Agent Framework quickstart agent on 8681 (backend/main.py). -->
  <CopilotKitProvider runtime-url="http://localhost:8680/standard-catalog/api/copilotkit" :generativeUI="{ ui: standardUI }">
    <slot />
  </CopilotKitProvider>
</template>
