import Autocomplete from '@mui/material/Autocomplete';
import TextField from '@mui/material/TextField';

interface ChoiceFilterProps<T> {
  /** What is filtered on, e.g. "Asset": the field's accessible name, and its placeholder "Asset: All". */
  label: string;
  options: readonly T[];
  /** The chosen option's key, or '' for all. */
  value: string;
  onChange: (key: string) => void;
  keyOf: (option: T) => string;
  labelOf: (option: T) => string;
  /** Stands in for a chosen key that isn't among the options, e.g. from a typed link, so it stays shown. */
  missing: (key: string) => T;
  noOptionsText: string;
}

/** A filter above a list that narrows it to one choice, searching the options as you type. */
export default function ChoiceFilter<T>({
  label,
  options,
  value,
  onChange,
  keyOf,
  labelOf,
  missing,
  noOptionsText,
}: ChoiceFilterProps<T>) {
  const chosen = value ? (options.find((option) => keyOf(option) === value) ?? missing(value)) : null;
  const shown = chosen && !options.includes(chosen) ? [chosen, ...options] : options;

  return (
    <Autocomplete
      size="small"
      options={shown}
      value={chosen}
      onChange={(_, option) => onChange(option ? keyOf(option) : '')}
      getOptionLabel={labelOf}
      getOptionKey={keyOf}
      isOptionEqualToValue={(option, selected) => keyOf(option) === keyOf(selected)}
      noOptionsText={noOptionsText}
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
          placeholder={`${label}: All`}
          slotProps={{ ...params.slotProps, htmlInput: { ...params.slotProps.htmlInput, 'aria-label': label } }}
        />
      )}
    />
  );
}
