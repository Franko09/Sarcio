<script setup lang="ts">
import { ref } from 'vue';

const model = defineModel<string>({ required: true });

defineProps<{
  /** "current-password" to sign in, "new-password" to choose one, so password managers fill or suggest. */
  autocomplete: 'current-password' | 'new-password';
}>();

const shown = ref(false);
</script>

<!-- A password field with a button to show what was typed, which helps with long passwords. -->
<template>
  <UInput
    v-model="model"
    :type="shown ? 'text' : 'password'"
    :autocomplete="autocomplete"
    class="w-full"
    :ui="{ trailing: 'pe-1' }"
  >
    <template #trailing>
      <UButton
        color="neutral"
        variant="link"
        size="sm"
        :icon="shown ? 'i-lucide-eye-off' : 'i-lucide-eye'"
        aria-label="Show password"
        :aria-pressed="shown"
        @click="shown = !shown"
      />
    </template>
  </UInput>
</template>
