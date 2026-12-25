import { useCallback } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router';

const listPath = '/requests';

/** Set on the history entry when the list opens the drawer, so closing can just go back. */
interface DrawerHistoryState {
  openedFromList?: boolean;
}

/**
 * Which request the details drawer shows, kept in the URL (/requests/WR-1042) so it can be
 * bookmarked and shared. The list filters stay in the query string, and Back closes the drawer.
 */
export function useRequestDrawer() {
  const { number } = useParams();
  const { search, state } = useLocation();
  const navigate = useNavigate();
  const openedFromList = (state as DrawerHistoryState | null)?.openedFromList === true;

  const open = useCallback(
    (requestNumber: string) =>
      navigate(
        { pathname: `${listPath}/${encodeURIComponent(requestNumber)}`, search },
        // Switching requests while the drawer is open replaces the entry, so Back still closes it.
        number
          ? { replace: true, state }
          : { state: { openedFromList: true } satisfies DrawerHistoryState },
      ),
    [navigate, search, number, state],
  );

  const close = useCallback(() => {
    // Opened from the list: go back, so Forward reopens it. Opened from a link: there is no list
    // entry to go back to, so replace the URL with the list instead of leaving the app.
    if (openedFromList) navigate(-1);
    else navigate({ pathname: listPath, search }, { replace: true });
  }, [navigate, openedFromList, search]);

  return { number, open, close };
}
