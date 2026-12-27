import SideDrawer from '../../components/SideDrawer';
import AssetDetails from './AssetDetails';

interface AssetDrawerProps {
  /** The asset tag to show; the drawer is closed when undefined. */
  tag: string | undefined;
  onClose: () => void;
}

const keyOf = (tag: string) => tag;

/** The drawer over the equipment list, showing one piece of equipment. */
export default function AssetDrawer({ tag, onClose }: AssetDrawerProps) {
  return (
    <SideDrawer view={tag} keyOf={keyOf} onClose={onClose}>
      {(shown, titleId) => <AssetDetails tag={shown} titleId={titleId} onClose={onClose} />}
    </SideDrawer>
  );
}
