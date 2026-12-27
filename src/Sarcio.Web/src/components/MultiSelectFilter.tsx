import Checkbox from '@mui/material/Checkbox';
import FormControl from '@mui/material/FormControl';
import ListItemText from '@mui/material/ListItemText';
import MenuItem from '@mui/material/MenuItem';
import Select from '@mui/material/Select';

export interface FilterOption<V extends string> {
  value: V;
  label: string;
}

interface MultiSelectFilterProps<V extends string> {
  label: string;
  options: readonly FilterOption<V>[];
  selected: readonly V[];
  onChange: (selected: V[]) => void;
}

/** A drop-down of checkboxes. Shows a short summary, e.g. "Status: 3 selected". */
export default function MultiSelectFilter<V extends string>({
  label,
  options,
  selected,
  onChange,
}: MultiSelectFilterProps<V>) {
  function summary(): string {
    if (selected.length === options.length) return 'All';
    if (selected.length === 0) return 'None';
    if (selected.length === 1) return options.find((option) => option.value === selected[0])?.label ?? selected[0];
    return `${selected.length} selected`;
  }

  return (
    <FormControl size="small" sx={{ minWidth: 170 }}>
      <Select
        multiple
        displayEmpty
        value={selected as V[]}
        onChange={(event) => {
          const picked = event.target.value as V[];
          // Keep the options' order, whatever order they were clicked in.
          onChange(options.map((option) => option.value).filter((value) => picked.includes(value)));
        }}
        renderValue={() => `${label}: ${summary()}`}
        inputProps={{ 'aria-label': label }}
      >
        {options.map((option) => (
          <MenuItem key={option.value} value={option.value} dense>
            <Checkbox checked={selected.includes(option.value)} size="small" sx={{ mr: 1 }} />
            <ListItemText primary={option.label} />
          </MenuItem>
        ))}
      </Select>
    </FormControl>
  );
}
