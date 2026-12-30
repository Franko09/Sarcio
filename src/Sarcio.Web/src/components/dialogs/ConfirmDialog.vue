<script setup lang="ts">
import { ref, watch } from 'vue';
import SaveErrorAlert from '../alerts/SaveErrorAlert.vue';

const props = withDefaults(
  defineProps<{
    open: boolean;
    title: string;
    /** What will happen, in plain words. */
    explanation: string;
    confirmLabel: string;
    /** The button that closes without doing anything, e.g. "Keep it". */
    keepLabel?: string;
    /** Red, for actions that remove something. */
    destructive?: boolean;
    /** Does the action; throws an ApiError when the API refuses. The dialog stays open to show why. */
    onConfirm: () => Promise<void>;
    /** What failed, e.g. "Couldn't retire the equipment." The server's explanation follows it. */
    failure: string;
    /** Shown with Reload when someone else saved first. */
    conflictMessage?: string;
  }>(),
  { keepLabel: 'Cancel', destructive: false, conflictMessage: undefined },
);

const emit = defineEmits<{
  close: [];
  /** Loads the latest version after someone else saved first; the dialog then closes. */
  reload: [];
}>();

const saving = ref(false);
const error = ref<unknown>();
// Each opening starts without the last error.
watch(
  () => props.open,
  (open) => {
    if (open) error.value = undefined;
  },
);

async function confirm() {
  saving.value = true;
  error.value = undefined;
  try {
    await props.onConfirm();
  } catch (failed) {
    error.value = failed;
  } finally {
    saving.value = false;
  }
}

function reload() {
  emit('reload');
  emit('close');
}
</script>

<!-- Asks before an action, runs it, and shows why when it is refused. -->
<template>
  <UModal
    :open="open"
    :title="title"
    :description="explanation"
    :dismissible="!saving"
    :close="false"
    @update:open="(value: boolean) => !value && $emit('close')"
  >
    <template v-if="error !== undefined" #body>
      <SaveErrorAlert :error="error" :failure="failure" :conflict-message="conflictMessage" @reload="reload" />
    </template>
    <template #footer>
      <div class="flex w-full justify-end gap-2">
        <UButton color="neutral" variant="outline" :disabled="saving" autofocus @click="$emit('close')">
          {{ keepLabel }}
        </UButton>
        <UButton :color="destructive ? 'error' : 'primary'" :loading="saving" @click="confirm">{{
          confirmLabel
        }}</UButton>
      </div>
    </template>
  </UModal>
</template>
