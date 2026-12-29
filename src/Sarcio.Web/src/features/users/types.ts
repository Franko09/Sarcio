import type { RequestCounts } from '../workRequests/types';

export const userRoles = ['Operator', 'Technician', 'Supervisor'] as const;
export type UserRole = (typeof userRoles)[number];

export const userStatuses = ['Active', 'Deactivated'] as const;
export type UserStatus = (typeof userStatuses)[number];

/** A person who uses the shop floor: operator, technician or supervisor. Matches the API's UserResponse. */
export interface User {
  /** GUID; identifies the user in URLs, since names aren't unique. */
  id: string;
  name: string;
  role: UserRole;
  email: string | null;
  /** A phone number or extension, as people write it, e.g. "x214". */
  phone: string | null;
  /** Team or shift, e.g. "Day shift". */
  team: string | null;
  status: UserStatus;
  /** ISO 8601 date and time they were deactivated, or null while active. */
  deactivatedAt: string | null;
  /** How many requests they reported. */
  reported: RequestCounts;
  /** How many requests they are assigned, as a technician. */
  assigned: RequestCounts;
  /** Opaque token sent back with changes, so the API can refuse a save over someone else's. */
  version: string;
}

/** What the user form holds: text as typed, and no role until one is chosen. */
export interface UserValues {
  name: string;
  role: UserRole | '';
  email: string;
  phone: string;
  team: string;
}
