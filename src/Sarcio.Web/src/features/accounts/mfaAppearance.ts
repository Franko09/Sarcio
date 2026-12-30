import type { ChipAppearance } from '../../components/controls/chipAppearance';

/** How "MFA on" or "MFA off" shows as a chip, on the Security page and in a user's drawer. */
export function mfaAppearance(isOn: boolean): ChipAppearance {
  return isOn
    ? { label: 'MFA on', color: 'success', variant: 'subtle', icon: 'i-lucide-shield-check' }
    : { label: 'MFA off', color: 'neutral', variant: 'outline', icon: 'i-lucide-shield' };
}
