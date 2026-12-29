import SideDrawer from '../../components/SideDrawer';
import type { DrawerView } from '../../lib/useDrawerUrl';
import type { UserChange } from './actions';
import CreateUserForm from './CreateUserForm';
import type { User } from './types';
import UserDetails from './UserDetails';

interface UserDrawerProps {
  /** What to show; the drawer is closed when undefined. */
  view: DrawerView;
  /** Teams already recorded, suggested in the form. */
  teams: readonly string[];
  onClose: () => void;
  onCreated: (user: User) => void;
  /** Called after an existing user was edited, deactivated or reactivated. */
  onChanged: (user: User, change: UserChange) => void;
  onDeleted: (user: User) => void;
}

/** The drawer over the user list: one user, or the form to add one. */
export default function UserDrawer({ view, teams, onClose, onCreated, onChanged, onDeleted }: UserDrawerProps) {
  return (
    <SideDrawer view={view} onClose={onClose}>
      {(shown, titleId) =>
        shown.kind === 'details' ? (
          <UserDetails
            id={shown.id}
            titleId={titleId}
            teams={teams}
            onClose={onClose}
            onChanged={onChanged}
            onDeleted={onDeleted}
          />
        ) : (
          <CreateUserForm titleId={titleId} teams={teams} onClose={onClose} onCreated={onCreated} />
        )
      }
    </SideDrawer>
  );
}
