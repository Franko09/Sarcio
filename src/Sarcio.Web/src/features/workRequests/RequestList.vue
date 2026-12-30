<script setup lang="ts">
import type { TableColumn } from '@nuxt/ui';
import { h } from 'vue';
import DateTimeCell from '../../components/table/DateTimeCell.vue';
import ListTable from '../../components/table/ListTable.vue';
import { chipColumn, sortableHeader } from '../../components/table/tableColumns';
import AssigneeText from './AssigneeText.vue';
import { priorityAppearance, statusAppearance } from './requestAppearance';
import { priorities, statuses } from './types';
import type { Priority, WorkRequest, WorkRequestStatus } from './types';

withDefaults(
  defineProps<{
    requests: WorkRequest[];
    loading?: boolean;
    /** Text shown when there are no rows. */
    emptyText?: string;
  }>(),
  { loading: false, emptyText: 'No requests yet' },
);

defineEmits<{ open: [request: WorkRequest] }>();

function dateTimeColumn(key: 'reportedAt' | 'dueAt', label: string, showOverdue = false): TableColumn<WorkRequest> {
  return {
    id: key,
    // ISO 8601 text sorts in time order.
    accessorFn: (request) => request[key],
    header: sortableHeader(label),
    cell: ({ row }) =>
      h(DateTimeCell, { value: new Date(row.original[key]), overdue: showOverdue && row.original.isOverdue }),
  };
}

const columns: TableColumn<WorkRequest>[] = [
  { accessorKey: 'number', header: sortableHeader('Number') },
  { accessorKey: 'title', header: sortableHeader('Title') },
  {
    id: 'asset',
    // Sorted by name; the tag follows it, smaller.
    accessorFn: (request) => request.asset.name,
    header: sortableHeader('Asset'),
    cell: ({ row }) => [
      `${row.original.asset.name} `,
      h('span', { class: 'text-xs text-muted' }, row.original.asset.assetTag),
    ],
  },
  chipColumn<WorkRequest, Priority>('priority', 'Priority', priorityAppearance, priorities),
  chipColumn<WorkRequest, WorkRequestStatus>('status', 'Status', statusAppearance, statuses),
  { id: 'reportedBy', accessorFn: (request) => request.reportedBy.name, header: sortableHeader('Reported by') },
  {
    id: 'assignedTo',
    accessorFn: (request) => request.assignedTo?.name ?? '',
    header: sortableHeader('Assigned to'),
    cell: ({ row }) => h(AssigneeText, { name: row.original.assignedTo?.name ?? null }),
  },
  dateTimeColumn('reportedAt', 'Reported'),
  dateTimeColumn('dueAt', 'Due', true),
];
</script>

<!-- Table of maintenance requests, newest first. -->
<template>
  <ListTable
    :rows="requests"
    :columns="columns"
    :initial-sort="[{ id: 'reportedAt', desc: true }]"
    :loading="loading"
    :empty-text="emptyText"
    @open="(request: WorkRequest) => $emit('open', request)"
  />
</template>
