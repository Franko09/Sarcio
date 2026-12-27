import Alert from '@mui/material/Alert';
import Chip from '@mui/material/Chip';
import Divider from '@mui/material/Divider';
import Skeleton from '@mui/material/Skeleton';
import Stack from '@mui/material/Stack';
import { DetailItem, DetailList } from '../../components/DetailList';
import DetailText from '../../components/DetailText';
import DetailsSkeleton from '../../components/DetailsSkeleton';
import DrawerHeader from '../../components/DrawerHeader';
import LoadErrorAlert from '../../components/LoadErrorAlert';
import { isNotFound } from '../../lib/api';
import { formatDate, formatFullDateTime } from '../../lib/dates';
import type { AsyncState } from '../../lib/useAsync';
import { assetStatusAppearance } from './assetAppearance';
import CategoryLabel from './CategoryLabel';
import type { Asset } from './types';
import { useAsset } from './useAssets';

interface AssetDetailsProps {
  tag: string;
  titleId: string;
  onClose: () => void;
}

/** Everything about one piece of equipment: status, category, where it is, make and notes. */
export default function AssetDetails({ tag, titleId, onClose }: AssetDetailsProps) {
  const { state, retry } = useAsset(tag);
  // The link may spell the tag in lower case; once loaded, show it as it is stored.
  const shownTag = state.status === 'loaded' ? state.data.assetTag : tag;

  return (
    <>
      <DrawerHeader overline={shownTag} title={<Heading state={state} />} titleId={titleId} onClose={onClose} />

      {state.status === 'loading' && <DetailsSkeleton label="Loading equipment" />}
      {state.status === 'failed' &&
        (isNotFound(state.error) ? (
          <Alert severity="info">There is no equipment {tag}. It may have been typed wrong in the link.</Alert>
        ) : (
          <LoadErrorAlert message="Couldn't load this equipment." error={state.error} onRetry={retry} />
        ))}
      {state.status === 'loaded' && <AssetFields asset={state.data} />}
    </>
  );
}

function Heading({ state }: { state: AsyncState<Asset> }) {
  switch (state.status) {
    case 'loaded':
      return state.data.name;
    case 'loading':
      return <Skeleton width="80%" />;
    case 'failed':
      return isNotFound(state.error) ? 'Equipment not found' : 'Equipment';
  }
}

function AssetFields({ asset }: { asset: Asset }) {
  const retiredAt = asset.retiredAt ? new Date(asset.retiredAt) : undefined;
  const status = assetStatusAppearance[asset.status];

  return (
    <>
      <Stack direction="row" sx={{ flexWrap: 'wrap', gap: 1 }}>
        <Chip {...status} label={retiredAt ? `${status.label} ${formatDate(retiredAt)}` : status.label} />
      </Stack>

      <DetailList>
        <DetailItem label="Category">
          <CategoryLabel category={asset.category} />
        </DetailItem>
        <DetailItem label="Location">{asset.location}</DetailItem>
        <DetailItem label="Manufacturer">{asset.manufacturer}</DetailItem>
        <DetailItem label="Model">{asset.model}</DetailItem>
        <DetailItem label="Serial no.">{asset.serialNumber}</DetailItem>
        {retiredAt && <DetailItem label="Retired">{formatFullDateTime(retiredAt)}</DetailItem>}
      </DetailList>

      <Divider />

      <DetailText heading="Notes" text={asset.notes} emptyText="No notes." />
    </>
  );
}
