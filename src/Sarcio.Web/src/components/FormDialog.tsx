import { useState } from 'react';
import type { ReactNode } from 'react';
import Dialog from '@mui/material/Dialog';

/** What a dialog's form is given: whether it is saving, and how to say so. */
export interface FormDialogState {
  saving: boolean;
  setSaving: (saving: boolean) => void;
}

interface FormDialogProps {
  open: boolean;
  /** The id of the form's title, which names the dialog. */
  titleId: string;
  /** Closes without saving; refused while saving. */
  onClose: () => void;
  /** The form, mounted only while open so each opening starts afresh. */
  children: (state: FormDialogState) => ReactNode;
}

/** A small dialog holding a form, e.g. the reason to cancel a request; it can't be closed mid-save. */
export default function FormDialog({ open, titleId, onClose, children }: FormDialogProps) {
  const [saving, setSaving] = useState(false);

  return (
    <Dialog
      open={open}
      onClose={saving ? undefined : onClose}
      aria-labelledby={titleId}
      fullWidth
      maxWidth="xs"
      slotProps={{ transition: { onExited: () => setSaving(false) } }}
    >
      {open && children({ saving, setSaving })}
    </Dialog>
  );
}
