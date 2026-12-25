import Chip from '@mui/material/Chip';
import { DataGrid } from '@mui/x-data-grid';
import type { GridColDef, GridRenderCellParams } from '@mui/x-data-grid';
import { formatShortDateTime } from '../../lib/dates';
import AssigneeText, { unassignedLabel } from './AssigneeText';
import DateTimeCell from './DateTimeCell';
import { priorityAppearance, statusAppearance } from './requestAppearance';
import type { ChipAppearance } from './requestAppearance';
import { priorities, statuses } from './types';
import type { WorkRequest } from './types';

/** A column shown as chips, sorted in the given order (e.g. by urgency) rather than by name. */
function chipColumn<V extends string>(
  field: 'status' | 'priority',
  headerName: string,
  width: number,
  appearance: Record<V, ChipAppearance>,
  order: readonly V[],
): GridColDef<WorkRequest> {
  return {
    field,
    headerName,
    width,
    valueFormatter: (value: V) => appearance[value].label,
    sortComparator: (a: V, b: V) => order.indexOf(a) - order.indexOf(b),
    renderCell: ({ value }: GridRenderCellParams<WorkRequest, V>) =>
      value && <Chip {...appearance[value]} />,
  };
}

function dateTimeColumn(
  field: 'reportedAt' | 'dueAt',
  headerName: string,
  { width = 150, showOverdue = false } = {},
): GridColDef<WorkRequest> {
  return {
    field,
    headerName,
    type: 'dateTime',
    width,
    valueGetter: (value: string) => new Date(value),
    valueFormatter: (value: Date) => formatShortDateTime(value),
    renderCell: ({ value, row }: GridRenderCellParams<WorkRequest, Date>) =>
      value && <DateTimeCell value={value} overdue={showOverdue && row.isOverdue} />,
  };
}

const columns: GridColDef<WorkRequest>[] = [
  { field: 'number', headerName: 'Number', width: 85 },
  { field: 'title', headerName: 'Title', flex: 2, minWidth: 160 },
  { field: 'machine', headerName: 'Machine', flex: 1, minWidth: 100 },
  chipColumn('priority', 'Priority', 100, priorityAppearance, priorities),
  chipColumn('status', 'Status', 150, statusAppearance, statuses),
  { field: 'reportedBy', headerName: 'Reported by', flex: 1, minWidth: 100 },
  {
    field: 'assignedTo',
    headerName: 'Assigned to',
    flex: 1,
    minWidth: 100,
    valueFormatter: (value: string | null) => value ?? unassignedLabel,
    renderCell: ({ value }: GridRenderCellParams<WorkRequest, string | null>) => (
      <AssigneeText name={value ?? null} />
    ),
  },
  dateTimeColumn('reportedAt', 'Reported'),
  dateTimeColumn('dueAt', 'Due', { width: 165, showOverdue: true }),
];

interface RequestListProps {
  requests: WorkRequest[];
  /** Shows a loading indicator over the table. */
  loading?: boolean;
  /** Text shown when there are no rows. */
  emptyText?: string;
  /** Called when a row is clicked, or Enter is pressed on it. */
  onOpenRequest?: (request: WorkRequest) => void;
}

/** Table of maintenance requests, newest first. */
export default function RequestList({
  requests,
  loading = false,
  emptyText = 'No requests yet',
  onOpenRequest,
}: RequestListProps) {
  return (
    <DataGrid
      rows={requests}
      columns={columns}
      loading={loading}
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
      localeText={{ noRowsLabel: emptyText }}
      onRowClick={onOpenRequest && (({ row }) => onOpenRequest(row))}
      onCellKeyDown={
        onOpenRequest &&
        (({ row }, event) => {
          if (event.key === 'Enter') onOpenRequest(row);
        })
      }
      // Fill the rest of the page and scroll inside, keeping the headers in view.
      sx={{
        flex: '1 1 0',
        minHeight: 400,
        ...(onOpenRequest && { '& .MuiDataGrid-row': { cursor: 'pointer' } }),
      }}
    />
  );
}
