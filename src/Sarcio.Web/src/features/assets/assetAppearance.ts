import type { ChipAppearance } from '../../components/controls/chipAppearance';
import type { AssetCategory, AssetStatus } from './types';

/** How a category is shown: its name and an icon (an Iconify name from the Lucide set). */
interface CategoryAppearance {
  label: string;
  icon: string;
}

export const categoryAppearance: Record<AssetCategory, CategoryAppearance> = {
  Press: { label: 'Press', icon: 'i-lucide-shrink' },
  Cnc: { label: 'CNC', icon: 'i-lucide-cog' },
  Conveyor: { label: 'Conveyor', icon: 'i-lucide-move-right' },
  Robot: { label: 'Robot', icon: 'i-lucide-bot' },
  Welding: { label: 'Welding', icon: 'i-lucide-flame' },
  Compressor: { label: 'Compressor', icon: 'i-lucide-wind' },
  Oven: { label: 'Oven', icon: 'i-lucide-thermometer' },
  Packaging: { label: 'Packaging', icon: 'i-lucide-package' },
  Facility: { label: 'Facility', icon: 'i-lucide-factory' },
  Other: { label: 'Other', icon: 'i-lucide-shapes' },
};

/** Status chips: active equipment is green, retired equipment is muted. */
export const assetStatusAppearance: Record<AssetStatus, ChipAppearance> = {
  Active: { label: 'Active', color: 'success', icon: 'i-lucide-circle-check' },
  Retired: { label: 'Retired', color: 'neutral', variant: 'outline', icon: 'i-lucide-archive' },
};

/** How a piece of equipment is named in pickers and links, e.g. "PRS-03 · Press 3"; just the tag if the name is unknown. */
export function assetLabel({ assetTag, name }: { assetTag: string; name: string }): string {
  return name ? `${assetTag} · ${name}` : assetTag;
}
