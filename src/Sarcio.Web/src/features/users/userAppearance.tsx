import BlockRounded from '@mui/icons-material/BlockRounded';
import BuildRounded from '@mui/icons-material/BuildRounded';
import CheckCircleOutlineRounded from '@mui/icons-material/CheckCircleOutlineRounded';
import EngineeringRounded from '@mui/icons-material/EngineeringRounded';
import SupervisorAccountRounded from '@mui/icons-material/SupervisorAccountRounded';
import type { ChipAppearance } from '../../components/chipAppearance';
import type { UserRole, UserStatus } from './types';

/** Role chips: technicians stand out, since they are the ones assigned repairs. */
export const roleAppearance: Record<UserRole, ChipAppearance> = {
  Operator: { label: 'Operator', color: 'default', icon: <EngineeringRounded /> },
  Technician: { label: 'Technician', color: 'info', icon: <BuildRounded /> },
  Supervisor: { label: 'Supervisor', color: 'primary', icon: <SupervisorAccountRounded /> },
};

/** Status chips: active users are green, deactivated ones are muted. */
export const userStatusAppearance: Record<UserStatus, ChipAppearance> = {
  Active: { label: 'Active', color: 'success', icon: <CheckCircleOutlineRounded /> },
  Deactivated: { label: 'Deactivated', color: 'default', variant: 'outlined', icon: <BlockRounded /> },
};
