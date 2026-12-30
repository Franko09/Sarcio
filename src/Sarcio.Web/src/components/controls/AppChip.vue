<script setup lang="ts">
import type { ChipAppearance } from './chipAppearance';

defineProps<{ appearance: ChipAppearance }>();
</script>

<!-- A small rounded label for a status or a priority. -->
<template>
  <UBadge
    :label="appearance.label"
    :color="appearance.color"
    :variant="appearance.variant ?? 'subtle'"
    :icon="appearance.icon"
    size="md"
  />
</template>
