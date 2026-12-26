import { useCallback } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router';

const listPath = '/requests';
/** The URL segment for the new-request form (/requests/new); never a valid request number. */
const newSegment = 'new';

/** What the drawer shows: a request's details, the form to report a new one, or nothing (closed). */
export type RequestDrawerView = { kind: 'details'; number: string } | { kind: 'report' } | undefined;

/** Set on the history entry when the list opens the drawer, so closing can just go back. */
interface DrawerHistoryState {
  openedFromList?: boolean;
}

/**
 * What the request drawer shows, kept in the URL (/requests/WR-1042, /requests/new) so it can be
 * bookmarked and shared. The list filters stay in the query string, and Back closes the drawer.
 */
export function useRequestDrawer() {
  const { number } = useParams();
  const { search, state } = useLocation();
  const navigate = useNavigate();
  const openedFromList = (state as DrawerHistoryState | null)?.openedFromList === true;

  let view: RequestDrawerView;
  if (number === newSegment) view = { kind: 'report' };
  else if (number) view = { kind: 'details', number };

  const isOpen = view !== undefined;
  const show = useCallback(
    (segment: string) =>
      navigate(
        { pathname: `${listPath}/${encodeURIComponent(segment)}`, search },
        // Changing what an open drawer shows replaces the entry, so Back still closes it.
        isOpen
          ? { replace: true, state }
          : { state: { openedFromList: true } satisfies DrawerHistoryState },
      ),
    [navigate, search, isOpen, state],
  );

  const close = useCallback(() => {
    // Opened from the list: go back, so Forward reopens it. Opened from a link: there is no list
    // entry to go back to, so replace the URL with the list instead of leaving the app.
    if (openedFromList) navigate(-1);
    else navigate({ pathname: listPath, search }, { replace: true });
  }, [navigate, openedFromList, search]);

  return {
    view,
    /** Shows a request's details, e.g. "WR-1042". */
    openDetails: show,
    /** Shows the form to report a new request. */
    openReport: useCallback(() => show(newSegment), [show]),
    close,
  };
}
