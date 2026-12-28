import FilterBar from '../../components/FilterBar';
import MultiSelectFilter from '../../components/MultiSelectFilter';
import SearchField from '../../components/SearchField';
import TextListFilter from '../../components/TextListFilter';
import type { UserFilters } from './filters';
import { roleAppearance, userStatusAppearance } from './userAppearance';
import { userRoles, userStatuses } from './types';

const roleOptions = userRoles.map((value) => ({ value, label: roleAppearance[value].label }));
const statusOptions = userStatuses.map((value) => ({ value, label: userStatusAppearance[value].label }));

interface UserFilterBarProps {
  filters: UserFilters;
  /** The teams to choose from: those recorded on the users. */
  teams: readonly string[];
  onChange: (change: Partial<UserFilters>) => void;
  onClear: () => void;
  /** Whether the filters differ from the default view. */
  canClear: boolean;
}

/** Search box and filters above the user list. */
export default function UserFilterBar({ filters, teams, onChange, onClear, canClear }: UserFilterBarProps) {
  return (
    <FilterBar onClear={onClear} canClear={canClear}>
      <SearchField
        value={filters.search}
        onChange={(search) => onChange({ search })}
        placeholder="Search name, email, phone or team"
        label="Search users"
      />
      <MultiSelectFilter
        label="Role"
        options={roleOptions}
        selected={filters.roles}
        onChange={(selected) => onChange({ roles: selected })}
      />
      <TextListFilter label="Team" recorded={teams} picked={filters.teams} onChange={(picked) => onChange({ teams: picked })} />
      <MultiSelectFilter
        label="Status"
        options={statusOptions}
        selected={filters.statuses}
        onChange={(selected) => onChange({ statuses: selected })}
      />
    </FilterBar>
  );
}
