import Autocomplete from '@mui/material/Autocomplete';
import OutlinedInput from '@mui/material/OutlinedInput';
import type { FieldInputProps } from '../../components/FormField';
import { assetLabel } from './assetAppearance';
import { useAssets } from './useAssets';

interface AssetPickerProps {
  input: FieldInputProps;
  /** The chosen asset tag, or '' for none. */
  value: string;
  onChange: (assetTag: string) => void;
  /** An asset that may stay chosen though retired: the one a request already has. */
  keepTag?: string;
}

/** Picks a piece of equipment in use, searching by asset tag or name. Loads the equipment list itself. */
export default function AssetPicker({ input: { id, ...describedBy }, value, onChange, keepTag }: AssetPickerProps) {
  const { state, retry } = useAssets();
  const assets = state.status === 'loaded' ? state.data : [];
  const options = assets.filter((asset) => asset.status === 'Active' || asset.assetTag === keepTag);

  return (
    <Autocomplete
      id={id}
      options={options}
      value={options.find((asset) => asset.assetTag === value) ?? null}
      onChange={(_, asset) => onChange(asset?.assetTag ?? '')}
      // Searching matches the label, so by tag or by name.
      getOptionLabel={assetLabel}
      isOptionEqualToValue={(option, chosen) => option.assetTag === chosen.assetTag}
      loading={state.status === 'loading'}
      loadingText="Loading equipment…"
      noOptionsText={state.status === 'failed' ? "Couldn't load the equipment." : 'No equipment matches.'}
      onOpen={() => state.status === 'failed' && retry()}
      renderInput={({ slotProps }) => (
        <OutlinedInput
          {...slotProps.input}
          fullWidth
          placeholder="Search by tag or name, e.g. PRS-03"
          inputProps={{ ...slotProps.htmlInput, ...describedBy }}
        />
      )}
    />
  );
}
