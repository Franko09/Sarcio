import { useCallback } from 'react';
import { useDrawerUrl } from '../../lib/useDrawerUrl';

/** The URL segment for the new-request form (/requests/new); never a valid request number. */
const newSegment = 'new';

/** What the drawer shows: a request's details, the form to report a new one, or nothing (closed). */
export type RequestDrawerView = { kind: 'details'; number: string } | { kind: 'report' } | undefined;

/** What the request drawer shows, kept in the URL: /requests/WR-1042 or /requests/new. */
export function useRequestDrawer() {
  const { segment, open, close } = useDrawerUrl('/requests', 'number');

  let view: RequestDrawerView;
  if (segment === newSegment) view = { kind: 'report' };
  else if (segment) view = { kind: 'details', number: segment };

  return {
    view,
    /** Shows a request's details, e.g. "WR-1042". */
    openDetails: open,
    /** Shows the form to report a new request. */
    openReport: useCallback(() => open(newSegment), [open]),
    close,
  };
}
