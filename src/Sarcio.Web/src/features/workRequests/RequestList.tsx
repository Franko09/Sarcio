import type { GridColDef, GridRenderCellParams, GridSortModel } from '@mui/x-data-grid';
import Typography from '@mui/material/Typography';
import { chipColumn } from '../../components/gridColumns';
import ListGrid from '../../components/ListGrid';
import { formatShortDateTime } from '../../lib/dates';
import AssigneeText, { unassignedLabel } from './AssigneeText';
import DateTimeCell from '../../components/DateTimeCell';
import { priorityAppearance, statusAppearance } from './requestAppearance';
import { priorities, statuses } from './types';
import type { Priority, RequestAsset, RequestUser, WorkRequest, WorkRequestStatus } from './types';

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
  {
    field: 'asset',
    headerName: 'Asset',
    flex: 1,
    minWidth: 120,
    // Sorted and exported by name; the tag follows it, smaller.
    valueGetter: (asset: RequestAsset) => asset.name,
    renderCell: ({ row }: GridRenderCellParams<WorkRequest>) => (
      <>
        {row.asset.name}{' '}
        <Typography component="span" variant="caption" sx={{ color: 'text.secondary' }}>
          {row.asset.assetTag}
        </Typography>
      </>
    ),
  },
  chipColumn<WorkRequest, Priority>('priority', 'Priority', 100, priorityAppearance, priorities),
  chipColumn<WorkRequest, WorkRequestStatus>('status', 'Status', 150, statusAppearance, statuses),
  // Sorted and searched by name.
  {
    field: 'reportedBy',
    headerName: 'Reported by',
    flex: 1,
    minWidth: 100,
    valueGetter: (value: RequestUser) => value.name,
  },
  {
    field: 'assignedTo',
    headerName: 'Assigned to',
    flex: 1,
    minWidth: 100,
    valueGetter: (value: RequestUser | null) => value?.name ?? null,
    valueFormatter: (value: string | null) => value ?? unassignedLabel,
    renderCell: ({ value }: GridRenderCellParams<WorkRequest, string | null>) => (
      <AssigneeText name={value ?? null} />
    ),
  },
  dateTimeColumn('reportedAt', 'Reported'),
  dateTimeColumn('dueAt', 'Due', { width: 165, showOverdue: true }),
];

const sortModel: GridSortModel = [{ field: 'reportedAt', sort: 'desc' }];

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
    <ListGrid
      rows={requests}
      columns={columns}
      sortModel={sortModel}
      loading={loading}
      emptyText={emptyText}
      onOpenRow={onOpenRequest}
    />
  );
}
