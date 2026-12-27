import type { ReactNode } from 'react';
import Box from '@mui/material/Box';

/** Labels and values in two columns, as in a details drawer. Fill it with DetailItem. */
export function DetailList({ children }: { children: ReactNode }) {
  return (
    <Box
      component="dl"
      sx={{
        display: 'grid',
        gridTemplateColumns: 'max-content 1fr',
        columnGap: 3,
        rowGap: 1.5,
        m: 0,
        typography: 'body2',
        '& dt': { color: 'text.secondary' },
        '& dd': { m: 0, minWidth: 0, overflowWrap: 'anywhere' },
      }}
    >
      {children}
    </Box>
  );
}

interface DetailItemProps {
  label: string;
  /** The value; when empty, `emptyText` shows instead, muted. */
  children: ReactNode;
  emptyText?: string;
}

/** One label and its value in a DetailList. */
export function DetailItem({ label, children, emptyText = 'Not recorded' }: DetailItemProps) {
  const empty = children === null || children === undefined || children === '';
  return (
    <>
      <dt>{label}</dt>
      <Box component="dd" sx={empty ? { color: 'text.secondary', fontStyle: 'italic' } : undefined}>
        {empty ? emptyText : children}
      </Box>
    </>
  );
}
