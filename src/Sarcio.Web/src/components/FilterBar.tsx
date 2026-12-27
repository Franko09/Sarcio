import type { ReactNode } from 'react';
import Button from '@mui/material/Button';
import Stack from '@mui/material/Stack';
import FilterAltOffOutlined from '@mui/icons-material/FilterAltOffOutlined';

interface FilterBarProps {
  /** The search box and filters, in order. */
  children: ReactNode;
  onClear: () => void;
  /** Whether the filters differ from the default view. */
  canClear: boolean;
}

/** The row of search and filters above a list, ending with "Clear filters". Stacks on a phone. */
export default function FilterBar({ children, onClear, canClear }: FilterBarProps) {
  return (
    <Stack
      direction={{ xs: 'column', sm: 'row' }}
      spacing={1.5}
      useFlexGap
      sx={{ mb: 2, flexWrap: 'wrap', alignItems: { sm: 'center' } }}
    >
      {children}
      <Button
        variant="text"
        size="small"
        startIcon={<FilterAltOffOutlined />}
        onClick={onClear}
        disabled={!canClear}
      >
        Clear filters
      </Button>
    </Stack>
  );
}
