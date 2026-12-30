<script setup lang="ts">
import type { TableColumn } from '@nuxt/ui';
import { h } from 'vue';
import ListTable from '../../components/table/ListTable.vue';
import { chipColumn, sortableHeader } from '../../components/table/tableColumns';
import { assetStatusAppearance } from './assetAppearance';
import CategoryLabel from './CategoryLabel.vue';
import { assetCategories, assetStatuses } from './types';
import type { Asset, AssetCategory, AssetStatus } from './types';

withDefaults(
  defineProps<{
    assets: Asset[];
    loading?: boolean;
    /** Text shown when there are no rows. */
    emptyText?: string;
  }>(),
  { loading: false, emptyText: 'No equipment yet' },
);

defineEmits<{ open: [asset: Asset] }>();

const columns: TableColumn<Asset>[] = [
  { accessorKey: 'assetTag', header: sortableHeader('Asset tag') },
  { accessorKey: 'name', header: sortableHeader('Name') },
  {
    accessorKey: 'category',
    header: sortableHeader('Category'),
    sortingFn: (a, b) => assetCategories.indexOf(a.original.category) - assetCategories.indexOf(b.original.category),
    cell: ({ getValue }) => h(CategoryLabel, { category: getValue<AssetCategory>() }),
  },
  { accessorKey: 'location', header: sortableHeader('Location') },
  chipColumn<Asset, AssetStatus>('status', 'Status', assetStatusAppearance, assetStatuses),
];
</script>

<!-- Table of the shop's equipment, by asset tag. -->
<template>
  <ListTable
    :rows="assets"
    :columns="columns"
    :initial-sort="[{ id: 'assetTag', desc: false }]"
    :loading="loading"
    :empty-text="emptyText"
    @open="(asset: Asset) => $emit('open', asset)"
  />
</template>
