import { useState } from 'react';
import type { ReactElement } from 'react';
import Alert from '@mui/material/Alert';
import Button from '@mui/material/Button';
import Chip from '@mui/material/Chip';
import Divider from '@mui/material/Divider';
import Link from '@mui/material/Link';
import Skeleton from '@mui/material/Skeleton';
import Stack from '@mui/material/Stack';
import ArchiveOutlined from '@mui/icons-material/ArchiveOutlined';
import DeleteOutlineRounded from '@mui/icons-material/DeleteOutlineRounded';
import EditRounded from '@mui/icons-material/EditRounded';
import UnarchiveOutlined from '@mui/icons-material/UnarchiveOutlined';
import { Link as RouterLink } from 'react-router';
import ConfirmDialog from '../../components/ConfirmDialog';
import { DetailItem, DetailList } from '../../components/DetailList';
import DetailText from '../../components/DetailText';
import DetailsSkeleton from '../../components/DetailsSkeleton';
import DrawerHeader from '../../components/DrawerHeader';
import LoadErrorAlert from '../../components/LoadErrorAlert';
import { isNotFound } from '../../lib/api';
import { formatDate, formatFullDateTime } from '../../lib/dates';
import type { AsyncState } from '../../lib/useAsync';
import { requestsOfAssetUrl } from '../workRequests/filterParams';
import { assetActions } from './actions';
import type { AssetAction, AssetChange } from './actions';
import { deleteAsset, reactivateAsset, retireAsset, updateAsset } from './api';
import { assetStatusAppearance } from './assetAppearance';
import AssetForm from './AssetForm';
import CategoryLabel from './CategoryLabel';
import { describeRequestCounts } from './requestCounts';
import type { Asset } from './types';
import { useAsset } from './useAssets';
import { valuesOf } from './values';

interface AssetDetailsProps {
  tag: string;
  titleId: string;
  /** Locations already recorded, suggested when editing. */
  locations: string[];
  onClose: () => void;
  /** Called with the equipment after it was edited, retired or reactivated, and saved. */
  onChanged: (asset: Asset, change: AssetChange) => void;
  /** Called after the equipment was deleted. */
  onDeleted: (asset: Asset) => void;
}

/** The buttons and confirmations of the drawer's actions. */
const actionCopy: Record<
  AssetAction,
  { label: string; icon: ReactElement; explanation: string; failure: string; destructive?: boolean }
> = {
  retire: {
    label: 'Retire',
    icon: <ArchiveOutlined />,
    explanation:
      "It stays in the list as Retired, with its requests, but can't be chosen for new requests. You can reactivate it later.",
    failure: "Couldn't retire the equipment.",
  },
  reactivate: {
    label: 'Reactivate',
    icon: <UnarchiveOutlined />,
    explanation: 'It goes back in use, so new requests can choose it again.',
    failure: "Couldn't reactivate the equipment.",
  },
  delete: {
    label: 'Delete',
    icon: <DeleteOutlineRounded />,
    explanation: "No request uses it, so it can be deleted for good. This can't be undone.",
    failure: "Couldn't delete the equipment.",
    destructive: true,
  },
};

/**
 * Everything about one piece of equipment: status, category, where it is, make and notes. It can be
 * edited, retired or reactivated, and deleted while no request uses it.
 */
export default function AssetDetails({ tag, titleId, locations, onClose, onChanged, onDeleted }: AssetDetailsProps) {
  const { state, retry, reload, setData } = useAsset(tag);
  const [editing, setEditing] = useState(false);
  const [confirming, setConfirming] = useState<AssetAction>();
  const asset = state.status === 'loaded' ? state.data : undefined;
  // The link may spell the tag in lower case; once loaded, show it as it is stored.
  const shownTag = asset?.assetTag ?? tag;

  if (asset && editing) {
    return (
      <>
        <DrawerHeader overline={shownTag} title="Edit equipment" titleId={titleId} onClose={onClose} />
        <AssetForm
          // A reload brings a new version: start again from its values.
          key={asset.version}
          initialValues={valuesOf(asset)}
          tagEditable={false}
          submitLabel="Save changes"
          locations={locations}
          onSubmit={(values) => updateAsset(asset.assetTag, values, asset.version)}
          onSaved={(saved) => {
            setEditing(false);
            setData(saved);
            onChanged(saved, 'saved');
          }}
          onCancel={() => setEditing(false)}
          onReload={reload}
        />
      </>
    );
  }

  return (
    <>
      <DrawerHeader
        overline={shownTag}
        title={<Heading state={state} />}
        titleId={titleId}
        onClose={onClose}
        actions={
          asset && (
            <Button variant="outlined" color="secondary" startIcon={<EditRounded />} onClick={() => setEditing(true)}>
              Edit
            </Button>
          )
        }
      />

      {state.status === 'loading' && <DetailsSkeleton label="Loading equipment" />}
      {state.status === 'failed' &&
        (isNotFound(state.error) ? (
          <Alert severity="info">There is no equipment {tag}. It may have been typed wrong in the link.</Alert>
        ) : (
          <LoadErrorAlert message="Couldn't load this equipment." error={state.error} onRetry={retry} />
        ))}
      {asset && (
        <>
          <AssetFields asset={asset} />
          <Stack direction="row" sx={{ gap: 1, mt: 3, flexWrap: 'wrap' }}>
            {assetActions(asset).map((action) => (
              <Button
                key={action}
                variant="outlined"
                color={actionCopy[action].destructive ? 'error' : 'secondary'}
                startIcon={actionCopy[action].icon}
                onClick={() => setConfirming(action)}
              >
                {actionCopy[action].label}
              </Button>
            ))}
          </Stack>
          {confirming && (
            <ConfirmDialog
              open
              title={`${actionCopy[confirming].label} ${asset.assetTag}?`}
              confirmLabel={actionCopy[confirming].label}
              destructive={actionCopy[confirming].destructive}
              failure={actionCopy[confirming].failure}
              conflictMessage="This equipment was changed by someone else. Reload to see their changes, then decide again."
              onReload={reload}
              onClose={() => setConfirming(undefined)}
              onConfirm={async () => {
                if (confirming === 'delete') {
                  await deleteAsset(asset.assetTag, asset.version);
                  onDeleted(asset);
                  return;
                }
                const change = confirming === 'retire' ? retireAsset : reactivateAsset;
                const saved = await change(asset.assetTag, asset.version);
                setConfirming(undefined);
                setData(saved);
                onChanged(saved, confirming === 'retire' ? 'retired' : 'reactivated');
              }}
            >
              {actionCopy[confirming].explanation}
            </ConfirmDialog>
          )}
        </>
      )}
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
        <DetailItem label="Requests">
          {describeRequestCounts(asset.requests)}
          {asset.requests.total > 0 && (
            <>
              {' · '}
              <Link component={RouterLink} to={requestsOfAssetUrl(asset.assetTag)}>
                View requests
              </Link>
            </>
          )}
        </DetailItem>
        {retiredAt && <DetailItem label="Retired">{formatFullDateTime(retiredAt)}</DetailItem>}
      </DetailList>

      <Divider />

      <DetailText heading="Notes" text={asset.notes} emptyText="No notes." />
    </>
  );
}
