import { useCallback } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router';

/** The URL segment for a drawer's create form, e.g. /requests/new. Lower case, unlike any stored id. */
const createSegment = 'new';

/** What a list's drawer shows: one record's details, the form to create one, or nothing (closed). */
export type DrawerView = { kind: 'details'; id: string } | { kind: 'create' } | undefined;

/** A key that changes when the drawer should show something else. */
export const drawerViewKey = (view: NonNullable<DrawerView>) => (view.kind === 'details' ? view.id : view.kind);

/** Set on the history entry when the list opens the drawer, so closing can just go back. */
interface DrawerHistoryState {
  openedFromList?: boolean;
}

/** The page address of a record's drawer over its list, e.g. "/equipment/PRS-03": for links to it. */
export function drawerPath(listPath: string, id: string): string {
  return `${listPath}/${encodeURIComponent(id)}`;
}

/**
 * A side drawer over a list, kept in the URL as one segment after the list's path
 * (/requests/WR-1042, /equipment/PRS-03, /equipment/new) so it can be bookmarked and shared. The
 * list's filters stay in the query string, and Back closes the drawer.
 *
 * @param listPath The list's path, e.g. "/equipment".
 * @param param The route parameter holding the segment, e.g. "tag" for "equipment/:tag?".
 */
export function useDrawerUrl(listPath: string, param: string) {
  const segment = useParams()[param];
  const { search, state } = useLocation();
  const navigate = useNavigate();
  const openedFromList = (state as DrawerHistoryState | null)?.openedFromList === true;

  let view: DrawerView;
  // Case-sensitive: ids are stored in upper case, so "NEW" would still be a record's details.
  if (segment === createSegment) view = { kind: 'create' };
  else if (segment) view = { kind: 'details', id: segment };

  const isOpen = view !== undefined;
  const show = useCallback(
    (next: string) =>
      navigate(
        { pathname: drawerPath(listPath, next), search },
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
    view,
    /** Shows a record's details, e.g. "WR-1042" or "PRS-03". */
    openDetails: show,
    /** Shows the form to create a record. */
    openCreate: useCallback(() => show(createSegment), [show]),
    close,
  };
}
