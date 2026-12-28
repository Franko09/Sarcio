import SideDrawer from '../../components/SideDrawer';
import type { DrawerView } from '../../lib/useDrawerUrl';
import CreateRequestForm from './CreateRequestForm';
import RequestDetails from './RequestDetails';
import type { RequestChange, WorkRequest } from './types';

interface RequestDrawerProps {
  /** What to show; the drawer is closed when undefined. */
  view: DrawerView;
  onClose: () => void;
  onCreated: (request: WorkRequest) => void;
  /** Called after an existing request was edited or cancelled. */
  onChanged: (request: WorkRequest, change: RequestChange) => void;
}

/** The drawer over the request list: a request's details, or the new-request form. */
export default function RequestDrawer({ view, onClose, onCreated, onChanged }: RequestDrawerProps) {
  return (
    <SideDrawer view={view} onClose={onClose}>
      {(shown, titleId) =>
        shown.kind === 'details' ? (
          <RequestDetails number={shown.id} titleId={titleId} onClose={onClose} onChanged={onChanged} />
        ) : (
          <CreateRequestForm titleId={titleId} onClose={onClose} onCreated={onCreated} />
        )
      }
    </SideDrawer>
  );
}
