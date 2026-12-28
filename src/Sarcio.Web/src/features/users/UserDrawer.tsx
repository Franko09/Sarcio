import SideDrawer from '../../components/SideDrawer';
import type { DrawerView } from '../../lib/useDrawerUrl';
import UserDetails from './UserDetails';

interface UserDrawerProps {
  /** What to show; the drawer is closed when undefined. */
  view: DrawerView;
  onClose: () => void;
}

/** The drawer over the user list: one user's details. Adding a user comes in a later story. */
export default function UserDrawer({ view, onClose }: UserDrawerProps) {
  return (
    <SideDrawer view={view} onClose={onClose}>
      {(shown, titleId) => shown.kind === 'details' && <UserDetails id={shown.id} titleId={titleId} onClose={onClose} />}
    </SideDrawer>
  );
}
