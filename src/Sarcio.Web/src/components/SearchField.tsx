import InputAdornment from '@mui/material/InputAdornment';
import TextField from '@mui/material/TextField';
import SearchRounded from '@mui/icons-material/SearchRounded';

interface SearchFieldProps {
  value: string;
  onChange: (value: string) => void;
  /** Says what is searched, e.g. "Search number, title or machine". */
  placeholder: string;
  /** Names the box for screen readers, e.g. "Search requests". */
  label: string;
}

/** The search box at the start of a filter bar. */
export default function SearchField({ value, onChange, placeholder, label }: SearchFieldProps) {
  return (
    <TextField
      size="small"
      placeholder={placeholder}
      value={value}
      onChange={(event) => onChange(event.target.value)}
      sx={{ flex: { sm: '1 1 240px' }, maxWidth: { sm: 360 } }}
      slotProps={{
        input: {
          startAdornment: (
            <InputAdornment position="start">
              <SearchRounded fontSize="small" />
            </InputAdornment>
          ),
        },
        htmlInput: { 'aria-label': label },
      }}
    />
  );
}
