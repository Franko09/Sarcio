import type { ReactNode } from 'react';
import Alert from '@mui/material/Alert';
import Box from '@mui/material/Box';
import Button from '@mui/material/Button';
import Chip from '@mui/material/Chip';
import Divider from '@mui/material/Divider';
import Skeleton from '@mui/material/Skeleton';
import Stack from '@mui/material/Stack';
import Typography from '@mui/material/Typography';
import DrawerHeader from '../../components/DrawerHeader';
import { isNotFound } from '../../lib/api';
import { formatFullDateTime } from '../../lib/dates';
import type { AsyncState } from '../../lib/useAsync';
import AssigneeText from './AssigneeText';
import { overdueAppearance, priorityAppearance, statusAppearance } from './requestAppearance';
import type { WorkRequest } from './types';
import { useRequest } from './useRequests';

interface RequestDetailsProps {
  number: string;
  titleId: string;
  onClose: () => void;
}

/** Everything about one request: chips, description and the remaining fields. */
export default function RequestDetails({ number, titleId, onClose }: RequestDetailsProps) {
  const { state, retry } = useRequest(number);

  return (
    <>
      <DrawerHeader overline={number} title={<Heading state={state} />} titleId={titleId} onClose={onClose} />

      {state.status === 'loading' && <DetailsSkeleton />}
      {state.status === 'failed' &&
        (isNotFound(state.error) ? (
          <Alert severity="info">
            There is no work request {number}. It may have been typed wrong in the link.
          </Alert>
        ) : (
          <Alert
            severity="error"
            action={
              <Button color="inherit" size="small" onClick={retry}>
                Retry
              </Button>
            }
          >
            Couldn't load this request. {state.error.message}
          </Alert>
        ))}
      {state.status === 'loaded' && <RequestFields request={state.data} />}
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

      <section>
        <Typography variant="subtitle2" component="h3" gutterBottom>
          Description
        </Typography>
        <Typography
          variant="body2"
          sx={{
            whiteSpace: 'pre-line',
            ...(!request.description && { color: 'text.secondary', fontStyle: 'italic' }),
          }}
        >
          {request.description ?? 'No description given.'}
        </Typography>
      </section>

      <Divider />

      <Box
        component="dl"
        sx={{
          display: 'grid',
          gridTemplateColumns: 'max-content 1fr',
          columnGap: 3,
          rowGap: 1.5,
          m: 0,
          typography: 'body2',
          '& dt': { color: 'text.secondary' },
          '& dd': { m: 0 },
        }}
      >
        <Field label="Machine">{request.machine}</Field>
        <Field label="Reported by">{request.reportedBy}</Field>
        <Field label="Assigned to">
          <AssigneeText name={request.assignedTo} />
        </Field>
        <Field label="Reported">{formatFullDateTime(new Date(request.reportedAt))}</Field>
        <Field label="Due">
          <Box
            component="span"
            sx={request.isOverdue ? { color: 'error.main', fontWeight: 600 } : undefined}
          >
            {formatFullDateTime(new Date(request.dueAt))}
          </Box>
        </Field>
      </Box>
    </>
  );
}

function Field({ label, children }: { label: string; children: ReactNode }) {
  return (
    <>
      <dt>{label}</dt>
      <dd>{children}</dd>
    </>
  );
}

function DetailsSkeleton() {
  return (
    <Stack sx={{ gap: 1.5 }} aria-busy="true" aria-label="Loading request">
      <Stack direction="row" sx={{ gap: 1 }}>
        <Skeleton variant="rounded" width={90} height={24} />
        <Skeleton variant="rounded" width={120} height={24} />
      </Stack>
      <Skeleton variant="text" width="40%" />
      <Skeleton variant="rounded" height={64} />
      {Array.from({ length: 5 }, (_, i) => (
        <Skeleton key={i} variant="text" />
      ))}
    </Stack>
  );
}
