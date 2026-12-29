import ToggleButton from '@mui/material/ToggleButton';
import WarningAmberRounded from '@mui/icons-material/WarningAmberRounded';
import ChoiceFilter from '../../components/ChoiceFilter';
import FilterBar from '../../components/FilterBar';
import MultiSelectFilter from '../../components/MultiSelectFilter';
import SearchField from '../../components/SearchField';
import { assetLabel } from '../assets/assetAppearance';
import type { RequestFilters } from './filters';
import { priorityAppearance, statusAppearance } from './requestAppearance';
import { prioritiesByUrgency, statuses } from './types';
import type { RequestAsset, RequestUser } from './types';

const statusOptions = statuses.map((value) => ({ value, label: statusAppearance[value].label }));
// Most urgent first, the way a supervisor reads it.
const priorityOptions = prioritiesByUrgency.map((value) => ({ value, label: priorityAppearance[value].label }));

interface RequestFilterBarProps {
  filters: RequestFilters;
  /** The equipment to filter by: what the loaded requests are about. */
  assets: readonly RequestAsset[];
  /** The people to filter by: who reported the loaded requests. */
  reporters: readonly RequestUser[];
  /** The technicians to filter by: who the loaded requests are assigned to. */
  assignees: readonly RequestUser[];
  onChange: (change: Partial<RequestFilters>) => void;
  onClear: () => void;
  /** Whether the filters differ from the default view. */
  canClear: boolean;
}

/** Search box and filters above the request list. */
export default function RequestFilterBar({ filters, assets, reporters, assignees, onChange, onClear, canClear }: RequestFilterBarProps) {
  return (
    <FilterBar onClear={onClear} canClear={canClear}>
      <SearchField
        value={filters.search}
        onChange={(search) => onChange({ search })}
        placeholder="Search number, title, asset or person"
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
      <ChoiceFilter
        label="Asset"
        options={assets}
        value={filters.assetTag}
        onChange={(assetTag) => onChange({ assetTag })}
        keyOf={(asset) => asset.assetTag}
        labelOf={assetLabel}
        // A link can name equipment without requests yet; keep it shown, by its tag.
        missing={(assetTag) => ({ assetTag, name: '' })}
        noOptionsText="No equipment matches."
      />
      <ChoiceFilter
        label="Reported by"
        options={reporters}
        value={filters.reportedById}
        onChange={(reportedById) => onChange({ reportedById })}
        keyOf={(user) => user.id}
        labelOf={(user) => user.name}
        missing={(id) => ({ id, name: 'Someone without requests' })}
        noOptionsText="No one matches."
      />
      <ChoiceFilter
        label="Assigned to"
        options={assignees}
        value={filters.assignedToId}
        onChange={(assignedToId) => onChange({ assignedToId })}
        keyOf={(user) => user.id}
        labelOf={(user) => user.name}
        missing={(id) => ({ id, name: 'Someone without requests' })}
        noOptionsText="No one matches."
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
