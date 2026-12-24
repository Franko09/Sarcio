import { DataGrid } from '@mui/x-data-grid';
import type { GridColDef } from '@mui/x-data-grid';
import { statusLabels } from './labels';
import type { WorkRequest } from './types';

// Short date and time, e.g. "Dec 24, 8:15 AM"; the year is added only when it differs.
const shortFormat = new Intl.DateTimeFormat(undefined, {
  month: 'short',
  day: 'numeric',
  hour: 'numeric',
  minute: '2-digit',
});
const withYearFormat = new Intl.DateTimeFormat(undefined, {
  year: 'numeric',
  month: 'short',
  day: 'numeric',
  hour: 'numeric',
  minute: '2-digit',
});

function formatDateTime(value: Date): string {
  const format = value.getFullYear() === new Date().getFullYear() ? shortFormat : withYearFormat;
  return format.format(value);
}

function dateTimeColumn(field: 'reportedAt' | 'dueAt', headerName: string): GridColDef<WorkRequest> {
  return {
    field,
    headerName,
    type: 'dateTime',
    width: 155,
    valueGetter: (value: string) => new Date(value),
    valueFormatter: (value: Date) => formatDateTime(value),
  };
}

const columns: GridColDef<WorkRequest>[] = [
  { field: 'number', headerName: 'Number', width: 90 },
  { field: 'title', headerName: 'Title', flex: 2, minWidth: 160 },
  { field: 'machine', headerName: 'Machine', flex: 1, minWidth: 110 },
  { field: 'priority', headerName: 'Priority', width: 85 },
  {
    field: 'status',
    headerName: 'Status',
    width: 135,
    valueFormatter: (value: WorkRequest['status']) => statusLabels[value],
  },
  { field: 'reportedBy', headerName: 'Reported by', flex: 1, minWidth: 110 },
  { field: 'assignedTo', headerName: 'Assigned to', flex: 1, minWidth: 110 },
  dateTimeColumn('reportedAt', 'Reported'),
  dateTimeColumn('dueAt', 'Due'),
];

interface RequestListProps {
  requests: WorkRequest[];
}

/** Table of maintenance requests, newest first. */
export default function RequestList({ requests }: RequestListProps) {
  return (
    <DataGrid
      rows={requests}
      columns={columns}
      initialState={{
        sorting: { sortModel: [{ field: 'reportedAt', sort: 'desc' }] },
        pagination: { paginationModel: { pageSize: 25 } },
      }}
      pageSizeOptions={[10, 25, 50]}
      getRowClassName={(params) =>
        params.indexRelativeToCurrentPage % 2 === 0 ? 'even' : 'odd'
      }
      density="compact"
      disableRowSelectionOnClick
      localeText={{ noRowsLabel: 'No requests yet' }}
      // Fill the rest of the page and scroll inside, keeping the headers in view.
      sx={{ flex: '1 1 0', minHeight: 400 }}
    />
  );
}
