import { Fragment, useId, useState } from 'react';
import type { ReactNode } from 'react';
import Drawer from '@mui/material/Drawer';
import { drawerViewKey } from '../lib/useDrawerUrl';
import type { DrawerView } from '../lib/useDrawerUrl';

interface SideDrawerProps {
  /** What to show, from useDrawerUrl; the drawer is closed when undefined. */
  view: DrawerView;
  onClose: () => void;
  /** The content for a view. Give `titleId` to the heading, so the drawer is named after it. */
  children: (view: NonNullable<DrawerView>, titleId: string) => ReactNode;
}

/** A drawer that slides in from the right over a list, full width on a phone. */
export default function SideDrawer({ view, onClose, children }: SideDrawerProps) {
  // Keep showing the last content while the drawer slides out after closing.
  const [shown, setShown] = useState(view);
  if (view && (!shown || drawerViewKey(view) !== drawerViewKey(shown))) setShown(view);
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
      {/* A new key resets the content, e.g. a form's values. */}
      {shown && <Fragment key={drawerViewKey(shown)}>{children(shown, titleId)}</Fragment>}
    </Drawer>
  );
}
