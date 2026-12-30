import type { ChipAppearance } from '../../components/controls/chipAppearance';
import type { Priority, WorkRequestStatus } from './types';

/**
 * Status chips, grouped by color: orange waits on someone (to pick it up, or for parts),
 * blue is being handled, green is repaired, gray is over.
 */
export const statusAppearance: Record<WorkRequestStatus, ChipAppearance> = {
  Reported: { label: 'Reported', color: 'warning', icon: 'i-lucide-badge-alert' },
  Assigned: { label: 'Assigned', color: 'info', icon: 'i-lucide-user' },
  InProgress: { label: 'In progress', color: 'info', icon: 'i-lucide-wrench' },
  WaitingForParts: { label: 'Waiting for parts', color: 'warning', icon: 'i-lucide-package' },
  Done: { label: 'Done', color: 'success', icon: 'i-lucide-circle-check' },
  Closed: { label: 'Closed', color: 'neutral', icon: 'i-lucide-lock' },
  Cancelled: { label: 'Cancelled', color: 'neutral', variant: 'outline', icon: 'i-lucide-ban' },
};

/** Priority chips: Critical and High stand out, Low is muted. */
export const priorityAppearance: Record<Priority, ChipAppearance> = {
  Critical: { label: 'Critical', color: 'error', icon: 'i-lucide-chevrons-up' },
  High: { label: 'High', color: 'warning', icon: 'i-lucide-chevron-up' },
  Normal: { label: 'Normal', color: 'neutral', icon: 'i-lucide-minus' },
  Low: { label: 'Low', color: 'neutral', variant: 'outline', icon: 'i-lucide-chevron-down' },
};

/** Marks a request still open after its due date. */
export const overdueAppearance: ChipAppearance = {
  label: 'Overdue',
  color: 'error',
  icon: 'i-lucide-triangle-alert',
};
