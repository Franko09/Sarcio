import Button from '@mui/material/Button';
import InputAdornment from '@mui/material/InputAdornment';
import Stack from '@mui/material/Stack';
import TextField from '@mui/material/TextField';
import ToggleButton from '@mui/material/ToggleButton';
import FilterAltOffOutlined from '@mui/icons-material/FilterAltOffOutlined';
import SearchRounded from '@mui/icons-material/SearchRounded';
import WarningAmberRounded from '@mui/icons-material/WarningAmberRounded';
import MultiSelectFilter from '../../components/MultiSelectFilter';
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
    <Stack
      direction={{ xs: 'column', sm: 'row' }}
      spacing={1.5}
      useFlexGap
      sx={{ mb: 2, flexWrap: 'wrap', alignItems: { sm: 'center' } }}
    >
      <TextField
        size="small"
        placeholder="Search number, title or machine"
        value={filters.search}
        onChange={(event) => onChange({ search: event.target.value })}
        sx={{ flex: { sm: '1 1 240px' }, maxWidth: { sm: 360 } }}
        slotProps={{
          input: {
            startAdornment: (
              <InputAdornment position="start">
                <SearchRounded fontSize="small" />
              </InputAdornment>
            ),
          },
          htmlInput: { 'aria-label': 'Search requests' },
        }}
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
      <Button
        variant="text"
        size="small"
        startIcon={<FilterAltOffOutlined />}
        onClick={onClear}
        disabled={!canClear}
      >
        Clear filters
      </Button>
    </Stack>
  );
}
