import DrawerHeader from '../../components/DrawerHeader';
import { createAsset } from './api';
import AssetForm from './AssetForm';
import type { Asset } from './types';
import { emptyAssetValues } from './values';

interface CreateAssetFormProps {
  titleId: string;
  /** Locations already recorded, suggested in the form. */
  locations: string[];
  onClose: () => void;
  /** Called with the equipment once the API has saved it. */
  onCreated: (asset: Asset) => void;
}

/** Adding a machine or facility to the equipment list: the equipment form, empty. */
export default function CreateAssetForm({ titleId, locations, onClose, onCreated }: CreateAssetFormProps) {
  return (
    <>
      <DrawerHeader overline="New equipment" title="Add equipment" titleId={titleId} onClose={onClose} />
      <AssetForm
        initialValues={emptyAssetValues}
        tagEditable
        submitLabel="Add equipment"
        locations={locations}
        onSubmit={createAsset}
        onSaved={onCreated}
        onCancel={onClose}
      />
    </>
  );
}
