import { DataGrid } from '@mui/x-data-grid';
import type { GridColDef, GridSortModel, GridValidRowModel } from '@mui/x-data-grid';

interface ListGridProps<R extends GridValidRowModel> {
  rows: readonly R[];
  columns: GridColDef<R>[];
  /** The order rows start in, e.g. newest first. */
  sortModel: GridSortModel;
  /** Shows a loading indicator over the table. */
  loading?: boolean;
  /** Text shown when there are no rows. */
  emptyText: string;
  /** Called when a row is clicked, or Enter is pressed on it. */
  onOpenRow?: (row: R) => void;
}

/** The app's list table: compact, striped, paged, and filling the rest of the page. */
export default function ListGrid<R extends GridValidRowModel>({
  rows,
  columns,
  sortModel,
  loading = false,
  emptyText,
  onOpenRow,
}: ListGridProps<R>) {
  return (
    <DataGrid
      rows={rows}
      columns={columns}
      loading={loading}
      initialState={{
        sorting: { sortModel },
        pagination: { paginationModel: { pageSize: 25 } },
      }}
      pageSizeOptions={[10, 25, 50]}
      getRowClassName={(params) => (params.indexRelativeToCurrentPage % 2 === 0 ? 'even' : 'odd')}
      density="compact"
      disableRowSelectionOnClick
      localeText={{ noRowsLabel: emptyText }}
      onRowClick={onOpenRow && (({ row }) => onOpenRow(row))}
      onCellKeyDown={
        onOpenRow &&
        (({ row }, event) => {
          if (event.key === 'Enter') onOpenRow(row);
        })
      }
      // Fill the rest of the page and scroll inside, keeping the headers in view.
      sx={{
        flex: '1 1 0',
        minHeight: 400,
        ...(onOpenRow && { '& .MuiDataGrid-row': { cursor: 'pointer' } }),
      }}
    />
  );
}
