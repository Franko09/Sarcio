import type { Permission } from '../roles/types';

/** Who is signed in. Matches the API's CurrentUserResponse. */
export interface CurrentUser {
  id: string;
  name: string;
  roleName: string;
  email: string | null;
  /** What their role allows. */
  permissions: Permission[];
}

/** What the sign-in form holds. */
export interface SignInValues {
  email: string;
  password: string;
  /** Keep the session after the browser closes. */
  keepSignedIn: boolean;
}

/** What the account setup form holds: the new password, typed twice. */
export interface SetupValues {
  password: string;
  confirmation: string;
}

/** The values of a setup link, from its address: `/setup?user=…&token=…`. */
export interface SetupLink {
  user: string;
  token: string;
}
