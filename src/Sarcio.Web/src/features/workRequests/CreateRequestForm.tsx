import DrawerHeader from '../../components/DrawerHeader';
import { createRequest } from './api';
import RequestForm from './RequestForm';
import type { WorkRequest } from './types';
import { emptyRequestValues } from './values';

interface CreateRequestFormProps {
  titleId: string;
  onClose: () => void;
  /** Called with the saved request once the API has created it. */
  onCreated: (request: WorkRequest) => void;
}

/** Reporting broken equipment: the request form, empty, with "Reported by". */
export default function CreateRequestForm({ titleId, onClose, onCreated }: CreateRequestFormProps) {
  return (
    <>
      <DrawerHeader overline="New request" title="Report a broken machine" titleId={titleId} onClose={onClose} />
      <RequestForm
        initialValues={emptyRequestValues}
        mode="create"
        submitLabel="Report request"
        onSubmit={createRequest}
        onSaved={onCreated}
        onCancel={onClose}
      />
    </>
  );
}
