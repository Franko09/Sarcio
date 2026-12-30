import type { FieldErrors } from '../../lib/api';
import { withoutPasses } from '../../lib/validation';
import type { MfaRequirement, SignInSettingsValues } from './types';

/** The words for each choice of who must use MFA. */
export const mfaRequirementLabels: Record<MfaRequirement, { label: string; description: string }> = {
  Nobody: { label: 'Nobody', description: 'Anyone may turn MFA on for themselves.' },
  Everyone: { label: 'Everyone', description: 'Everyone who signs in with a password.' },
  ChosenRoles: { label: 'People with chosen roles', description: 'For example, administrators and supervisors.' },
};

/** Checks the sign-in settings form with the same messages as the API. */
export function validateSignInSettings(values: SignInSettingsValues): FieldErrors {
  return withoutPasses({
    mfaRoleIds:
      values.mfaRequirement === 'ChosenRoles' && values.mfaRoleIds.length === 0
        ? 'Choose at least one role.'
        : undefined,
  });
}

/** Ticks or unticks a role, keeping the order of `allIds` so the values compare equal however they were ticked. */
export function toggleRole(
  chosen: readonly string[],
  roleId: string,
  on: boolean,
  allIds: readonly string[],
): string[] {
  const next = new Set(chosen);
  if (on) next.add(roleId);
  else next.delete(roleId);
  return allIds.filter((id) => next.has(id));
}
