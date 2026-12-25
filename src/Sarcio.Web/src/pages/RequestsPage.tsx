import { useMemo } from 'react';
import Alert from '@mui/material/Alert';
import Button from '@mui/material/Button';
import PageHeader from '../components/PageHeader';
import { createRequestPredicate } from '../features/requests/filters';
import RequestDetailsDrawer from '../features/requests/RequestDetailsDrawer';
import RequestFilterBar from '../features/requests/RequestFilterBar';
import RequestList from '../features/requests/RequestList';
import { useRequestDrawer } from '../features/requests/useRequestDrawer';
import { useRequestFilters } from '../features/requests/useRequestFilters';
import { useRequests } from '../features/requests/useRequests';

export default function RequestsPage() {
  const { state, retry } = useRequests();
  const { filters, changeFilters, clearFilters, isDefault } = useRequestFilters();
  const drawer = useRequestDrawer();

  const visibleRequests = useMemo(
    () => (state.status === 'loaded' ? state.data.filter(createRequestPredicate(filters)) : []),
    [state, filters],
  );

  let emptyText: string | undefined;
  if (state.status === 'failed') emptyText = 'Requests could not be loaded';
  else if (state.status === 'loaded' && state.data.length > 0) emptyText = 'No requests match these filters';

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
        onOpenRequest={(request) => drawer.open(request.number)}
      />
      <RequestDetailsDrawer number={drawer.number} onClose={drawer.close} />
    </>
  );
}
