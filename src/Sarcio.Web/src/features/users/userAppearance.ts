import type { ChipAppearance } from '../../components/controls/chipAppearance';
import type { UserAccess, UserRole, UserStatus } from './types';

/** Role chips: technicians stand out, since they are the ones assigned repairs, and administrators, who manage access. */
export const roleAppearance: Record<UserRole, ChipAppearance> = {
  Operator: { label: 'Operator', color: 'neutral', icon: 'i-lucide-hard-hat' },
  Technician: { label: 'Technician', color: 'info', icon: 'i-lucide-wrench' },
  Supervisor: { label: 'Supervisor', color: 'primary', icon: 'i-lucide-user-cog' },
  Administrator: { label: 'Administrator', color: 'warning', icon: 'i-lucide-shield-check' },
};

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
