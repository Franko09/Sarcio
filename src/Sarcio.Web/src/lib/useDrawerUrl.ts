import { useCallback } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router';

/** Set on the history entry when the list opens the drawer, so closing can just go back. */
interface DrawerHistoryState {
  openedFromList?: boolean;
}

/**
 * A side drawer over a list, kept in the URL as one segment after the list's path
 * (/requests/WR-1042, /equipment/PRS-03) so it can be bookmarked and shared. The list's filters stay
 * in the query string, and Back closes the drawer.
 *
 * @param listPath The list's path, e.g. "/equipment".
 * @param param The route parameter holding the segment, e.g. "tag" for "equipment/:tag?".
 */
export function useDrawerUrl(listPath: string, param: string) {
  const segment = useParams()[param];
  const { search, state } = useLocation();
  const navigate = useNavigate();
  const openedFromList = (state as DrawerHistoryState | null)?.openedFromList === true;
  const isOpen = segment !== undefined;

  const open = useCallback(
    (next: string) =>
      navigate(
        { pathname: `${listPath}/${encodeURIComponent(next)}`, search },
        // Changing what an open drawer shows replaces the entry, so Back still closes it.
        isOpen
          ? { replace: true, state }
          : { state: { openedFromList: true } satisfies DrawerHistoryState },
      ),
    [navigate, listPath, search, isOpen, state],
  );

  const close = useCallback(() => {
    // Opened from the list: go back, so Forward reopens it. Opened from a link: there is no list
    // entry to go back to, so replace the URL with the list instead of leaving the app.
    if (openedFromList) navigate(-1);
    else navigate({ pathname: listPath, search }, { replace: true });
  }, [navigate, listPath, openedFromList, search]);

  return {
    /** The segment the drawer shows, e.g. "PRS-03", or undefined while it is closed. */
    segment,
    /** Opens the drawer on a segment, or switches an open drawer to it. */
    open,
    close,
  };
}
