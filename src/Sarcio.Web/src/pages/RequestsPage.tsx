import Alert from '@mui/material/Alert';
import Button from '@mui/material/Button';
import PageHeader from '../components/PageHeader';
import RequestList from '../features/requests/RequestList';
import { useRequests } from '../features/requests/useRequests';

export default function RequestsPage() {
  const { state, retry } = useRequests();

  return (
    <>
      <PageHeader
        title="Requests"
        description="Machine breakdowns reported on the shop floor, from report to repair."
      />
      {state.status === 'failed' && (
        <Alert
          severity="error"
          sx={{ mb: 2 }}
          action={
            <Button color="inherit" size="small" onClick={retry}>
              Retry
            </Button>
          }
        >
          Couldn't load the requests. {state.error}
        </Alert>
      )}
      <RequestList
        requests={state.status === 'loaded' ? state.requests : []}
        loading={state.status === 'loading'}
        emptyText={state.status === 'failed' ? 'Requests could not be loaded' : undefined}
      />
    </>
  );
}
