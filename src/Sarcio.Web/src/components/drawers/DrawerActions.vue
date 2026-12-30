<script setup lang="ts" generic="A extends string">
import { ref } from 'vue';
import ConfirmDialog from '../dialogs/ConfirmDialog.vue';

/** How an action is shown: its button, and the confirmation asked before it runs. */
export interface ActionCopy {
  label: string;
  /** An Iconify name from the Lucide set. */
  icon: string;
  /** What happens, in the confirmation. */
  explanation: string;
  /** Shown if it fails, e.g. "Couldn't retire the equipment." */
  failure: string;
  /** Red, for actions that can't be undone. */
  destructive?: boolean;
}

const props = defineProps<{
  /** The actions to offer, in order. */
  actions: readonly A[];
  copy: Record<A, ActionCopy>;
  /** What the actions apply to, for the confirmation's title, e.g. "PRS-03" in "Retire PRS-03?". */
  subject: string;
  /** Shown when someone else saved first. */
  conflictMessage: string;
  /** Runs the confirmed action. Throws an ApiError when refused; the confirmation shows why. */
  onConfirm: (action: A) => Promise<void>;
}>();

defineEmits<{ reload: [] }>();

const confirming = ref<A>();

async function run() {
  if (confirming.value === undefined) return;
  await props.onConfirm(confirming.value);
  confirming.value = undefined;
}
</script>

<!-- The buttons at the foot of a drawer, each asking for confirmation before it runs. -->
<template>
  <div class="mt-6 flex flex-wrap gap-2">
    <UButton
      v-for="action in actions"
      :key="action"
      variant="outline"
      :color="copy[action].destructive ? 'error' : 'neutral'"
      :icon="copy[action].icon"
      @click="confirming = action"
    >
      {{ copy[action].label }}
    </UButton>
  </div>
  <ConfirmDialog
    v-if="confirming !== undefined"
    open
    :title="`${copy[confirming].label} ${subject}?`"
    :explanation="copy[confirming].explanation"
    :confirm-label="copy[confirming].label"
    :destructive="copy[confirming].destructive"
    :failure="copy[confirming].failure"
    :conflict-message="conflictMessage"
    :on-confirm="run"
    @close="confirming = undefined"
    @reload="$emit('reload')"
  />
</template>
