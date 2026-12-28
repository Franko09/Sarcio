import { textChoices, textsPicked } from '../lib/textFilters';
import MultiSelectFilter from './MultiSelectFilter';

interface TextListFilterProps {
  label: string;
  /** The texts recorded on the records, e.g. every location. */
  recorded: readonly string[];
  /** The ticked texts, or null when the filter is off. */
  picked: readonly string[] | null;
  onChange: (picked: string[] | null) => void;
}

/**
 * A drop-down filter over free text people typed, such as locations or teams. Every text ticked means
 * no filter, so records with nothing recorded still show; see lib/textFilters.
 */
export default function TextListFilter({ label, recorded, picked, onChange }: TextListFilterProps) {
  const options = textChoices(recorded, picked).map((value) => ({ value, label: value }));

  return (
    <MultiSelectFilter
      label={label}
      options={options}
      selected={picked ?? recorded}
      onChange={(selected) => onChange(textsPicked(selected, recorded))}
    />
  );
}
