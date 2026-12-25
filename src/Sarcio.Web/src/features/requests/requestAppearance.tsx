import type { ReactElement } from 'react';
import type { ChipProps } from '@mui/material/Chip';
import BlockOutlined from '@mui/icons-material/BlockOutlined';
import BuildOutlined from '@mui/icons-material/BuildOutlined';
import HorizontalRuleOutlined from '@mui/icons-material/HorizontalRuleOutlined';
import Inventory2Outlined from '@mui/icons-material/Inventory2Outlined';
import KeyboardArrowDown from '@mui/icons-material/KeyboardArrowDown';
import KeyboardArrowUp from '@mui/icons-material/KeyboardArrowUp';
import KeyboardDoubleArrowUp from '@mui/icons-material/KeyboardDoubleArrowUp';
import LockOutlined from '@mui/icons-material/LockOutlined';
import NewReleasesOutlined from '@mui/icons-material/NewReleasesOutlined';
import PersonOutlined from '@mui/icons-material/PersonOutlined';
import TaskAltOutlined from '@mui/icons-material/TaskAltOutlined';
import WarningAmberRounded from '@mui/icons-material/WarningAmberRounded';
import type { Priority, WorkRequestStatus } from './types';

/** How a value is shown as a chip. Spread it onto a MUI Chip. */
export interface ChipAppearance {
  label: string;
  color: ChipProps['color'];
  variant?: ChipProps['variant'];
  icon: ReactElement;
}

/**
 * Status chips, grouped by color: orange waits on someone (to pick it up, or for parts),
 * blue is being handled, green is repaired, gray is over.
 */
export const statusAppearance: Record<WorkRequestStatus, ChipAppearance> = {
  Reported: { label: 'Reported', color: 'warning', icon: <NewReleasesOutlined /> },
  Assigned: { label: 'Assigned', color: 'info', icon: <PersonOutlined /> },
  InProgress: { label: 'In progress', color: 'info', icon: <BuildOutlined /> },
  WaitingForParts: { label: 'Waiting for parts', color: 'warning', icon: <Inventory2Outlined /> },
  Done: { label: 'Done', color: 'success', icon: <TaskAltOutlined /> },
  Closed: { label: 'Closed', color: 'default', icon: <LockOutlined /> },
  Cancelled: { label: 'Cancelled', color: 'default', variant: 'outlined', icon: <BlockOutlined /> },
};

/** Priority chips: Critical and High stand out, Low is muted. */
export const priorityAppearance: Record<Priority, ChipAppearance> = {
  Critical: { label: 'Critical', color: 'error', icon: <KeyboardDoubleArrowUp /> },
  High: { label: 'High', color: 'warning', icon: <KeyboardArrowUp /> },
  Normal: { label: 'Normal', color: 'default', icon: <HorizontalRuleOutlined /> },
  Low: { label: 'Low', color: 'default', variant: 'outlined', icon: <KeyboardArrowDown /> },
};

/** Marks a request still open after its due date. */
export const overdueAppearance: ChipAppearance = {
  label: 'Overdue',
  color: 'error',
  icon: <WarningAmberRounded />,
};
