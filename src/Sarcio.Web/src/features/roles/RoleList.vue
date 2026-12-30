<script setup lang="ts">
import type { TableColumn } from '@nuxt/ui';
import ListTable from '../../components/table/ListTable.vue';
import { sortableHeader } from '../../components/table/tableColumns';
import type { Role } from './types';

withDefaults(
  defineProps<{
    roles: Role[];
    loading?: boolean;
    /** Text shown when there are no rows. */
    emptyText?: string;
  }>(),
  { loading: false, emptyText: 'No roles yet' },
);

defineEmits<{ open: [role: Role] }>();

const columns: TableColumn<Role>[] = [
  { accessorKey: 'name', header: sortableHeader('Name') },
  { accessorKey: 'description', header: 'Description' },
  { accessorKey: 'userCount', header: sortableHeader('Users') },
];
</script>

<!-- Table of the roles, by name, with how many users have each. -->
<template>
  <ListTable
    :rows="roles"
    :columns="columns"
    :initial-sort="[{ id: 'name', desc: false }]"
    :loading="loading"
    :empty-text="emptyText"
    @open="(role: Role) => $emit('open', role)"
  />
</template>
