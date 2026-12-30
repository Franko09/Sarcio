/** Everything the app lets people do. Keep in step with Permission.cs; labels and areas come from the API. */
export const permissions = [
  'ViewRequests',
  'ReportRequests',
  'EditRequests',
  'AssignRequests',
  'CancelRequests',
  'TakeRepairs',
  'ViewEquipment',
  'ManageEquipment',
  'ViewUsers',
  'ManageUsers',
  'ManageAccess',
  'ManageRoles',
  'ManageSignInSettings',
] as const;
export type Permission = (typeof permissions)[number];

/** A permission in the catalogue: the area it belongs to and what it allows. Matches the API's PermissionInfo. */
export interface PermissionInfo {
  permission: Permission;
  /** e.g. "Requests". */
  area: string;
  /** What it allows, in people's words, e.g. "Be assigned repairs". */
  label: string;
}

/** What a group of people may do. Matches the API's RoleResponse. */
export interface Role {
  /** GUID; identifies the role in URLs. */
  id: string;
  name: string;
  description: string | null;
  /** The built-in Administrator role: every permission, never deleted. */
  isAdministrator: boolean;
  permissions: Permission[];
  /** How many users, active or not, have it. */
  userCount: number;
  /** Opaque token sent back with changes, so the API can refuse a save over someone else's. */
  version: string;
}

/** What the role form holds. */
export interface RoleValues {
  name: string;
  description: string;
  permissions: Permission[];
}
