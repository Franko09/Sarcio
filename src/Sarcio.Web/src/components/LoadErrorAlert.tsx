import Alert from '@mui/material/Alert';
import Button from '@mui/material/Button';

interface LoadErrorAlertProps {
  /** What couldn't be loaded, e.g. "Couldn't load the requests." */
  message: string;
  error: Error;
  onRetry: () => void;
}

/** Says a load failed, with the reason and a Retry button. */
export default function LoadErrorAlert({ message, error, onRetry }: LoadErrorAlertProps) {
  return (
    <Alert
      severity="error"
      sx={{ mb: 2 }}
      action={
        <Button color="inherit" size="small" onClick={onRetry}>
          Retry
        </Button>
      }
    >
      {message} {error.message}
    </Alert>
  );
}
