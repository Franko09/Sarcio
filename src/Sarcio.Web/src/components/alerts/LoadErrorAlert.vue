<script setup lang="ts">
defineProps<{
  /** What couldn't be loaded, e.g. "Couldn't load the requests." */
  message: string;
  error: Error;
}>();

defineEmits<{ retry: [] }>();
</script>

<!-- Says a load failed, with the reason and a Retry button. -->
<template>
  <UAlert
    color="error"
    variant="subtle"
    icon="i-lucide-circle-alert"
    :description="`${message} ${error.message}`"
    :actions="[{ label: 'Retry', color: 'error', variant: 'outline', onClick: () => $emit('retry') }]"
    class="mb-4"
    orientation="horizontal"
  />
</template>
