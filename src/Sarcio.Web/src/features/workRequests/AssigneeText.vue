<script setup lang="ts">
import { unassignedLabel } from './assignee';

defineProps<{ name: string | null }>();
</script>

<!-- The technician's name, or a muted "Unassigned" when there is none. -->
<template>
  <template v-if="name">{{ name }}</template>
  <span v-else class="text-muted italic">{{ unassignedLabel }}</span>
</template>
