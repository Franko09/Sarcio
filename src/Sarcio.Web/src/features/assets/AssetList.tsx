import Box from '@mui/material/Box';
import type { GridColDef, GridRenderCellParams, GridSortModel } from '@mui/x-data-grid';
import { chipColumn } from '../../components/gridColumns';
import ListGrid from '../../components/ListGrid';
import { assetStatusAppearance, categoryAppearance } from './assetAppearance';
import { assetCategories, assetStatuses } from './types';
import type { Asset, AssetCategory, AssetStatus } from './types';

const columns: GridColDef<Asset>[] = [
  { field: 'assetTag', headerName: 'Asset tag', width: 130 },
  { field: 'name', headerName: 'Name', flex: 2, minWidth: 160 },
  {
    field: 'category',
    headerName: 'Category',
    width: 150,
    valueFormatter: (value: AssetCategory) => categoryAppearance[value].label,
    sortComparator: (a: AssetCategory, b: AssetCategory) =>
      assetCategories.indexOf(a) - assetCategories.indexOf(b),
    renderCell: ({ value }: GridRenderCellParams<Asset, AssetCategory>) =>
      value && (
        <Box
          component="span"
          sx={{ display: 'inline-flex', alignItems: 'center', gap: 1, '& svg': { fontSize: 18, color: 'text.secondary' } }}
        >
          {categoryAppearance[value].icon}
          {categoryAppearance[value].label}
        </Box>
      ),
  },
  { field: 'location', headerName: 'Location', flex: 1, minWidth: 120 },
  chipColumn<Asset, AssetStatus>('status', 'Status', 110, assetStatusAppearance, assetStatuses),
];

const sortModel: GridSortModel = [{ field: 'assetTag', sort: 'asc' }];

interface AssetListProps {
  assets: Asset[];
  /** Shows a loading indicator over the table. */
  loading?: boolean;
  /** Text shown when there are no rows. */
  emptyText?: string;
}

/** Table of the shop's equipment, by asset tag. */
export default function AssetList({ assets, loading = false, emptyText = 'No equipment yet' }: AssetListProps) {
  return <ListGrid rows={assets} columns={columns} sortModel={sortModel} loading={loading} emptyText={emptyText} />;
}
