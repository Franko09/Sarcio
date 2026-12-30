<script setup lang="ts">
import type { TableColumn } from '@nuxt/ui';
import ListTable from '../../components/table/ListTable.vue';
import { chipColumn, sortableHeader } from '../../components/table/tableColumns';
import { roleAppearance, userStatusAppearance } from './userAppearance';
import { userRoles, userStatuses } from './types';
import type { User, UserRole, UserStatus } from './types';

withDefaults(
  defineProps<{
    users: User[];
    loading?: boolean;
    /** Text shown when there are no rows. */
    emptyText?: string;
  }>(),
  { loading: false, emptyText: 'No users yet' },
);

defineEmits<{ open: [user: User] }>();

const columns: TableColumn<User>[] = [
  { accessorKey: 'name', header: sortableHeader('Name') },
  chipColumn<User, UserRole>('role', 'Role', roleAppearance, userRoles),
  { accessorKey: 'team', header: sortableHeader('Team') },
  { accessorKey: 'email', header: sortableHeader('Email') },
  { accessorKey: 'phone', header: sortableHeader('Phone') },
  chipColumn<User, UserStatus>('status', 'Status', userStatusAppearance, userStatuses),
];
</script>

<!-- Table of the people who use the shop floor, by name. -->
<template>
  <ListTable
    :rows="users"
    :columns="columns"
    :initial-sort="[{ id: 'name', desc: false }]"
    :loading="loading"
    :empty-text="emptyText"
    @open="(user: User) => $emit('open', user)"
  />
</template>
