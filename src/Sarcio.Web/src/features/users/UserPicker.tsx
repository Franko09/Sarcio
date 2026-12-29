import Autocomplete from '@mui/material/Autocomplete';
import OutlinedInput from '@mui/material/OutlinedInput';
import Typography from '@mui/material/Typography';
import type { FieldInputProps } from '../../components/FormField';
import { useUsers } from './useUsers';

interface UserPickerProps {
  input: FieldInputProps;
  /** The chosen user's id, or '' for none. */
  value: string;
  onChange: (userId: string) => void;
  placeholder: string;
}

/** Picks an active user, searching by name. Loads the user list itself. */
export default function UserPicker({ input: { id, ...describedBy }, value, onChange, placeholder }: UserPickerProps) {
  const { state, retry } = useUsers();
  const users = state.status === 'loaded' ? state.data : [];
  const options = users.filter((user) => user.status === 'Active');

  return (
    <Autocomplete
      id={id}
      options={options}
      value={options.find((user) => user.id === value) ?? null}
      onChange={(_, user) => onChange(user?.id ?? '')}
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
          placeholder={placeholder}
          inputProps={{ ...slotProps.htmlInput, ...describedBy }}
        />
      )}
    />
  );
}
