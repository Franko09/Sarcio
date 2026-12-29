import Autocomplete from '@mui/material/Autocomplete';
import OutlinedInput from '@mui/material/OutlinedInput';
import Typography from '@mui/material/Typography';
import type { FieldInputProps } from '../../components/FormField';
import type { UserRole } from './types';
import { useUsers } from './useUsers';

interface UserPickerProps {
  input: FieldInputProps;
  /** The chosen user's id, or '' for none. */
  value: string;
  onChange: (userId: string) => void;
  placeholder: string;
  /** Only users with these roles; all roles when left out. */
  roles?: readonly UserRole[];
  /** A user to leave out, e.g. the technician a request already has. */
  excludeId?: string;
  /** A user to keep among the choices even if inactive or of another role, e.g. the technician a request has. */
  keepId?: string;
  /** Hides the clear button, when the choice can change but not be removed. */
  disableClearable?: boolean;
  autoFocus?: boolean;
}

/** Picks an active user, searching by name, optionally of some roles only. Loads the user list itself. */
export default function UserPicker({
  input: { id, ...describedBy },
  value,
  onChange,
  placeholder,
  roles,
  excludeId,
  keepId,
  disableClearable,
  autoFocus,
}: UserPickerProps) {
  const { state, retry } = useUsers();
  const users = state.status === 'loaded' ? state.data : [];
  const options = users.filter(
    (user) =>
      user.id === keepId ||
      (user.status === 'Active' && (!roles || roles.includes(user.role)) && user.id !== excludeId),
  );

  return (
    <Autocomplete
      id={id}
      options={options}
      value={options.find((user) => user.id === value) ?? null}
      onChange={(_, user) => onChange(user?.id ?? '')}
      disableClearable={disableClearable}
      getOptionLabel={(user) => user.name}
      // Keyed by id: two people can share a name.
      getOptionKey={(user) => user.id}
      // Names aren't unique: tell people with the same name apart by team, then role.
      renderOption={({ key, ...props }, user) => (
        <li key={key} {...props}>
          {user.name}
          <Typography component="span" variant="body2" sx={{ ml: 'auto', pl: 1.5, color: 'text.secondary' }}>
            {user.team ?? user.role}
          </Typography>
        </li>
      )}
      isOptionEqualToValue={(option, chosen) => option.id === chosen.id}
      loading={state.status === 'loading'}
      loadingText="Loading people…"
      noOptionsText={state.status === 'failed' ? "Couldn't load the people." : 'No one matches.'}
      onOpen={() => state.status === 'failed' && retry()}
      renderInput={({ slotProps }) => (
        <OutlinedInput
          {...slotProps.input}
          fullWidth
          autoFocus={autoFocus}
          placeholder={placeholder}
          inputProps={{ ...slotProps.htmlInput, ...describedBy }}
        />
      )}
    />
  );
}
