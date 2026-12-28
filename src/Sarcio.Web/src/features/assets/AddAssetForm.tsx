import type { ChangeEvent } from 'react';
import Autocomplete from '@mui/material/Autocomplete';
import Box from '@mui/material/Box';
import MenuItem from '@mui/material/MenuItem';
import OutlinedInput from '@mui/material/OutlinedInput';
import Select from '@mui/material/Select';
import Stack from '@mui/material/Stack';
import DrawerHeader from '../../components/DrawerHeader';
import FormActions from '../../components/FormActions';
import FormField from '../../components/FormField';
import SaveErrorAlert from '../../components/SaveErrorAlert';
import { useForm } from '../../lib/useForm';
import { registerAsset } from './api';
import CategoryLabel from './CategoryLabel';
import { assetLimits, validateNewAsset } from './rules';
import { assetCategories } from './types';
import type { Asset, AssetCategory, NewAsset } from './types';

const emptyAsset: NewAsset = {
  assetTag: '',
  name: '',
  category: '',
  location: '',
  manufacturer: '',
  model: '',
  serialNumber: '',
  notes: '',
};

interface AddAssetFormProps {
  titleId: string;
  /** Locations already recorded, offered as suggestions so the same place is spelled the same way. */
  locations: string[];
  onClose: () => void;
  /** Called with the equipment once the API has saved it. */
  onAdded: (asset: Asset) => void;
}

/** Adding a machine or facility to the equipment list. */
export default function AddAssetForm({ titleId, locations, onClose, onAdded }: AddAssetFormProps) {
  const { values, change, errorFor, submit, saving, saveError, cancel, discardDialog } = useForm({
    initialValues: emptyAsset,
    validate: validateNewAsset,
    onSubmit: registerAsset,
    onSaved: onAdded,
    onCancel: onClose,
  });

  const text = (field: 'name' | 'manufacturer' | 'model' | 'serialNumber', maxLength: number, placeholder?: string) => ({
    placeholder,
    value: values[field],
    onChange: (event: ChangeEvent<HTMLInputElement>) => change(field, event.target.value),
    inputProps: { maxLength },
  });

  return (
    <>
      <DrawerHeader overline="New equipment" title="Add equipment" titleId={titleId} onClose={onClose} />
      <Stack component="form" noValidate onSubmit={submit} sx={{ gap: 2.5, flexGrow: 1 }}>
        <FormField
          label="Asset tag"
          required
          error={errorFor('assetTag')}
          helperText="The code on the machine's label: letters, digits and dashes"
        >
          {(input) => (
            <OutlinedInput
              {...input}
              autoFocus
              placeholder="e.g. PRS-04"
              value={values.assetTag}
              // Tags are stored in upper case; show them that way as they are typed.
              onChange={(event) => change('assetTag', event.target.value.toUpperCase())}
              inputProps={{ maxLength: assetLimits.assetTag, autoCapitalize: 'characters', spellCheck: false }}
            />
          )}
        </FormField>

        <FormField label="Name" required error={errorFor('name')}>
          {(input) => <OutlinedInput {...input} {...text('name', assetLimits.name, 'e.g. Press 4')} />}
        </FormField>

        <FormField label="Category" required error={errorFor('category')}>
          {({ id, ...describedBy }) => (
            <Select
              id={id}
              inputProps={describedBy}
              displayEmpty
              value={values.category}
              onChange={(event) => change('category', event.target.value as AssetCategory)}
              renderValue={(category) =>
                category ? (
                  <CategoryLabel category={category} />
                ) : (
                  <Box component="span" sx={{ color: 'text.secondary' }}>
                    Choose a category
                  </Box>
                )
              }
            >
              {assetCategories.map((category) => (
                <MenuItem key={category} value={category}>
                  <CategoryLabel category={category} />
                </MenuItem>
              ))}
            </Select>
          )}
        </FormField>

        <FormField label="Location" error={errorFor('location')}>
          {({ id, ...describedBy }) => (
            <Autocomplete
              id={id}
              freeSolo
              options={locations}
              inputValue={values.location}
              onInputChange={(_, location) => change('location', location)}
              renderInput={({ slotProps }) => (
                <OutlinedInput
                  {...slotProps.input}
                  fullWidth
                  placeholder="Where it stands, e.g. Press Shop"
                  inputProps={{ ...slotProps.htmlInput, ...describedBy, maxLength: assetLimits.detail }}
                />
              )}
            />
          )}
        </FormField>

        <Stack direction={{ xs: 'column', sm: 'row' }} sx={{ gap: 2.5 }}>
          <FormField label="Manufacturer" error={errorFor('manufacturer')}>
            {(input) => <OutlinedInput {...input} {...text('manufacturer', assetLimits.detail, 'e.g. Amada')} />}
          </FormField>
          <FormField label="Model" error={errorFor('model')}>
            {(input) => <OutlinedInput {...input} {...text('model', assetLimits.detail, 'e.g. HFE 100')} />}
          </FormField>
        </Stack>

        <FormField label="Serial no." error={errorFor('serialNumber')}>
          {(input) => <OutlinedInput {...input} {...text('serialNumber', assetLimits.detail)} />}
        </FormField>

        <FormField
          label="Notes"
          error={errorFor('notes')}
          helperText={`${values.notes.length} / ${assetLimits.notes}`}
        >
          {(input) => (
            <OutlinedInput
              {...input}
              multiline
              minRows={3}
              placeholder="Anything the maintenance team should know"
              value={values.notes}
              onChange={(event) => change('notes', event.target.value)}
              inputProps={{ maxLength: assetLimits.notes }}
            />
          )}
        </FormField>

        {saveError !== undefined && <SaveErrorAlert error={saveError} failure="Couldn't add the equipment." />}

        <FormActions submitLabel="Add equipment" saving={saving} onCancel={cancel} discardDialog={discardDialog} />
      </Stack>
    </>
  );
}
