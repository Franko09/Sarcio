import { useState } from 'react';
import Alert from '@mui/material/Alert';
import AlertTitle from '@mui/material/AlertTitle';
import Box from '@mui/material/Box';
import Button from '@mui/material/Button';
import Chip from '@mui/material/Chip';
import Divider from '@mui/material/Divider';
import Link from '@mui/material/Link';
import Skeleton from '@mui/material/Skeleton';
import Stack from '@mui/material/Stack';
import AssignmentIndOutlined from '@mui/icons-material/AssignmentIndOutlined';
import BlockRounded from '@mui/icons-material/BlockRounded';
import EditRounded from '@mui/icons-material/EditRounded';
import { Link as RouterLink } from 'react-router';
import { DetailItem, DetailList } from '../../components/DetailList';
import DetailText from '../../components/DetailText';
import DetailsSkeleton from '../../components/DetailsSkeleton';
import DrawerHeader from '../../components/DrawerHeader';
import LoadErrorAlert from '../../components/LoadErrorAlert';
import { isNotFound } from '../../lib/api';
import { formatFullDateTime } from '../../lib/dates';
import type { AsyncState } from '../../lib/useAsync';
import { drawerPath } from '../../lib/useDrawerUrl';
import { assetLabel } from '../assets/assetAppearance';
import { updateRequest } from './api';
import AssigneeText from './AssigneeText';
import AssignRequestDialog from './AssignRequestDialog';
import CancelRequestDialog from './CancelRequestDialog';
import RequestForm from './RequestForm';
import { overdueAppearance, priorityAppearance, statusAppearance } from './requestAppearance';
import type { RequestChange, RequestUser, WorkRequest } from './types';
import { useRequest } from './useRequests';
import { valuesOf } from './values';

interface RequestDetailsProps {
  number: string;
  titleId: string;
  onClose: () => void;
  /** Called with the request after it was changed and saved. */
  onChanged: (request: WorkRequest, change: RequestChange) => void;
}

/**
 * Everything about one request: chips, description and the remaining fields. While it is open it can
 * be edited or cancelled; once cancelled it shows when and why.
 */
export default function RequestDetails({ number, titleId, onClose, onChanged }: RequestDetailsProps) {
  const { state, retry, reload, setData } = useRequest(number);
  const [editing, setEditing] = useState(false);
  const [assigning, setAssigning] = useState(false);
  const [cancelling, setCancelling] = useState(false);
  const request = state.status === 'loaded' ? state.data : undefined;

  const changed = (saved: WorkRequest, change: RequestChange) => {
    setData(saved);
    onChanged(saved, change);
  };

  // Editing ends by itself if a reload shows the request was closed meanwhile.
  if (request?.isEditable && editing) {
    return (
      <>
        <DrawerHeader overline={number} title="Edit request" titleId={titleId} onClose={onClose} />
        <RequestForm
          // A reload brings a new version: start again from its values.
          key={request.version}
          initialValues={valuesOf(request)}
          mode="edit"
          submitLabel="Save changes"
          onSubmit={(values) => updateRequest(number, values, request.version)}
          onSaved={(saved) => {
            setEditing(false);
            changed(saved, saved.assignedTo?.id === request.assignedTo?.id ? 'saved' : 'assigned');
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
        overline={number}
        title={<Heading state={state} />}
        titleId={titleId}
        onClose={onClose}
        actions={
          request?.isEditable && (
            <Button variant="outlined" color="secondary" startIcon={<EditRounded />} onClick={() => setEditing(true)}>
              Edit
            </Button>
          )
        }
      />

      {state.status === 'loading' && <DetailsSkeleton label="Loading request" />}
      {state.status === 'failed' &&
        (isNotFound(state.error) ? (
          <Alert severity="info">
            There is no work request {number}. It may have been typed wrong in the link.
          </Alert>
        ) : (
          <LoadErrorAlert message="Couldn't load this request." error={state.error} onRetry={retry} />
        ))}
      {request && <RequestFields request={request} />}
      {request && (request.canAssign || request.canCancel) && (
        <Stack direction="row" sx={{ justifyContent: 'flex-end', gap: 1, flexWrap: 'wrap', mt: 'auto', pt: 1 }}>
          {request.canAssign && (
            <Button
              variant="outlined"
              color="secondary"
              startIcon={<AssignmentIndOutlined />}
              onClick={() => setAssigning(true)}
            >
              {request.assignedTo ? 'Reassign' : 'Assign'}
            </Button>
          )}
          {request.canCancel && (
            <Button variant="outlined" color="error" startIcon={<BlockRounded />} onClick={() => setCancelling(true)}>
              Cancel request
            </Button>
          )}
        </Stack>
      )}
      {request?.canAssign && (
        <AssignRequestDialog
          open={assigning}
          request={request}
          onClose={() => setAssigning(false)}
          onAssigned={(assigned) => {
            setAssigning(false);
            changed(assigned, 'assigned');
          }}
          onReload={reload}
        />
      )}
      {request?.canCancel && (
        <>
          <CancelRequestDialog
            open={cancelling}
            request={request}
            onClose={() => setCancelling(false)}
            onCancelled={(cancelled) => {
              setCancelling(false);
              changed(cancelled, 'cancelled');
            }}
            onReload={reload}
          />
        </>
      )}
    </>
  );
}

function Heading({ state }: { state: AsyncState<WorkRequest> }) {
  switch (state.status) {
    case 'loaded':
      return state.data.title;
    case 'loading':
      return <Skeleton width="80%" />;
    case 'failed':
      return isNotFound(state.error) ? 'Request not found' : 'Request';
  }
}

function RequestFields({ request }: { request: WorkRequest }) {
  return (
    <>
      <Stack direction="row" sx={{ flexWrap: 'wrap', gap: 1 }}>
        <Chip {...priorityAppearance[request.priority]} />
        <Chip {...statusAppearance[request.status]} />
        {request.isOverdue && <Chip {...overdueAppearance} />}
      </Stack>

      {request.cancelledAt && (
        <Alert severity="info" icon={<BlockRounded />}>
          <AlertTitle>Cancelled {formatFullDateTime(new Date(request.cancelledAt))}</AlertTitle>
          <Box component="span" sx={{ whiteSpace: 'pre-line' }}>
            {request.cancellationReason}
          </Box>
        </Alert>
      )}

      <DetailText heading="Description" text={request.description} emptyText="No description given." />

      <Divider />

      <DetailList>
        <DetailItem label="Asset">
          <Link component={RouterLink} to={drawerPath('/equipment', request.asset.assetTag)}>
            {assetLabel(request.asset)}
          </Link>
        </DetailItem>
        <DetailItem label="Reported by">
          <UserLink user={request.reportedBy} />
        </DetailItem>
        <DetailItem label="Assigned to">
          {request.assignedTo ? <UserLink user={request.assignedTo} /> : <AssigneeText name={null} />}
        </DetailItem>
        <DetailItem label="Reported">{formatFullDateTime(new Date(request.reportedAt))}</DetailItem>
        <DetailItem label="Due">
          <Box
            component="span"
            sx={request.isOverdue ? { color: 'error.main', fontWeight: 600 } : undefined}
          >
            {formatFullDateTime(new Date(request.dueAt))}
          </Box>
        </DetailItem>
      </DetailList>
    </>
  );
}

/** A person's name, linking to their user drawer. */
function UserLink({ user }: { user: RequestUser }) {
  return (
    <Link component={RouterLink} to={drawerPath('/users', user.id)}>
      {user.name}
    </Link>
  );
}
