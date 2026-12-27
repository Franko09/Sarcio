import SideDrawer from '../../components/SideDrawer';
import ReportRequestForm from './ReportRequestForm';
import RequestDetails from './RequestDetails';
import type { RequestChange, WorkRequest } from './types';
import type { RequestDrawerView } from './useRequestDrawer';

interface RequestDrawerProps {
  /** What to show; the drawer is closed when undefined. */
  view: RequestDrawerView;
  onClose: () => void;
  onReported: (request: WorkRequest) => void;
  /** Called after an existing request was edited or cancelled. */
  onChanged: (request: WorkRequest, change: RequestChange) => void;
}

type OpenView = NonNullable<RequestDrawerView>;

const keyOf = (view: OpenView) => (view.kind === 'details' ? view.number : view.kind);

/** The drawer over the request list: a request's details, or the new-request form. */
export default function RequestDrawer({ view, onClose, onReported, onChanged }: RequestDrawerProps) {
  return (
    <SideDrawer view={view} keyOf={keyOf} onClose={onClose}>
      {(shown, titleId) =>
        shown.kind === 'details' ? (
          <RequestDetails number={shown.number} titleId={titleId} onClose={onClose} onChanged={onChanged} />
        ) : (
          <ReportRequestForm titleId={titleId} onClose={onClose} onReported={onReported} />
        )
      }
    </SideDrawer>
  );
}
