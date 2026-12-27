import { useMemo, useState } from 'react';
import Alert from '@mui/material/Alert';
import Button from '@mui/material/Button';
import Snackbar from '@mui/material/Snackbar';
import AddRounded from '@mui/icons-material/AddRounded';
import PageHeader from '../components/PageHeader';
import { createRequestPredicate } from '../features/workRequests/filters';
import RequestDrawer from '../features/workRequests/RequestDrawer';
import RequestFilterBar from '../features/workRequests/RequestFilterBar';
import RequestList from '../features/workRequests/RequestList';
import { useRequestDrawer } from '../features/workRequests/useRequestDrawer';
import { useRequestFilters } from '../features/workRequests/useRequestFilters';
import type { RequestChange, WorkRequest } from '../features/workRequests/types';
import { useRequests } from '../features/workRequests/useRequests';

export default function WorkRequestsPage() {
  const { state, retry, reload } = useRequests();
  const { filters, changeFilters, clearFilters, isDefault } = useRequestFilters();
  const drawer = useRequestDrawer();
  const [message, setMessage] = useState<string>();

  const visibleRequests = useMemo(
    () => (state.status === 'loaded' ? state.data.filter(createRequestPredicate(filters)) : []),
    [state, filters],
  );

  let emptyText: string | undefined;
  if (state.status === 'failed') emptyText = 'Requests could not be loaded';
  else if (state.status === 'loaded' && state.data.length > 0) emptyText = 'No requests match these filters';

  const handleReported = (request: WorkRequest) => {
    setMessage(`${request.number} reported`);
    drawer.openDetails(request.number);
    reload();
  };

  const handleChanged = (request: WorkRequest, change: RequestChange) => {
    setMessage(`${request.number} ${change}`);
    reload();
  };

  return (
    <>
      <PageHeader
        title="Requests"
        description="Machine breakdowns reported on the shop floor, from report to repair."
        actions={
          <Button variant="contained" startIcon={<AddRounded />} onClick={drawer.openReport}>
            New request
          </Button>
        }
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
          Couldn't load the requests. {state.error.message}
        </Alert>
      )}
      <RequestFilterBar
        filters={filters}
        onChange={changeFilters}
        onClear={clearFilters}
        canClear={!isDefault}
      />
      <RequestList
        requests={visibleRequests}
        loading={state.status === 'loading'}
        emptyText={emptyText}
        onOpenRequest={(request) => drawer.openDetails(request.number)}
      />
      <RequestDrawer
        view={drawer.view}
        onClose={drawer.close}
        onReported={handleReported}
        onChanged={handleChanged}
      />
      <Snackbar
        open={message !== undefined}
        autoHideDuration={5000}
        onClose={(_, reason) => reason !== 'clickaway' && setMessage(undefined)}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'center' }}
      >
        <Alert severity="success" variant="filled" onClose={() => setMessage(undefined)}>
          {message}
        </Alert>
      </Snackbar>
    </>
  );
}
