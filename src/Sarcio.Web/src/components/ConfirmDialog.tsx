import { useState } from 'react';
import type { ReactNode } from 'react';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogActions from '@mui/material/DialogActions';
import DialogContent from '@mui/material/DialogContent';
import DialogContentText from '@mui/material/DialogContentText';
import DialogTitle from '@mui/material/DialogTitle';
import SaveErrorAlert from './SaveErrorAlert';

interface ConfirmDialogProps {
  open: boolean;
  title: string;
  /** What will happen, in plain words. */
  children: ReactNode;
  confirmLabel: string;
  /** The button that closes without doing anything, e.g. "Keep it". */
  keepLabel?: string;
  /** Red for actions that remove something. */
  destructive?: boolean;
  /** Does the action; throws an ApiError when the API refuses. The dialog stays open to show why. */
  onConfirm: () => Promise<void>;
  onClose: () => void;
  /** What failed, e.g. "Couldn't retire the equipment." The server's explanation follows it. */
  failure: string;
  /** Shown with Reload when someone else saved first. */
  conflictMessage?: string;
  /** Loads the latest version after someone else saved first; the dialog then closes. */
  onReload?: () => void;
}

/** Asks before an action, runs it, and shows why when it is refused. */
export default function ConfirmDialog({
  open,
  title,
  children,
  confirmLabel,
  keepLabel = 'Cancel',
  destructive = false,
  onConfirm,
  onClose,
  failure,
  conflictMessage,
  onReload,
}: ConfirmDialogProps) {
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<unknown>();

  const confirm = async () => {
    setSaving(true);
    setError(undefined);
    try {
      await onConfirm();
    } catch (failed) {
      setError(failed);
    } finally {
      setSaving(false);
    }
  };

  return (
    <Dialog
      open={open}
      onClose={saving ? undefined : onClose}
      aria-labelledby="confirm-dialog-title"
      fullWidth
      maxWidth="xs"
      // Each opening starts without the last error.
      slotProps={{ transition: { onExited: () => setError(undefined) } }}
    >
      <DialogTitle id="confirm-dialog-title">{title}</DialogTitle>
      <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
        <DialogContentText>{children}</DialogContentText>
        {error !== undefined && (
          <SaveErrorAlert
            error={error}
            failure={failure}
            conflictMessage={conflictMessage}
            onReload={
              onReload &&
              (() => {
                onReload();
                onClose();
              })
            }
          />
        )}
      </DialogContent>
      <DialogActions>
        <Button variant="outlined" color="secondary" onClick={onClose} disabled={saving} autoFocus>
          {keepLabel}
        </Button>
        <Button variant="contained" color={destructive ? 'error' : 'primary'} loading={saving} onClick={confirm}>
          {confirmLabel}
        </Button>
      </DialogActions>
    </Dialog>
  );
}
