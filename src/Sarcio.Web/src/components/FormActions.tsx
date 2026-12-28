import Button from '@mui/material/Button';
import Stack from '@mui/material/Stack';
import DiscardChangesDialog from './DiscardChangesDialog';

interface FormActionsProps {
  submitLabel: string;
  saving: boolean;
  onCancel: () => void;
  /** From useForm: asks before unsaved changes are lost. */
  discardDialog: { open: boolean; onKeepEditing: () => void; onDiscard: () => void };
}

/** The buttons at the bottom of a drawer form, Cancel and submit, and the discard-changes question. */
export default function FormActions({ submitLabel, saving, onCancel, discardDialog }: FormActionsProps) {
  return (
    <>
      <Stack direction="row" sx={{ gap: 1, justifyContent: 'flex-end', mt: 'auto', pt: 1 }}>
        <Button variant="outlined" color="secondary" onClick={onCancel} disabled={saving}>
          Cancel
        </Button>
        <Button type="submit" variant="contained" loading={saving}>
          {submitLabel}
        </Button>
      </Stack>
      <DiscardChangesDialog {...discardDialog} />
    </>
  );
}
