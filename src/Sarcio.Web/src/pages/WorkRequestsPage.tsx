import { useMemo, useState } from 'react';
import Button from '@mui/material/Button';
import AddRounded from '@mui/icons-material/AddRounded';
import LoadErrorAlert from '../components/LoadErrorAlert';
import PageHeader from '../components/PageHeader';
import SuccessSnackbar from '../components/SuccessSnackbar';
import { changeMessage } from '../features/workRequests/changes';
import { assetsOf, assigneesOf, createRequestPredicate, reportersOf } from '../features/workRequests/filters';
import RequestDrawer from '../features/workRequests/RequestDrawer';
import RequestFilterBar from '../features/workRequests/RequestFilterBar';
import RequestList from '../features/workRequests/RequestList';
import { useRequestFilters } from '../features/workRequests/useRequestFilters';
import type { RequestChange, WorkRequest } from '../features/workRequests/types';
import { useRequests } from '../features/workRequests/useRequests';
import { useDrawerUrl } from '../lib/useDrawerUrl';

export default function WorkRequestsPage() {
  const { state, retry, reload } = useRequests();
  const { filters, changeFilters, clearFilters, isDefault } = useRequestFilters();
  const drawer = useDrawerUrl('/requests', 'number');
  const [message, setMessage] = useState<string>();

  const visibleRequests = useMemo(
    () => (state.status === 'loaded' ? state.data.filter(createRequestPredicate(filters)) : []),
    [state, filters],
  );

  const allAssets = useMemo(() => (state.status === 'loaded' ? assetsOf(state.data) : []), [state]);
  const allReporters = useMemo(() => (state.status === 'loaded' ? reportersOf(state.data) : []), [state]);
  const allAssignees = useMemo(() => (state.status === 'loaded' ? assigneesOf(state.data) : []), [state]);

  let emptyText: string | undefined;
  if (state.status === 'failed') emptyText = 'Requests could not be loaded';
  else if (state.status === 'loaded' && state.data.length > 0) emptyText = 'No requests match these filters';

  const handleCreated = (request: WorkRequest) => {
    setMessage(`${request.number} reported`);
    drawer.openDetails(request.number);
    reload();
  };

  const handleChanged = (request: WorkRequest, change: RequestChange) => {
    setMessage(changeMessage(request, change));
    reload();
  };

  return (
    <>
      <PageHeader
        title="Requests"
        description="Equipment breakdowns reported on the shop floor, from report to repair."
        actions={
          <Button variant="contained" startIcon={<AddRounded />} onClick={drawer.openCreate}>
            New request
          </Button>
        }
      />
      {state.status === 'failed' && (
        <LoadErrorAlert message="Couldn't load the requests." error={state.error} onRetry={retry} />
      )}
      <RequestFilterBar
        filters={filters}
        assets={allAssets}
        reporters={allReporters}
        assignees={allAssignees}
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
        onCreated={handleCreated}
        onChanged={handleChanged}
      />
      <SuccessSnackbar message={message} onClose={() => setMessage(undefined)} />
    </>
  );
}
