import Alert from '@mui/material/Alert';
import Button from '@mui/material/Button';
import { isConcurrencyConflict } from '../lib/api';

interface SaveErrorAlertProps {
  error: unknown;
  /** What failed, e.g. "Couldn't save the request." The server's explanation follows it. */
  failure: string;
  /**
   * Shown with a Reload button when someone else saved first, e.g. "This request was changed by
   * someone else. Reload to see their changes, then edit again."
   */
  conflictMessage?: string;
  /** Loads the latest version. Without it (or the message), a conflict shows as a plain error. */
  onReload?: () => void;
}

/** Why a save was refused, with a Reload button when someone else saved first. */
export default function SaveErrorAlert({ error, failure, conflictMessage, onReload }: SaveErrorAlertProps) {
  if (isConcurrencyConflict(error) && conflictMessage && onReload) {
    return (
      <Alert
        severity="warning"
        action={
          <Button color="inherit" size="small" onClick={onReload}>
            Reload
          </Button>
        }
      >
        {conflictMessage}
      </Alert>
    );
  }

  return (
    <Alert severity="error">
      {failure} {error instanceof Error ? error.message : 'Unknown error.'}
    </Alert>
  );
}
