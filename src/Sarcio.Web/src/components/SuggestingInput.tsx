import Autocomplete from '@mui/material/Autocomplete';
import OutlinedInput from '@mui/material/OutlinedInput';

interface SuggestingInputProps {
  /** From FormField's render prop, so the label and help text point at the input. */
  id: string;
  'aria-describedby'?: string;
  value: string;
  onChange: (value: string) => void;
  /** Values already recorded, e.g. every location, so the same one is spelled the same way. */
  suggestions: readonly string[];
  placeholder?: string;
  maxLength: number;
}

/** A free-text input that suggests values already recorded, such as a location or a team. */
export default function SuggestingInput({
  id,
  value,
  onChange,
  suggestions,
  placeholder,
  maxLength,
  ...describedBy
}: SuggestingInputProps) {
  return (
    <Autocomplete
      id={id}
      freeSolo
      options={suggestions}
      inputValue={value}
      onInputChange={(_, text) => onChange(text)}
      renderInput={({ slotProps }) => (
        <OutlinedInput
          {...slotProps.input}
          fullWidth
          placeholder={placeholder}
          inputProps={{ ...slotProps.htmlInput, ...describedBy, maxLength }}
        />
      )}
    />
  );
}
