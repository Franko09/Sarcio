import Alert from '@mui/material/Alert';
import Button from '@mui/material/Button';
import { isConcurrencyConflict } from '../../lib/api';

interface SaveErrorAlertProps {
  error: unknown;
  /** What failed, e.g. "Couldn't save the request." The server's explanation follows it. */
  failure: string;
  /** What to do after reloading when someone else saved first, e.g. "then edit again". */
  afterReload: string;
  /** Loads the latest version. Without it, a conflict shows as a plain error. */
  onReload?: () => void;
}

/** Why a change to a request was refused, with a Reload button when someone else saved first. */
export default function SaveErrorAlert({ error, failure, afterReload, onReload }: SaveErrorAlertProps) {
  if (isConcurrencyConflict(error) && onReload) {
    return (
      <Alert
        severity="warning"
        action={
          <Button color="inherit" size="small" onClick={onReload}>
            Reload
          </Button>
        }
      >
        This request was changed by someone else. Reload to see their changes, {afterReload}.
      </Alert>
    );
  }

  return (
    <Alert severity="error">
      {failure} {error instanceof Error ? error.message : 'Unknown error.'}
    </Alert>
  );
}
