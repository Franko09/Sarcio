import DrawerHeader from '../../components/DrawerHeader';
import { createUser } from './api';
import type { User } from './types';
import UserForm from './UserForm';
import { emptyUserValues } from './values';

interface CreateUserFormProps {
  titleId: string;
  /** Teams already recorded, suggested in the form. */
  teams: readonly string[];
  onClose: () => void;
  /** Called with the user once the API has saved them. */
  onCreated: (user: User) => void;
}

/** Adding a person to the user list: the user form, empty. */
export default function CreateUserForm({ titleId, teams, onClose, onCreated }: CreateUserFormProps) {
  return (
    <>
      <DrawerHeader overline="New user" title="Add user" titleId={titleId} onClose={onClose} />
      <UserForm
        initialValues={emptyUserValues}
        submitLabel="Add user"
        teams={teams}
        onSubmit={createUser}
        onSaved={onCreated}
        onCancel={onClose}
      />
    </>
  );
}
