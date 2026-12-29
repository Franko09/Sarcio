import { useState } from 'react';
import Alert from '@mui/material/Alert';
import Button from '@mui/material/Button';
import Chip from '@mui/material/Chip';
import Link from '@mui/material/Link';
import Skeleton from '@mui/material/Skeleton';
import Stack from '@mui/material/Stack';
import EditRounded from '@mui/icons-material/EditRounded';
import { DetailItem, DetailList } from '../../components/DetailList';
import DetailsSkeleton from '../../components/DetailsSkeleton';
import DrawerHeader from '../../components/DrawerHeader';
import LoadErrorAlert from '../../components/LoadErrorAlert';
import { isNotFound } from '../../lib/api';
import { formatDate, formatFullDateTime } from '../../lib/dates';
import type { AsyncState } from '../../lib/useAsync';
import { updateUser } from './api';
import { requestsReportedByUrl } from '../workRequests/filterParams';
import RequestCountsText from '../workRequests/RequestCountsText';
import type { User } from './types';
import { roleAppearance, userStatusAppearance } from './userAppearance';
import UserForm from './UserForm';
import { useUser } from './useUsers';
import { valuesOf } from './values';

interface UserDetailsProps {
  id: string;
  titleId: string;
  /** Teams already recorded, suggested when editing. */
  teams: readonly string[];
  onClose: () => void;
  /** Called with the user after they were edited and saved. */
  onChanged: (user: User) => void;
}

/** Everything about one user: role, status and how to reach them. Their details can be corrected. */
export default function UserDetails({ id, titleId, teams, onClose, onChanged }: UserDetailsProps) {
  const { state, retry, reload, setData } = useUser(id);
  const [editing, setEditing] = useState(false);
  const user = state.status === 'loaded' ? state.data : undefined;

  if (user && editing) {
    return (
      <>
        <DrawerHeader overline={user.name} title="Edit user" titleId={titleId} onClose={onClose} />
        <UserForm
          // A reload brings a new version: start again from its values.
          key={user.version}
          initialValues={valuesOf(user)}
          submitLabel="Save changes"
          teams={teams}
          onSubmit={(values) => updateUser(user.id, values, user.version)}
          onSaved={(saved) => {
            setEditing(false);
            setData(saved);
            onChanged(saved);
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
        overline="User"
        title={<Heading state={state} />}
        titleId={titleId}
        onClose={onClose}
        actions={
          user && (
            <Button variant="outlined" color="secondary" startIcon={<EditRounded />} onClick={() => setEditing(true)}>
              Edit
            </Button>
          )
        }
      />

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
        <DetailItem label="Reported">
          <RequestCountsText counts={user.reported} listUrl={requestsReportedByUrl(user.id)} />
        </DetailItem>
        {deactivatedAt && <DetailItem label="Deactivated">{formatFullDateTime(deactivatedAt)}</DetailItem>}
      </DetailList>
    </>
  );
}
