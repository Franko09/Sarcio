<script setup lang="ts">
import { computed } from 'vue';
import { isConcurrencyConflict } from '../../lib/api';

const props = defineProps<{
  error: unknown;
  /** What failed, e.g. "Couldn't save the request." The server's explanation follows it. */
  failure: string;
  /**
   * Shown with a Reload button when someone else saved first, e.g. "This request was changed by
   * someone else. Reload to see their changes, then edit again." Without it, a conflict shows as a plain error.
   */
  conflictMessage?: string;
}>();

const emit = defineEmits<{
  /** Loads the latest version, after someone else saved first. */
  reload: [];
}>();

const isConflict = computed(() => isConcurrencyConflict(props.error) && props.conflictMessage !== undefined);
const message = computed(() =>
  isConflict.value
    ? props.conflictMessage
    : `${props.failure} ${props.error instanceof Error ? props.error.message : 'Unknown error.'}`,
);
</script>

<!-- Why a save was refused, with a Reload button when someone else saved first. -->
<template>
  <UAlert
    :color="isConflict ? 'warning' : 'error'"
    variant="subtle"
    :icon="isConflict ? 'i-lucide-triangle-alert' : 'i-lucide-circle-alert'"
    :description="message"
    :actions="
      isConflict ? [{ label: 'Reload', color: 'warning', variant: 'outline', onClick: () => emit('reload') }] : []
    "
    orientation="horizontal"
    role="alert"
  />
</template>
