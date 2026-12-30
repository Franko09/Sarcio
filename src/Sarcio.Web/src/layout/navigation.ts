import type { Permission } from '../features/roles/types';

export interface NavItem {
  label: string;
  path: string;
  /** An Iconify name from the Lucide set, e.g. "i-lucide-users". */
  icon: string;
  /** The page opens for anyone holding one of these. Keep in step with the API's view endpoints. */
  permissions: readonly Permission[];
}

/** Pages shown in the side navigation, in order. */
export const navItems: NavItem[] = [
  { label: 'Requests', path: '/requests', icon: 'i-lucide-clipboard-list', permissions: ['ViewRequests'] },
  { label: 'Equipment', path: '/equipment', icon: 'i-lucide-factory', permissions: ['ViewEquipment'] },
  { label: 'Users', path: '/users', icon: 'i-lucide-users', permissions: ['ViewUsers'] },
  { label: 'Roles', path: '/roles', icon: 'i-lucide-shield-check', permissions: ['ViewUsers', 'ManageRoles'] },
];

/** The navigation item for a URL path, if any. */
export function findNavItem(pathname: string): NavItem | undefined {
  return navItems.find((item) => pathname === item.path || pathname.startsWith(`${item.path}/`));
}

/**
 * Whether someone holding `held` may open the page: pages outside the navigation (such as "not found")
 * open for everyone, and so does every page while who is signed in isn't known (the page then shows its
 * own loading error).
 */
export function canOpen(item: NavItem | undefined, held: readonly Permission[] | undefined): boolean {
  return !item || !held || item.permissions.some((permission) => held.includes(permission));
}

/** The navigation items someone holding `held` may open, in order. */
export function visibleNavItems(held: readonly Permission[] | undefined): NavItem[] {
  return navItems.filter((item) => canOpen(item, held));
}
