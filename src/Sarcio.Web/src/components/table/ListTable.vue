<script setup lang="ts" generic="R">
import type { TableColumn, TableRow } from '@nuxt/ui';
import type { SortingState } from '@tanstack/vue-table';
import { ref } from 'vue';

const props = withDefaults(
  defineProps<{
    rows: readonly R[];
    columns: TableColumn<R>[];
    /** The order rows start in, e.g. newest first. */
    initialSort: SortingState;
    /** Shows a loading bar over the table. */
    loading?: boolean;
    /** Text shown when there are no rows. */
    emptyText: string;
  }>(),
  { loading: false },
);

const emit = defineEmits<{
  /** A row was clicked, or Enter or Space was pressed on it. */
  open: [row: R];
}>();

const sorting = ref<SortingState>(props.initialSort);
const onSelect = (_: Event, row: TableRow<R>) => emit('open', row.original);
</script>

<!--
  The app's list table: striped, sortable, and filling the rest of the page. Every row is in one list that
  scrolls inside the table; only the rows in view are drawn (virtual scrolling), so long lists stay smooth.
  Rows keep one line each, so they all have the same height.
-->
<template>
  <div class="flex min-h-100 flex-1 flex-col overflow-hidden rounded-2xl border border-default">
    <UTable
      v-model:sorting="sorting"
      :data="rows"
      :columns="columns"
      :loading="loading"
      :empty="emptyText"
      :virtualize="{ estimateSize: 41, overscan: 12 }"
      sticky
      class="min-h-0 flex-1"
      :ui="{
        tr: 'odd:bg-elevated/40 data-[selectable=true]:cursor-pointer',
        td: 'h-10.25 max-w-80 truncate py-2',
        th: 'py-2',
      }"
      @select="onSelect"
    />
    <div class="border-t border-default px-4 py-2 text-sm text-muted">
      {{ rows.length === 1 ? '1 row' : `${rows.length} rows` }}
    </div>
  </div>
</template>
