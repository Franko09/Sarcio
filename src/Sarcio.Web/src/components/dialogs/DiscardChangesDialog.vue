<script setup lang="ts">
defineProps<{ open: boolean }>();

defineEmits<{ keepEditing: []; discard: [] }>();
</script>

<!-- Asks before leaving a form with changes that aren't saved. -->
<template>
  <UModal
    :open="open"
    title="Discard your changes?"
    description="You have changes that aren't saved. If you leave now, they'll be lost."
    :close="false"
    @update:open="(value: boolean) => !value && $emit('keepEditing')"
  >
    <template #footer>
      <div class="flex w-full justify-end gap-2">
        <UButton color="neutral" variant="outline" autofocus @click="$emit('keepEditing')">Keep editing</UButton>
        <UButton color="error" @click="$emit('discard')">Discard</UButton>
      </div>
    </template>
  </UModal>
</template>
