import { useId, useState } from 'react';
import Drawer from '@mui/material/Drawer';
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

/** A key that changes when the drawer should show something else, resetting the content. */
const keyOf = (view: RequestDrawerView) => (view?.kind === 'details' ? view.number : view?.kind);

/** The drawer that slides in from the right over the list: a request's details, or the new-request form. */
export default function RequestDrawer({ view, onClose, onReported, onChanged }: RequestDrawerProps) {
  // Keep showing the last content while the drawer slides out after closing.
  const [shown, setShown] = useState(view);
  if (view && keyOf(view) !== keyOf(shown)) setShown(view);
  const titleId = useId();

  return (
    <Drawer
      anchor="right"
      open={view !== undefined}
      onClose={onClose}
      slotProps={{
        paper: {
          'aria-labelledby': titleId,
          sx: { width: { xs: '100%', sm: 480 }, p: 3, gap: 2 },
        },
      }}
    >
      {shown?.kind === 'details' && (
        <RequestDetails
          key={shown.number}
          number={shown.number}
          titleId={titleId}
          onClose={onClose}
          onChanged={onChanged}
        />
      )}
      {shown?.kind === 'report' && (
        <ReportRequestForm titleId={titleId} onClose={onClose} onReported={onReported} />
      )}
    </Drawer>
  );
}
