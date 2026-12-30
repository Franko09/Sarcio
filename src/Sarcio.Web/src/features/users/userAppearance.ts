import type { ChipAppearance } from '../../components/controls/chipAppearance';
import type { User, UserAccess, UserStatus } from './types';

/** A user's role chip: roles that take repairs stand out, since those are the people requests are assigned to. */
export function roleAppearanceOf(user: Pick<User, 'roleName' | 'takesRepairs'>): ChipAppearance {
  return user.takesRepairs
    ? { label: user.roleName, color: 'info', icon: 'i-lucide-wrench' }
    : { label: user.roleName, color: 'neutral', icon: 'i-lucide-shield' };
}

/** Status chips: active users are green, deactivated ones are muted. */
export const userStatusAppearance: Record<UserStatus, ChipAppearance> = {
  Active: { label: 'Active', color: 'success', icon: 'i-lucide-circle-check' },
  Deactivated: { label: 'Deactivated', color: 'neutral', variant: 'outline', icon: 'i-lucide-ban' },
};

/** Sign-in chips: who can sign in, who was sent a link, and who can't. */
export const userAccessAppearance: Record<UserAccess, ChipAppearance> = {
  None: { label: 'No access', color: 'neutral', variant: 'outline', icon: 'i-lucide-lock' },
  Pending: { label: 'Setup link sent', color: 'info', variant: 'outline', icon: 'i-lucide-mail' },
  Active: { label: 'Can sign in', color: 'success', variant: 'outline', icon: 'i-lucide-key-round' },
};
