import { useMemo } from 'react';
import LoadErrorAlert from '../components/LoadErrorAlert';
import PageHeader from '../components/PageHeader';
import { createUserPredicate, teamsOf } from '../features/users/filters';
import UserFilterBar from '../features/users/UserFilterBar';
import UserList from '../features/users/UserList';
import { useUserFilters } from '../features/users/useUserFilters';
import { useUsers } from '../features/users/useUsers';

export default function UsersPage() {
  const { state, retry } = useUsers();
  const { filters, changeFilters, clearFilters, isDefault } = useUserFilters();

  const users = useMemo(() => (state.status === 'loaded' ? state.data : []), [state]);
  const teams = useMemo(() => teamsOf(users), [users]);
  const visibleUsers = useMemo(() => users.filter(createUserPredicate(filters)), [users, filters]);

  let emptyText: string | undefined;
  if (state.status === 'failed') emptyText = 'Users could not be loaded';
  else if (users.length > 0) emptyText = 'No users match these filters';

  return (
    <>
      <PageHeader title="Users" description="The people on the shop floor: operators, technicians and supervisors." />
      {state.status === 'failed' && <LoadErrorAlert message="Couldn't load the users." error={state.error} onRetry={retry} />}
      <UserFilterBar filters={filters} teams={teams} onChange={changeFilters} onClear={clearFilters} canClear={!isDefault} />
      <UserList users={visibleUsers} loading={state.status === 'loading'} emptyText={emptyText} />
    </>
  );
}
