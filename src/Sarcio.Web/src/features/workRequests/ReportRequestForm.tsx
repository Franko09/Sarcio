import DrawerHeader from '../../components/DrawerHeader';
import { reportRequest } from './api';
import RequestForm from './RequestForm';
import type { NewWorkRequest, WorkRequest } from './types';

const emptyRequest: NewWorkRequest = {
  title: '',
  machine: '',
  priority: 'Normal',
  description: '',
  reportedBy: '',
};

interface ReportRequestFormProps {
  titleId: string;
  onClose: () => void;
  /** Called with the saved request once the API has created it. */
  onReported: (request: WorkRequest) => void;
}

/** Reporting a broken machine: the request form, empty, with "Reported by". */
export default function ReportRequestForm({ titleId, onClose, onReported }: ReportRequestFormProps) {
  return (
    <>
      <DrawerHeader overline="New request" title="Report a broken machine" titleId={titleId} onClose={onClose} />
      <RequestForm
        initialValues={emptyRequest}
        showReporter
        submitLabel="Report request"
        onSubmit={reportRequest}
        onSaved={onReported}
        onCancel={onClose}
      />
    </>
  );
}
