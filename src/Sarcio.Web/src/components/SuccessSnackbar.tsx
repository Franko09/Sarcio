import Alert from '@mui/material/Alert';
import Snackbar from '@mui/material/Snackbar';

interface SuccessSnackbarProps {
  /** What was done, e.g. "PRS-04 added"; nothing shows while undefined. */
  message: string | undefined;
  onClose: () => void;
}

/** A short confirmation at the bottom of the page that something was saved. Hides by itself. */
export default function SuccessSnackbar({ message, onClose }: SuccessSnackbarProps) {
  return (
    <Snackbar
      open={message !== undefined}
      autoHideDuration={5000}
      onClose={(_, reason) => reason !== 'clickaway' && onClose()}
      anchorOrigin={{ vertical: 'bottom', horizontal: 'center' }}
    >
      <Alert severity="success" variant="filled" onClose={onClose}>
        {message}
      </Alert>
    </Snackbar>
  );
}
