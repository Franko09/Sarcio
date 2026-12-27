import type { ReactElement } from 'react';
import type { ChipProps } from '@mui/material/Chip';

/** How a value is shown as a chip. Spread it onto a MUI Chip. */
export interface ChipAppearance {
  label: string;
  color: ChipProps['color'];
  variant?: ChipProps['variant'];
  icon: ReactElement;
}
