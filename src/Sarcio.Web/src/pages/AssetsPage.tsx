import { useMemo } from 'react';
import LoadErrorAlert from '../components/LoadErrorAlert';
import PageHeader from '../components/PageHeader';
import AssetDrawer from '../features/assets/AssetDrawer';
import AssetFilterBar from '../features/assets/AssetFilterBar';
import AssetList from '../features/assets/AssetList';
import { createAssetPredicate, locationsOf } from '../features/assets/filters';
import { useAssetFilters } from '../features/assets/useAssetFilters';
import { useAssets } from '../features/assets/useAssets';
import { useDrawerUrl } from '../lib/useDrawerUrl';

export default function AssetsPage() {
  const { state, retry } = useAssets();
  const { filters, changeFilters, clearFilters, isDefault } = useAssetFilters();
  const drawer = useDrawerUrl('/equipment', 'tag');

  const assets = useMemo(() => (state.status === 'loaded' ? state.data : []), [state]);
  const locations = useMemo(() => locationsOf(assets), [assets]);
  const visibleAssets = useMemo(() => assets.filter(createAssetPredicate(filters)), [assets, filters]);

  let emptyText: string | undefined;
  if (state.status === 'failed') emptyText = 'Equipment could not be loaded';
  else if (assets.length > 0) emptyText = 'No equipment matches these filters';

  return (
    <>
      <PageHeader title="Equipment" description="The shop's machines and facilities that requests can be raised against." />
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
        onOpenAsset={(asset) => drawer.open(asset.assetTag)}
      />
      <AssetDrawer tag={drawer.segment} onClose={drawer.close} />
    </>
  );
}
