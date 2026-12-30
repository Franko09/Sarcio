<script setup lang="ts">
import PageHeader from '../layout/PageHeader.vue';
</script>

<!-- Shown for any address the app doesn't know. -->
<template>
  <PageHeader title="Page not found" description="There is nothing at this address." />
  <div>
    <UButton to="/requests" icon="i-lucide-arrow-left">Go to requests</UButton>
  </div>
</template>
