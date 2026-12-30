<script setup lang="ts">
import TextLink from '../../components/controls/TextLink.vue';
import { describeRequestCounts } from './requestCounts';
import type { RequestCounts } from './types';

defineProps<{
  counts: RequestCounts;
  /** The request list showing those requests. */
  listUrl: string;
}>();
</script>

<!-- "2 open, 5 in total · View requests", the link going to the request list showing those requests. -->
<template>
  {{ describeRequestCounts(counts) }}
  <template v-if="counts.total > 0"> · <TextLink :to="listUrl">View requests</TextLink> </template>
</template>
