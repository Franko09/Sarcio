import type { GridColDef, GridSortModel } from '@mui/x-data-grid';
import { chipColumn } from '../../components/gridColumns';
import ListGrid from '../../components/ListGrid';
import { roleAppearance, userStatusAppearance } from './userAppearance';
import { userRoles, userStatuses } from './types';
import type { User, UserRole, UserStatus } from './types';

const columns: GridColDef<User>[] = [
  { field: 'name', headerName: 'Name', flex: 2, minWidth: 160 },
  chipColumn<User, UserRole>('role', 'Role', 140, roleAppearance, userRoles),
  { field: 'team', headerName: 'Team', flex: 1, minWidth: 120 },
  { field: 'email', headerName: 'Email', flex: 2, minWidth: 200 },
  { field: 'phone', headerName: 'Phone', width: 130 },
  chipColumn<User, UserStatus>('status', 'Status', 140, userStatusAppearance, userStatuses),
];

const sortModel: GridSortModel = [{ field: 'name', sort: 'asc' }];

interface UserListProps {
  users: User[];
  /** Shows a loading indicator over the table. */
  loading?: boolean;
  /** Text shown when there are no rows. */
  emptyText?: string;
  /** Called when a row is clicked, or Enter is pressed on it. */
  onOpenUser?: (user: User) => void;
}

/** Table of the people who use the shop floor, by name. */
export default function UserList({ users, loading = false, emptyText = 'No users yet', onOpenUser }: UserListProps) {
  return (
    <ListGrid
      rows={users}
      columns={columns}
      sortModel={sortModel}
      loading={loading}
      emptyText={emptyText}
      onOpenRow={onOpenUser}
    />
  );
}
