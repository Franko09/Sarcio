import type { ReactElement } from 'react';
import AirRounded from '@mui/icons-material/AirRounded';
import ArchiveOutlined from '@mui/icons-material/ArchiveOutlined';
import CategoryRounded from '@mui/icons-material/CategoryRounded';
import CheckCircleOutlineRounded from '@mui/icons-material/CheckCircleOutlineRounded';
import CompressRounded from '@mui/icons-material/CompressRounded';
import FactoryRounded from '@mui/icons-material/FactoryRounded';
import Inventory2Rounded from '@mui/icons-material/Inventory2Rounded';
import LocalFireDepartmentRounded from '@mui/icons-material/LocalFireDepartmentRounded';
import PrecisionManufacturingRounded from '@mui/icons-material/PrecisionManufacturingRounded';
import SmartToyRounded from '@mui/icons-material/SmartToyRounded';
import ThermostatRounded from '@mui/icons-material/ThermostatRounded';
import TrendingFlatRounded from '@mui/icons-material/TrendingFlatRounded';
import type { ChipAppearance } from '../../components/chipAppearance';
import type { AssetCategory, AssetStatus } from './types';

/** How a category is shown: its name and an icon. */
interface CategoryAppearance {
  label: string;
  icon: ReactElement;
}

export const categoryAppearance: Record<AssetCategory, CategoryAppearance> = {
  Press: { label: 'Press', icon: <CompressRounded /> },
  Cnc: { label: 'CNC', icon: <PrecisionManufacturingRounded /> },
  Conveyor: { label: 'Conveyor', icon: <TrendingFlatRounded /> },
  Robot: { label: 'Robot', icon: <SmartToyRounded /> },
  Welding: { label: 'Welding', icon: <LocalFireDepartmentRounded /> },
  Compressor: { label: 'Compressor', icon: <AirRounded /> },
  Oven: { label: 'Oven', icon: <ThermostatRounded /> },
  Packaging: { label: 'Packaging', icon: <Inventory2Rounded /> },
  Facility: { label: 'Facility', icon: <FactoryRounded /> },
  Other: { label: 'Other', icon: <CategoryRounded /> },
};

/** Status chips: active equipment is green, retired equipment is muted. */
export const assetStatusAppearance: Record<AssetStatus, ChipAppearance> = {
  Active: { label: 'Active', color: 'success', icon: <CheckCircleOutlineRounded /> },
  Retired: { label: 'Retired', color: 'default', variant: 'outlined', icon: <ArchiveOutlined /> },
};

/** How a piece of equipment is named in pickers and links, e.g. "PRS-03 · Press 3"; just the tag if the name is unknown. */
export function assetLabel({ assetTag, name }: { assetTag: string; name: string }): string {
  return name ? `${assetTag} · ${name}` : assetTag;
}
