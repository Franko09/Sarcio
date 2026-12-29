import { useState } from 'react';
import Alert from '@mui/material/Alert';
import Snackbar from '@mui/material/Snackbar';

interface SuccessSnackbarProps {
  /** What was done, e.g. "PRS-04 added"; nothing shows while undefined. */
  message: string | undefined;
  onClose: () => void;
}

/** A short confirmation at the bottom of the page that something was saved. Hides by itself. */
export default function SuccessSnackbar({ message, onClose }: SuccessSnackbarProps) {
  // Each new message gets its own snackbar, so it is shown for the full time even when it replaces one
  // still on screen (the timer only starts when a snackbar opens). The last text stays while it fades out.
  const [shown, setShown] = useState({ text: message, key: 0 });
  if (message !== undefined && message !== shown.text) {
    setShown({ text: message, key: shown.key + 1 });
  }

  return (
    <Snackbar
      key={shown.key}
      open={message !== undefined}
      autoHideDuration={5000}
      onClose={(_, reason) => reason !== 'clickaway' && onClose()}
      anchorOrigin={{ vertical: 'bottom', horizontal: 'center' }}
    >
      <Alert severity="success" variant="filled" onClose={onClose}>
        {shown.text}
      </Alert>
    </Snackbar>
  );
}
