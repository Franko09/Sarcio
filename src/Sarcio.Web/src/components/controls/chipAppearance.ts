import type { BadgeProps } from '@nuxt/ui';

/** How a value is shown as a chip: its words, colour, style and icon. Give it to AppChip. */
export interface ChipAppearance {
  label: string;
  color: BadgeProps['color'];
  variant?: BadgeProps['variant'];
  /** An Iconify name from the Lucide set, e.g. "i-lucide-clock". */
  icon: string;
}
