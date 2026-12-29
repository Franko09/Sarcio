import { useState } from 'react';
import type { ReactElement } from 'react';
import Button from '@mui/material/Button';
import Stack from '@mui/material/Stack';
import ConfirmDialog from './ConfirmDialog';

/** How an action is shown: its button, and the confirmation asked before it runs. */
export interface ActionCopy {
  label: string;
  icon: ReactElement;
  /** What happens, in the confirmation. */
  explanation: string;
  /** Shown if it fails, e.g. "Couldn't retire the equipment." */
  failure: string;
  /** Red, for actions that can't be undone. */
  destructive?: boolean;
}

interface DrawerActionsProps<A extends string> {
  /** The actions to offer, in order. */
  actions: readonly A[];
  copy: Record<A, ActionCopy>;
  /** What the actions apply to, for the confirmation's title, e.g. "PRS-03" in "Retire PRS-03?". */
  subject: string;
  /** Shown when someone else saved first. */
  conflictMessage: string;
  onReload: () => void;
  /** Runs the confirmed action. Throws an ApiError when refused; the confirmation shows why. */
  onConfirm: (action: A) => Promise<void>;
}

/** The buttons at the foot of a drawer, each asking for confirmation before it runs. */
export default function DrawerActions<A extends string>({
  actions,
  copy,
  subject,
  conflictMessage,
  onReload,
  onConfirm,
}: DrawerActionsProps<A>) {
  const [confirming, setConfirming] = useState<A>();

  return (
    <>
      <Stack direction="row" sx={{ gap: 1, mt: 3, flexWrap: 'wrap' }}>
        {actions.map((action) => (
          <Button
            key={action}
            variant="outlined"
            color={copy[action].destructive ? 'error' : 'secondary'}
            startIcon={copy[action].icon}
            onClick={() => setConfirming(action)}
          >
            {copy[action].label}
          </Button>
        ))}
      </Stack>
      {confirming && (
        <ConfirmDialog
          open
          title={`${copy[confirming].label} ${subject}?`}
          confirmLabel={copy[confirming].label}
          destructive={copy[confirming].destructive}
          failure={copy[confirming].failure}
          conflictMessage={conflictMessage}
          onReload={onReload}
          onClose={() => setConfirming(undefined)}
          onConfirm={async () => {
            await onConfirm(confirming);
            setConfirming(undefined);
          }}
        >
          {copy[confirming].explanation}
        </ConfirmDialog>
      )}
    </>
  );
}
