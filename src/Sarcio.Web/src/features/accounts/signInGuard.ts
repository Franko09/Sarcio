import type { Router } from 'vue-router';
import { onUnauthorized } from '../../lib/api';
import { clearCurrentUser, loadCurrentUser, useCurrentUser } from './useCurrentUser';

declare module 'vue-router' {
  interface RouteMeta {
    /** Open without signing in, such as the sign-in page itself. */
    public?: boolean;
    /** The page's name in the top bar, for pages outside the side menu. */
    title?: string;
  }
}

/** The sign-in page's address, with where to go back to and whether a session just ended. */
export function signInLocation(returnTo: string, sessionEnded = false) {
  return { path: '/sign-in', query: { returnTo, ...(sessionEnded ? { ended: '1' } : {}) } };
}

/**
 * Sends anyone not signed in to the sign-in page, which brings them back to the page they asked for.
 * When a session ends while the app is open (it expired, or their access was removed), the next API
 * call answers 401 and they are sent there too, told why.
 */
export function installSignInGuard(router: Router) {
  const { currentUser } = useCurrentUser();

  router.beforeEach(async (to) => {
    if (to.meta.public) return true;
    try {
      return (await loadCurrentUser()) ? true : signInLocation(to.fullPath);
    } catch {
      // The API couldn't be reached: open the page anyway, which shows its own error with Retry.
      return true;
    }
  });

  onUnauthorized(() => {
    if (!currentUser.value) return;
    clearCurrentUser();
    void router.push(signInLocation(router.currentRoute.value.fullPath, true));
  });
}
