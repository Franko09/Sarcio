<script setup lang="ts">
import PageHeader from '../../layout/PageHeader.vue';

defineProps<{
  title: string;
  description: string;
}>();
</script>

<!-- Stands in for a page while it is rebuilt in the new interface (#60–#62). -->
<template>
  <PageHeader :title="title" :description="description" />
  <UAlert
    color="info"
    variant="subtle"
    icon="i-lucide-hammer"
    title="This page is being rebuilt"
    description="Sarcio is moving to a new interface. This page will be back shortly with everything it did before."
  />
</template>
