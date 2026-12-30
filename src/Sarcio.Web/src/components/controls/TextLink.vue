<script setup lang="ts">
import type { RouteLocationRaw } from 'vue-router';

defineProps<{ to: RouteLocationRaw }>();
</script>

<!-- A link to another page or drawer of the app, styled as text. -->
<template>
  <RouterLink
    :to="to"
    class="text-highlighted underline decoration-muted underline-offset-4 hover:decoration-primary focus-visible:rounded-sm focus-visible:outline-2 focus-visible:outline-primary"
  >
    <slot />
  </RouterLink>
</template>
