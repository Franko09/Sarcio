import type { CodeValues, SetupValues, SignInValues } from './types';

/** The sign-in form when it opens: empty, for this browser session only. */
export const emptySignInValues: SignInValues = { email: '', password: '', keepSignedIn: false };

/** The setup form when it opens. */
export const emptySetupValues: SetupValues = { password: '', confirmation: '' };

/** The code step when it opens. */
export const emptyCodeValues: CodeValues = { code: '', rememberDevice: false };
