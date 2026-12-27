import Box from '@mui/material/Box';
import { categoryAppearance } from './assetAppearance';
import type { AssetCategory } from './types';

/** A category's icon and name, e.g. a press icon and "Press". */
export default function CategoryLabel({ category }: { category: AssetCategory }) {
  const { icon, label } = categoryAppearance[category];
  return (
    <Box
      component="span"
      sx={{ display: 'inline-flex', alignItems: 'center', gap: 1, '& svg': { fontSize: 18, color: 'text.secondary' } }}
    >
      {icon}
      {label}
    </Box>
  );
}
