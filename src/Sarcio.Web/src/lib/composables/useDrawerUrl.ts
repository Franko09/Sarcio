import { computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';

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

/** What the drawer shows for the URL segment after the list's path, if any. */
export function drawerViewOf(segment: unknown): DrawerView {
  if (typeof segment !== 'string' || segment === '') return undefined;
  // Case-sensitive: ids are stored in upper case, so "NEW" would still be a record's details.
  return segment === createSegment ? { kind: 'create' } : { kind: 'details', id: segment };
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
  const route = useRoute();
  const router = useRouter();
  const view = computed(() => drawerViewOf(route.params[param]));
  const openedFromList = () => (window.history.state as DrawerHistoryState | null)?.openedFromList === true;

  const show = (next: string) => {
    const target = { path: drawerPath(listPath, next), query: route.query };
    // Changing what an open drawer shows replaces the entry, so Back still closes it.
    return view.value
      ? router.replace({ ...target, state: { openedFromList: openedFromList() } satisfies DrawerHistoryState })
      : router.push({ ...target, state: { openedFromList: true } satisfies DrawerHistoryState });
  };

  return {
    view,
    /** Shows a record's details, e.g. "WR-1042" or "PRS-03". */
    openDetails: show,
    /** Shows the form to create a record. */
    openCreate: () => show(createSegment),
    close: () => {
      // Opened from the list: go back, so Forward reopens it. Opened from a link: there is no list
      // entry to go back to, so replace the URL with the list instead of leaving the app.
      if (openedFromList()) router.back();
      else router.replace({ path: listPath, query: route.query });
    },
  };
}
