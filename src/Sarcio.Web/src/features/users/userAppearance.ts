import type { ChipAppearance } from '../../components/controls/chipAppearance';
import type { UserRole, UserStatus } from './types';

/** Role chips: technicians stand out, since they are the ones assigned repairs. */
export const roleAppearance: Record<UserRole, ChipAppearance> = {
  Operator: { label: 'Operator', color: 'neutral', icon: 'i-lucide-hard-hat' },
  Technician: { label: 'Technician', color: 'info', icon: 'i-lucide-wrench' },
  Supervisor: { label: 'Supervisor', color: 'primary', icon: 'i-lucide-user-cog' },
};

/** Status chips: active users are green, deactivated ones are muted. */
export const userStatusAppearance: Record<UserStatus, ChipAppearance> = {
  Active: { label: 'Active', color: 'success', icon: 'i-lucide-circle-check' },
  Deactivated: { label: 'Deactivated', color: 'neutral', variant: 'outline', icon: 'i-lucide-ban' },
};
