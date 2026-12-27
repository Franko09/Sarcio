import ToggleButton from '@mui/material/ToggleButton';
import WarningAmberRounded from '@mui/icons-material/WarningAmberRounded';
import FilterBar from '../../components/FilterBar';
import MultiSelectFilter from '../../components/MultiSelectFilter';
import SearchField from '../../components/SearchField';
import type { RequestFilters } from './filters';
import { priorityAppearance, statusAppearance } from './requestAppearance';
import { prioritiesByUrgency, statuses } from './types';

const statusOptions = statuses.map((value) => ({ value, label: statusAppearance[value].label }));
// Most urgent first, the way a supervisor reads it.
const priorityOptions = prioritiesByUrgency.map((value) => ({ value, label: priorityAppearance[value].label }));

interface RequestFilterBarProps {
  filters: RequestFilters;
  onChange: (change: Partial<RequestFilters>) => void;
  onClear: () => void;
  /** Whether the filters differ from the default view. */
  canClear: boolean;
}

/** Search box and filters above the request list. */
export default function RequestFilterBar({ filters, onChange, onClear, canClear }: RequestFilterBarProps) {
  return (
    <FilterBar onClear={onClear} canClear={canClear}>
      <SearchField
        value={filters.search}
        onChange={(search) => onChange({ search })}
        placeholder="Search number, title or machine"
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
