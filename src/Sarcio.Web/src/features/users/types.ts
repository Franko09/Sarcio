import type { RequestCounts } from '../workRequests/types';

export const userStatuses = ['Active', 'Deactivated'] as const;
export type UserStatus = (typeof userStatuses)[number];

/** Whether they can sign in: no access, a setup link sent and not used yet, or a password chosen. */
export const userAccesses = ['None', 'Pending', 'Active'] as const;
export type UserAccess = (typeof userAccesses)[number];

/** A person who uses the shop floor, such as an operator or a technician. Matches the API's UserResponse. */
export interface User {
  /** GUID; identifies the user in URLs, since names aren't unique. */
  id: string;
  name: string;
  /** Their role, which sets what they may do. */
  roleId: string;
  roleName: string;
  /** Whether their role can be assigned repairs (the TakeRepairs permission). */
  takesRepairs: boolean;
  email: string | null;
  /** A phone number or extension, as people write it, e.g. "x214". */
  phone: string | null;
  /** Team or shift, e.g. "Day shift". */
  team: string | null;
  status: UserStatus;
  /** ISO 8601 date and time they were deactivated, or null while active. */
  deactivatedAt: string | null;
  access: UserAccess;
  /** Whether they turned on multi-factor authentication. */
  hasMfa: boolean;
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
  /** The chosen role's id, or '' for none yet. */
  roleId: string;
  email: string;
  phone: string;
  team: string;
}
