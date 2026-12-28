import Alert from '@mui/material/Alert';
import Chip from '@mui/material/Chip';
import Link from '@mui/material/Link';
import Skeleton from '@mui/material/Skeleton';
import Stack from '@mui/material/Stack';
import { DetailItem, DetailList } from '../../components/DetailList';
import DetailsSkeleton from '../../components/DetailsSkeleton';
import DrawerHeader from '../../components/DrawerHeader';
import LoadErrorAlert from '../../components/LoadErrorAlert';
import { isNotFound } from '../../lib/api';
import { formatDate, formatFullDateTime } from '../../lib/dates';
import type { AsyncState } from '../../lib/useAsync';
import type { User } from './types';
import { roleAppearance, userStatusAppearance } from './userAppearance';
import { useUser } from './useUsers';

interface UserDetailsProps {
  id: string;
  titleId: string;
  onClose: () => void;
}

/** Everything about one user: role, status and how to reach them. */
export default function UserDetails({ id, titleId, onClose }: UserDetailsProps) {
  const { state, retry } = useUser(id);
  const user = state.status === 'loaded' ? state.data : undefined;

  return (
    <>
      <DrawerHeader overline="User" title={<Heading state={state} />} titleId={titleId} onClose={onClose} />

      {state.status === 'loading' && <DetailsSkeleton label="Loading user" />}
      {state.status === 'failed' &&
        (isNotFound(state.error) ? (
          <Alert severity="info">There is no such user. They may have been deleted, or the link was typed wrong.</Alert>
        ) : (
          <LoadErrorAlert message="Couldn't load this user." error={state.error} onRetry={retry} />
        ))}
      {user && <UserFields user={user} />}
    </>
  );
}

function Heading({ state }: { state: AsyncState<User> }) {
  switch (state.status) {
    case 'loaded':
      return state.data.name;
    case 'loading':
      return <Skeleton width="80%" />;
    case 'failed':
      return isNotFound(state.error) ? 'User not found' : 'User';
  }
}

function UserFields({ user }: { user: User }) {
  const deactivatedAt = user.deactivatedAt ? new Date(user.deactivatedAt) : undefined;
  const status = userStatusAppearance[user.status];

  return (
    <>
      <Stack direction="row" sx={{ flexWrap: 'wrap', gap: 1 }}>
        <Chip {...roleAppearance[user.role]} />
        <Chip {...status} label={deactivatedAt ? `${status.label} ${formatDate(deactivatedAt)}` : status.label} />
      </Stack>

      <DetailList>
        <DetailItem label="Email">{user.email && <Link href={`mailto:${user.email}`}>{user.email}</Link>}</DetailItem>
        <DetailItem label="Phone">{user.phone}</DetailItem>
        <DetailItem label="Team">{user.team}</DetailItem>
        {deactivatedAt && <DetailItem label="Deactivated">{formatFullDateTime(deactivatedAt)}</DetailItem>}
      </DetailList>
    </>
  );
}
