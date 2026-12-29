import { useState } from 'react';
import type { FormEvent } from 'react';
import Button from '@mui/material/Button';
import DialogActions from '@mui/material/DialogActions';
import DialogContent from '@mui/material/DialogContent';
import DialogContentText from '@mui/material/DialogContentText';
import DialogTitle from '@mui/material/DialogTitle';
import FormDialog from '../../components/FormDialog';
import type { FormDialogState } from '../../components/FormDialog';
import FormField from '../../components/FormField';
import SaveErrorAlert from '../../components/SaveErrorAlert';
import { ApiError } from '../../lib/api';
import UserPicker from '../users/UserPicker';
import { assignRequest } from './api';
import type { WorkRequest } from './types';

const technicianOnly = ['Technician'] as const;

interface AssignRequestDialogProps {
  open: boolean;
  /** The request to assign, as the user sees it; its version guards against changes they haven't seen. */
  request: WorkRequest;
  /** Closes without assigning. */
  onClose: () => void;
  onAssigned: (request: WorkRequest) => void;
  /** Loads the latest version after someone else saved first. */
  onReload: () => void;
}

/** Picks the technician to give a request to, or another one when it already has one. */
export default function AssignRequestDialog({ open, request, onClose, onAssigned, onReload }: AssignRequestDialogProps) {
  const titleId = `assign-${request.number}-title`;

  return (
    <FormDialog open={open} titleId={titleId} onClose={onClose}>
      {(state) => (
        <AssignRequestForm
          {...state}
          request={request}
          titleId={titleId}
          onClose={onClose}
          onAssigned={onAssigned}
          onReload={() => {
            onReload();
            onClose();
          }}
        />
      )}
    </FormDialog>
  );
}

interface AssignRequestFormProps extends Omit<AssignRequestDialogProps, 'open'>, FormDialogState {
  titleId: string;
}

function AssignRequestForm({ request, titleId, saving, setSaving, onClose, onAssigned, onReload }: AssignRequestFormProps) {
  const current = request.assignedTo;
  const [technicianId, setTechnicianId] = useState('');
  const [error, setError] = useState<string>();
  const [saveError, setSaveError] = useState<unknown>();

  const submit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSaveError(undefined);
    if (!technicianId) {
      setError('Choose a technician.');
      return;
    }

    setSaving(true);
    let assigned: WorkRequest;
    try {
      assigned = await assignRequest(request.number, technicianId, request.version);
    } catch (failure) {
      const fieldError = failure instanceof ApiError ? failure.fieldErrors.technicianId?.[0] : undefined;
      if (fieldError) setError(fieldError);
      else setSaveError(failure);
      setSaving(false);
      return;
    }
    onAssigned(assigned);
  };

  const action = current ? 'Reassign' : 'Assign';
  return (
    <form noValidate onSubmit={submit}>
      <DialogTitle id={titleId}>
        {action} {request.number}
      </DialogTitle>
      <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
        <DialogContentText>
          {current
            ? `It is assigned to ${current.name}. Choose who takes it over.`
            : 'Choose the technician who will repair it.'}
        </DialogContentText>
        <FormField label="Technician" required error={error}>
          {(input) => (
            <UserPicker
              input={input}
              value={technicianId}
              onChange={(id) => {
                setTechnicianId(id);
                setError(undefined);
              }}
              placeholder="Search technicians by name"
              roles={technicianOnly}
              excludeId={current?.id}
              autoFocus
            />
          )}
        </FormField>
        {saveError !== undefined && (
          <SaveErrorAlert
            error={saveError}
            failure="Couldn't assign the request."
            conflictMessage="This request was changed by someone else. Reload to see their changes, then decide again."
            onReload={onReload}
          />
        )}
      </DialogContent>
      <DialogActions>
        <Button variant="outlined" color="secondary" onClick={onClose} disabled={saving}>
          Cancel
        </Button>
        <Button type="submit" variant="contained" loading={saving}>
          {action}
        </Button>
      </DialogActions>
    </form>
  );
}
