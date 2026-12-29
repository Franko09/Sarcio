import type { RequestCounts } from './types';

/** How many requests equipment has, or a user reported, in words, e.g. "2 open, 5 in total". */
export function describeRequestCounts({ open, total }: RequestCounts): string {
  if (total === 0) return 'None yet';
  return `${open} open, ${total} in total`;
}
