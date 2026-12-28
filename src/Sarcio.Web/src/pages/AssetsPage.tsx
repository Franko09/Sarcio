import { useMemo, useState } from 'react';
import Button from '@mui/material/Button';
import AddRounded from '@mui/icons-material/AddRounded';
import LoadErrorAlert from '../components/LoadErrorAlert';
import PageHeader from '../components/PageHeader';
import SuccessSnackbar from '../components/SuccessSnackbar';
import AssetDrawer from '../features/assets/AssetDrawer';
import AssetFilterBar from '../features/assets/AssetFilterBar';
import AssetList from '../features/assets/AssetList';
import { createAssetPredicate, locationsOf } from '../features/assets/filters';
import { useAssetFilters } from '../features/assets/useAssetFilters';
import type { AssetChange } from '../features/assets/actions';
import type { Asset } from '../features/assets/types';
import { useAssets } from '../features/assets/useAssets';
import { useDrawerUrl } from '../lib/useDrawerUrl';

export default function AssetsPage() {
  const { state, retry, reload } = useAssets();
  const { filters, changeFilters, clearFilters, isDefault } = useAssetFilters();
  const drawer = useDrawerUrl('/equipment', 'tag');
  const [message, setMessage] = useState<string>();

  const assets = useMemo(() => (state.status === 'loaded' ? state.data : []), [state]);
  const locations = useMemo(() => locationsOf(assets), [assets]);
  const visibleAssets = useMemo(() => assets.filter(createAssetPredicate(filters)), [assets, filters]);

  let emptyText: string | undefined;
  if (state.status === 'failed') emptyText = 'Equipment could not be loaded';
  else if (assets.length > 0) emptyText = 'No equipment matches these filters';

  const handleCreated = (asset: Asset) => {
    setMessage(`${asset.assetTag} added`);
    drawer.openDetails(asset.assetTag);
    reload();
  };

  const handleChanged = (asset: Asset, change: AssetChange) => {
    setMessage(`${asset.assetTag} ${change}`);
    reload();
  };

  const handleDeleted = (asset: Asset) => {
    setMessage(`${asset.assetTag} deleted`);
    drawer.close();
    reload();
  };

  return (
    <>
      <PageHeader
        title="Equipment"
        description="The shop's machines and facilities that requests can be raised against."
        actions={
          <Button variant="contained" startIcon={<AddRounded />} onClick={drawer.openCreate}>
            Add equipment
          </Button>
        }
      />
      {state.status === 'failed' && (
        <LoadErrorAlert message="Couldn't load the equipment." error={state.error} onRetry={retry} />
      )}
      <AssetFilterBar
        filters={filters}
        locations={locations}
        onChange={changeFilters}
        onClear={clearFilters}
        canClear={!isDefault}
      />
      <AssetList
        assets={visibleAssets}
        loading={state.status === 'loading'}
        emptyText={emptyText}
        onOpenAsset={(asset) => drawer.openDetails(asset.assetTag)}
      />
      <AssetDrawer
        view={drawer.view}
        locations={locations}
        onClose={drawer.close}
        onCreated={handleCreated}
        onChanged={handleChanged}
        onDeleted={handleDeleted}
      />
      <SuccessSnackbar message={message} onClose={() => setMessage(undefined)} />
    </>
  );
}
