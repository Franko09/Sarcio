import Autocomplete from '@mui/material/Autocomplete';
import TextField from '@mui/material/TextField';
import ToggleButton from '@mui/material/ToggleButton';
import WarningAmberRounded from '@mui/icons-material/WarningAmberRounded';
import FilterBar from '../../components/FilterBar';
import MultiSelectFilter from '../../components/MultiSelectFilter';
import SearchField from '../../components/SearchField';
import { assetLabel } from '../assets/assetAppearance';
import type { RequestFilters } from './filters';
import { priorityAppearance, statusAppearance } from './requestAppearance';
import { prioritiesByUrgency, statuses } from './types';
import type { RequestAsset } from './types';

const statusOptions = statuses.map((value) => ({ value, label: statusAppearance[value].label }));
// Most urgent first, the way a supervisor reads it.
const priorityOptions = prioritiesByUrgency.map((value) => ({ value, label: priorityAppearance[value].label }));

interface RequestFilterBarProps {
  filters: RequestFilters;
  /** The equipment to filter by: what the loaded requests are about. */
  assets: readonly RequestAsset[];
  onChange: (change: Partial<RequestFilters>) => void;
  onClear: () => void;
  /** Whether the filters differ from the default view. */
  canClear: boolean;
}

/** Search box and filters above the request list. */
export default function RequestFilterBar({ filters, assets, onChange, onClear, canClear }: RequestFilterBarProps) {
  // A link can name equipment without requests yet; keep it shown, by its tag.
  const chosen = filters.assetTag
    ? (assets.find((asset) => asset.assetTag === filters.assetTag) ?? { assetTag: filters.assetTag, name: '' })
    : null;
  const options = chosen && !assets.includes(chosen) ? [chosen, ...assets] : assets;

  return (
    <FilterBar onClear={onClear} canClear={canClear}>
      <SearchField
        value={filters.search}
        onChange={(search) => onChange({ search })}
        placeholder="Search number, title or asset"
        label="Search requests"
      />
      <MultiSelectFilter
        label="Status"
        options={statusOptions}
        selected={filters.statuses}
        onChange={(selected) => onChange({ statuses: selected })}
      />
      <MultiSelectFilter
        label="Priority"
        options={priorityOptions}
        selected={filters.priorities}
        onChange={(selected) => onChange({ priorities: selected })}
      />
      <Autocomplete
        size="small"
        options={options}
        value={chosen}
        onChange={(_, asset) => onChange({ assetTag: asset?.assetTag ?? '' })}
        getOptionLabel={assetLabel}
        isOptionEqualToValue={(option, value) => option.assetTag === value.assetTag}
        noOptionsText="No equipment matches."
        sx={{
          width: { sm: 220 },
          // Match the other filters: plain buttons sized to the small field, and the label in normal text.
          '& .MuiAutocomplete-popupIndicator, & .MuiAutocomplete-clearIndicator': {
            width: 28,
            height: 28,
            border: 'none',
            bgcolor: 'transparent',
          },
          '& input::placeholder': { color: 'text.primary', opacity: 1 },
        }}
        renderInput={(params) => (
          <TextField
            {...params}
            placeholder="Asset: All"
            slotProps={{ ...params.slotProps, htmlInput: { ...params.slotProps.htmlInput, 'aria-label': 'Asset' } }}
          />
        )}
      />
      <ToggleButton
        value="overdue"
        size="small"
        selected={filters.overdueOnly}
        onChange={() => onChange({ overdueOnly: !filters.overdueOnly })}
        sx={{ height: '2.25rem', py: 0, gap: 0.75 }}
      >
        <WarningAmberRounded fontSize="small" />
        Overdue only
      </ToggleButton>
    </FilterBar>
  );
}
