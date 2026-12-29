import { useMemo, useState } from 'react';
import Button from '@mui/material/Button';
import PersonAddRounded from '@mui/icons-material/PersonAddRounded';
import LoadErrorAlert from '../components/LoadErrorAlert';
import PageHeader from '../components/PageHeader';
import SuccessSnackbar from '../components/SuccessSnackbar';
import { createUserPredicate, teamsOf } from '../features/users/filters';
import type { UserChange } from '../features/users/actions';
import type { User } from '../features/users/types';
import UserDrawer from '../features/users/UserDrawer';
import UserFilterBar from '../features/users/UserFilterBar';
import UserList from '../features/users/UserList';
import { useUserFilters } from '../features/users/useUserFilters';
import { useUsers } from '../features/users/useUsers';
import { useDrawerUrl } from '../lib/useDrawerUrl';

export default function UsersPage() {
  const { state, retry, reload } = useUsers();
  const { filters, changeFilters, clearFilters, isDefault } = useUserFilters();
  const drawer = useDrawerUrl('/users', 'id');
  const [message, setMessage] = useState<string>();

  const users = useMemo(() => (state.status === 'loaded' ? state.data : []), [state]);
  const teams = useMemo(() => teamsOf(users), [users]);
  const visibleUsers = useMemo(() => users.filter(createUserPredicate(filters)), [users, filters]);

  let emptyText: string | undefined;
  if (state.status === 'failed') emptyText = 'Users could not be loaded';
  else if (users.length > 0) emptyText = 'No users match these filters';

  const handleCreated = (user: User) => {
    setMessage(`${user.name} added`);
    drawer.openDetails(user.id);
    reload();
  };

  const handleChanged = (user: User, change: UserChange) => {
    setMessage(`${user.name} ${change}`);
    reload();
  };

  const handleDeleted = (user: User) => {
    setMessage(`${user.name} deleted`);
    drawer.close();
    reload();
  };

  return (
    <>
      <PageHeader
        title="Users"
        description="The people on the shop floor: operators, technicians and supervisors."
        actions={
          <Button variant="contained" startIcon={<PersonAddRounded />} onClick={drawer.openCreate}>
            Add user
          </Button>
        }
      />
      {state.status === 'failed' && <LoadErrorAlert message="Couldn't load the users." error={state.error} onRetry={retry} />}
      <UserFilterBar filters={filters} teams={teams} onChange={changeFilters} onClear={clearFilters} canClear={!isDefault} />
      <UserList
        users={visibleUsers}
        loading={state.status === 'loading'}
        emptyText={emptyText}
        onOpenUser={(user) => drawer.openDetails(user.id)}
      />
      <UserDrawer
        view={drawer.view}
        teams={teams}
        onClose={drawer.close}
        onCreated={handleCreated}
        onChanged={handleChanged}
        onDeleted={handleDeleted}
      />
      <SuccessSnackbar message={message} onClose={() => setMessage(undefined)} />
    </>
  );
}
