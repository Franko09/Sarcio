import { Fragment, useId, useState } from 'react';
import type { ReactNode } from 'react';
import Drawer from '@mui/material/Drawer';

interface SideDrawerProps<V> {
  /** What to show; the drawer is closed when undefined. */
  view: V | undefined;
  /** A key that changes when the drawer should show something else, resetting the content. */
  keyOf: (view: V) => string;
  onClose: () => void;
  /** The content for a view. Give `titleId` to the heading, so the drawer is named after it. */
  children: (view: V, titleId: string) => ReactNode;
}

/** A drawer that slides in from the right over a list, full width on a phone. */
export default function SideDrawer<V>({ view, keyOf, onClose, children }: SideDrawerProps<V>) {
  // Keep showing the last content while the drawer slides out after closing.
  const [shown, setShown] = useState(view);
  if (view !== undefined && (shown === undefined || keyOf(view) !== keyOf(shown))) setShown(view);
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
      {shown !== undefined && <Fragment key={keyOf(shown)}>{children(shown, titleId)}</Fragment>}
    </Drawer>
  );
}
