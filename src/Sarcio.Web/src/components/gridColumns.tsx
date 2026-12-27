import Chip from '@mui/material/Chip';
import type { GridColDef, GridRenderCellParams, GridValidRowModel } from '@mui/x-data-grid';
import type { ChipAppearance } from './chipAppearance';

/** A column shown as chips, sorted in the given order (e.g. by urgency) rather than by name. */
export function chipColumn<R extends GridValidRowModel, V extends string>(
  field: Extract<keyof R, string>,
  headerName: string,
  width: number,
  appearance: Record<V, ChipAppearance>,
  order: readonly V[],
): GridColDef<R> {
  return {
    field,
    headerName,
    width,
    valueFormatter: (value: V) => appearance[value].label,
    sortComparator: (a: V, b: V) => order.indexOf(a) - order.indexOf(b),
    renderCell: ({ value }: GridRenderCellParams<R, V>) => value && <Chip {...appearance[value]} />,
  };
}
