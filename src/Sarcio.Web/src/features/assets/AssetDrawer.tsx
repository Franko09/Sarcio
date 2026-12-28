import SideDrawer from '../../components/SideDrawer';
import type { DrawerView } from '../../lib/useDrawerUrl';
import CreateAssetForm from './CreateAssetForm';
import AssetDetails from './AssetDetails';
import type { Asset } from './types';

interface AssetDrawerProps {
  /** What to show; the drawer is closed when undefined. */
  view: DrawerView;
  /** Locations already recorded, suggested in the form. */
  locations: string[];
  onClose: () => void;
  onCreated: (asset: Asset) => void;
  /** Called after existing equipment was edited and saved. */
  onSaved: (asset: Asset) => void;
}

/** The drawer over the equipment list: one piece of equipment, or the form to add one. */
export default function AssetDrawer({ view, locations, onClose, onCreated, onSaved }: AssetDrawerProps) {
  return (
    <SideDrawer view={view} onClose={onClose}>
      {(shown, titleId) =>
        shown.kind === 'details' ? (
          <AssetDetails
            tag={shown.id}
            titleId={titleId}
            locations={locations}
            onClose={onClose}
            onSaved={onSaved}
          />
        ) : (
          <CreateAssetForm titleId={titleId} locations={locations} onClose={onClose} onCreated={onCreated} />
        )
      }
    </SideDrawer>
  );
}
