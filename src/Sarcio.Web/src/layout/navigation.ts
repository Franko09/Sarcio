export interface NavItem {
  label: string;
  path: string;
  /** An Iconify name from the Lucide set, e.g. "i-lucide-users". */
  icon: string;
}

/** Pages shown in the side navigation, in order. */
export const navItems: NavItem[] = [
  { label: 'Requests', path: '/requests', icon: 'i-lucide-clipboard-list' },
  { label: 'Equipment', path: '/equipment', icon: 'i-lucide-factory' },
  { label: 'Users', path: '/users', icon: 'i-lucide-users' },
  { label: 'Roles', path: '/roles', icon: 'i-lucide-shield-check' },
];

/** The navigation item for a URL path, if any. */
export function findNavItem(pathname: string): NavItem | undefined {
  return navItems.find((item) => pathname === item.path || pathname.startsWith(`${item.path}/`));
}
