import { useState } from 'react';
import type { FormEvent } from 'react';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogActions from '@mui/material/DialogActions';
import DialogContent from '@mui/material/DialogContent';
import DialogContentText from '@mui/material/DialogContentText';
import DialogTitle from '@mui/material/DialogTitle';
import OutlinedInput from '@mui/material/OutlinedInput';
import FormField from '../../components/FormField';
import SaveErrorAlert from '../../components/SaveErrorAlert';
import { ApiError } from '../../lib/api';
import { cancelRequest } from './api';
import { requestLimits, validateCancellation } from './rules';
import type { WorkRequest } from './types';

interface CancelRequestDialogProps {
  open: boolean;
  /** The request to cancel, as the user sees it; its version guards against changes they haven't seen. */
  request: WorkRequest;
  /** Closes without cancelling. */
  onClose: () => void;
  onCancelled: (request: WorkRequest) => void;
  /** Loads the latest version after someone else saved first. */
  onReload: () => void;
}

/** Asks for the reason before cancelling a request, and says that it stays in the history. */
export default function CancelRequestDialog({ open, request, onClose, onCancelled, onReload }: CancelRequestDialogProps) {
  const [saving, setSaving] = useState(false);
  const titleId = `cancel-${request.number}-title`;

  return (
    <Dialog
      open={open}
      onClose={saving ? undefined : onClose}
      aria-labelledby={titleId}
      fullWidth
      maxWidth="xs"
      slotProps={{ transition: { onExited: () => setSaving(false) } }}
    >
      {/* Mounted only while open, so each opening starts with an empty reason. */}
      {open && (
        <CancelRequestForm
          request={request}
          titleId={titleId}
          saving={saving}
          setSaving={setSaving}
          onClose={onClose}
          onCancelled={onCancelled}
          onReload={() => {
            onReload();
            onClose();
          }}
        />
      )}
    </Dialog>
  );
}

interface CancelRequestFormProps extends Omit<CancelRequestDialogProps, 'open'> {
  titleId: string;
  saving: boolean;
  setSaving: (saving: boolean) => void;
}

function CancelRequestForm({ request, titleId, saving, setSaving, onClose, onCancelled, onReload }: CancelRequestFormProps) {
  const [reason, setReason] = useState('');
  const [error, setError] = useState<string>();
  const [saveError, setSaveError] = useState<unknown>();

  const submit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSaveError(undefined);

    const problem = validateCancellation(reason).reason?.[0];
    if (problem) {
      setError(problem);
      return;
    }

    setSaving(true);
    let cancelled: WorkRequest;
    try {
      cancelled = await cancelRequest(request.number, reason, request.version);
    } catch (failure) {
      const reasonError = failure instanceof ApiError ? failure.fieldErrors.reason?.[0] : undefined;
      if (reasonError) setError(reasonError);
      else setSaveError(failure);
      setSaving(false);
      return;
    }
    onCancelled(cancelled);
  };

  return (
    <form noValidate onSubmit={submit}>
      <DialogTitle id={titleId}>Cancel {request.number}?</DialogTitle>
      <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
        <DialogContentText>
          Cancel it when no repair is needed. It stays in the history as Cancelled, with your reason, and can't be
          reopened.
        </DialogContentText>
        <FormField
          label="Reason"
          required
          error={error}
          helperText={`${reason.length} / ${requestLimits.cancellationReason}`}
        >
          {(input) => (
            <OutlinedInput
              {...input}
              autoFocus
              multiline
              minRows={3}
              placeholder="e.g. Not a fault, reported twice, machine retired"
              value={reason}
              onChange={(event) => {
                setReason(event.target.value);
                setError(undefined);
              }}
              inputProps={{ maxLength: requestLimits.cancellationReason }}
            />
          )}
        </FormField>
        {saveError !== undefined && (
          <SaveErrorAlert
            error={saveError}
            failure="Couldn't cancel the request."
            conflictMessage="This request was changed by someone else. Reload to see their changes, then decide again."
            onReload={onReload}
          />
        )}
      </DialogContent>
      <DialogActions>
        <Button variant="outlined" color="secondary" onClick={onClose} disabled={saving}>
          Keep request
        </Button>
        <Button type="submit" variant="contained" color="error" loading={saving}>
          Cancel request
        </Button>
      </DialogActions>
    </form>
  );
}
