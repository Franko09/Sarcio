import type { ReactNode } from 'react';
import AssignmentRoundedIcon from '@mui/icons-material/AssignmentRounded';
import GroupRoundedIcon from '@mui/icons-material/GroupRounded';
import PrecisionManufacturingRoundedIcon from '@mui/icons-material/PrecisionManufacturingRounded';

export interface NavItem {
  label: string;
  path: string;
  icon: ReactNode;
}

/** Pages shown in the side navigation, in order. */
export const navItems: NavItem[] = [
  { label: 'Requests', path: '/requests', icon: <AssignmentRoundedIcon /> },
  { label: 'Equipment', path: '/equipment', icon: <PrecisionManufacturingRoundedIcon /> },
  { label: 'Users', path: '/users', icon: <GroupRoundedIcon /> },
];

/** The navigation item for a URL path, if any. */
export function findNavItem(pathname: string): NavItem | undefined {
  return navItems.find(
    (item) => pathname === item.path || pathname.startsWith(`${item.path}/`),
  );
}
