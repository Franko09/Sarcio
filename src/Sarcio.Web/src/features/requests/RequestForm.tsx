import { useRef, useState } from 'react';
import type { FormEvent } from 'react';
import { useBlocker } from 'react-router';
import Alert from '@mui/material/Alert';
import Button from '@mui/material/Button';
import Chip from '@mui/material/Chip';
import MenuItem from '@mui/material/MenuItem';
import OutlinedInput from '@mui/material/OutlinedInput';
import Select from '@mui/material/Select';
import Stack from '@mui/material/Stack';
import DiscardChangesDialog from '../../components/DiscardChangesDialog';
import FormField from '../../components/FormField';
import { ApiError, isConcurrencyConflict } from '../../lib/api';
import type { FieldErrors } from '../../lib/api';
import { priorityAppearance } from './requestAppearance';
import { requestLimits, validateDetails, validateNewRequest } from './rules';
import { prioritiesByUrgency } from './types';
import type { NewWorkRequest, Priority, WorkRequest } from './types';

interface RequestFormProps {
  initialValues: NewWorkRequest;
  /** Shows "Reported by": only when reporting a new request, since it can't be changed later. */
  showReporter: boolean;
  submitLabel: string;
  /** Sends the values to the API and returns the saved request. Throws an ApiError when refused. */
  onSubmit: (values: NewWorkRequest) => Promise<WorkRequest>;
  onSaved: (request: WorkRequest) => void;
  /** Leaves the form; asks first when there are unsaved changes. */
  onCancel: () => void;
  /** Loads the latest version after someone else saved first. Offered on that error only. */
  onReload?: () => void;
}

type FieldName = keyof NewWorkRequest;

/**
 * The form to report a request or correct one. Checks the rules before sending, shows the API's
 * errors under each field, and asks before leaving with unsaved changes, however the user leaves:
 * Cancel, the close button, Esc, a click outside, or the browser's Back button.
 */
export default function RequestForm({
  initialValues,
  showReporter,
  submitLabel,
  onSubmit,
  onSaved,
  onCancel,
  onReload,
}: RequestFormProps) {
  const [values, setValues] = useState(initialValues);
  const [errors, setErrors] = useState<FieldErrors>({});
  const [saving, setSaving] = useState(false);
  const [saveError, setSaveError] = useState<unknown>();
  const [confirmingCancel, setConfirmingCancel] = useState(false);

  const isDirty = (Object.keys(values) as FieldName[]).some((field) => values[field] !== initialValues[field]);
  // Set once the form may be left without asking: after saving, or once the user chose to discard.
  const leaving = useRef(false);
  const blocker = useBlocker(() => isDirty && !leaving.current);

  const change = <K extends FieldName>(field: K, value: NewWorkRequest[K]) => {
    setValues((current) => ({ ...current, [field]: value }));
    // The field is being fixed, so stop showing its old error.
    setErrors((current) => ({ ...current, [field]: undefined }));
  };
  const errorFor = (field: FieldName) => errors[field]?.[0];

  const submit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSaveError(undefined);

    const problems = showReporter ? validateNewRequest(values) : validateDetails(values);
    if (Object.keys(problems).length > 0) {
      setErrors(problems);
      return;
    }

    setSaving(true);
    let saved: WorkRequest;
    try {
      saved = await onSubmit(values);
    } catch (error) {
      if (error instanceof ApiError && Object.keys(error.fieldErrors).length > 0) setErrors(error.fieldErrors);
      else setSaveError(error);
      setSaving(false);
      return;
    }
    leaving.current = true;
    onSaved(saved);
  };

  const cancel = () => (isDirty ? setConfirmingCancel(true) : onCancel());
  const keepEditing = () => {
    setConfirmingCancel(false);
    blocker.reset?.();
  };
  const discard = () => {
    leaving.current = true;
    setConfirmingCancel(false);
    if (blocker.state === 'blocked') blocker.proceed();
    else onCancel();
  };

  return (
    <Stack component="form" noValidate onSubmit={submit} sx={{ gap: 2.5, flexGrow: 1 }}>
      <FormField label="Title" required error={errorFor('title')}>
        {(input) => (
          <OutlinedInput
            {...input}
            autoFocus
            placeholder="What's wrong, in a few words"
            value={values.title}
            onChange={(event) => change('title', event.target.value)}
            inputProps={{ maxLength: requestLimits.title }}
          />
        )}
      </FormField>

      <FormField label="Machine" required error={errorFor('machine')}>
        {(input) => (
          <OutlinedInput
            {...input}
            placeholder="e.g. CNC Mill 2"
            value={values.machine}
            onChange={(event) => change('machine', event.target.value)}
            inputProps={{ maxLength: requestLimits.machine }}
          />
        )}
      </FormField>

      <FormField label="Priority" error={errorFor('priority')}>
        {({ id, ...describedBy }) => (
          <Select
            id={id}
            inputProps={describedBy}
            value={values.priority}
            onChange={(event) => change('priority', event.target.value as Priority)}
            renderValue={(priority) => <Chip {...priorityAppearance[priority]} />}
          >
            {prioritiesByUrgency.map((priority) => (
              <MenuItem key={priority} value={priority}>
                <Chip {...priorityAppearance[priority]} />
              </MenuItem>
            ))}
          </Select>
        )}
      </FormField>

      <FormField
        label="Description"
        error={errorFor('description')}
        helperText={`${values.description.length} / ${requestLimits.description}`}
      >
        {(input) => (
          <OutlinedInput
            {...input}
            multiline
            minRows={4}
            placeholder="Symptoms, when it started, what you already tried"
            value={values.description}
            onChange={(event) => change('description', event.target.value)}
            inputProps={{ maxLength: requestLimits.description }}
          />
        )}
      </FormField>

      {showReporter && (
        <FormField label="Reported by" required error={errorFor('reportedBy')}>
          {(input) => (
            <OutlinedInput
              {...input}
              placeholder="Your name"
              autoComplete="name"
              value={values.reportedBy}
              onChange={(event) => change('reportedBy', event.target.value)}
              inputProps={{ maxLength: requestLimits.personName }}
            />
          )}
        </FormField>
      )}

      {saveError !== undefined && (
        <SaveErrorAlert error={saveError} onReload={onReload} />
      )}

      <Stack direction="row" sx={{ gap: 1, justifyContent: 'flex-end', mt: 'auto', pt: 1 }}>
        <Button variant="outlined" color="secondary" onClick={cancel} disabled={saving}>
          Cancel
        </Button>
        <Button type="submit" variant="contained" loading={saving}>
          {submitLabel}
        </Button>
      </Stack>

      <DiscardChangesDialog
        open={confirmingCancel || blocker.state === 'blocked'}
        onKeepEditing={keepEditing}
        onDiscard={discard}
      />
    </Stack>
  );
}

function SaveErrorAlert({ error, onReload }: { error: unknown; onReload?: () => void }) {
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
        This request was changed by someone else. Reload to see their changes, then edit again.
      </Alert>
    );
  }

  return (
    <Alert severity="error">
      Couldn't save the request. {error instanceof Error ? error.message : 'Unknown error.'}
    </Alert>
  );
}
