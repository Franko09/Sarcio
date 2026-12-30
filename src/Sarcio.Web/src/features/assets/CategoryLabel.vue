<script setup lang="ts">
import { categoryAppearance } from './assetAppearance';
import type { AssetCategory } from './types';

defineProps<{ category: AssetCategory }>();
</script>

<!-- A category's icon and name, e.g. a press icon and "Press". -->
<template>
  <span class="inline-flex items-center gap-2">
    <UIcon :name="categoryAppearance[category].icon" class="size-4.5 text-muted" />
    {{ categoryAppearance[category].label }}
  </span>
</template>
