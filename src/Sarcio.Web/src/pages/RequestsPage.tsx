import PageHeader from '../components/PageHeader';
import RequestList from '../features/requests/RequestList';
import { mockRequests } from '../features/requests/mockRequests';

export default function RequestsPage() {
  return (
    <>
      <PageHeader
        title="Requests"
        description="Machine breakdowns reported on the shop floor, from report to repair."
      />
      <RequestList requests={mockRequests} />
    </>
  );
}
