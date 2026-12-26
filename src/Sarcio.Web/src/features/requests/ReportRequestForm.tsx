import { useState } from 'react';
import type { FormEvent } from 'react';
import Alert from '@mui/material/Alert';
import Button from '@mui/material/Button';
import Chip from '@mui/material/Chip';
import MenuItem from '@mui/material/MenuItem';
import OutlinedInput from '@mui/material/OutlinedInput';
import Select from '@mui/material/Select';
import Stack from '@mui/material/Stack';
import DrawerHeader from '../../components/DrawerHeader';
import FormField from '../../components/FormField';
import { ApiError } from '../../lib/api';
import type { FieldErrors } from '../../lib/api';
import { reportRequest } from './api';
import { priorityAppearance } from './requestAppearance';
import { requestLimits, validateNewRequest } from './rules';
import { prioritiesByUrgency } from './types';
import type { NewWorkRequest, Priority, WorkRequest } from './types';

const emptyRequest: NewWorkRequest = {
  title: '',
  machine: '',
  priority: 'Normal',
  description: '',
  reportedBy: '',
};

interface ReportRequestFormProps {
  titleId: string;
  onClose: () => void;
  /** Called with the saved request once the API has created it. */
  onReported: (request: WorkRequest) => void;
}

/** The form to report a broken machine. Checks the rules before sending, and shows the API's errors per field. */
export default function ReportRequestForm({ titleId, onClose, onReported }: ReportRequestFormProps) {
  const [values, setValues] = useState(emptyRequest);
  const [errors, setErrors] = useState<FieldErrors>({});
  const [saving, setSaving] = useState(false);
  const [saveError, setSaveError] = useState<string>();

  const change = <K extends keyof NewWorkRequest>(field: K, value: NewWorkRequest[K]) => {
    setValues((current) => ({ ...current, [field]: value }));
    // The field is being fixed, so stop showing its old error.
    setErrors((current) => ({ ...current, [field]: undefined }));
  };
  const errorFor = (field: keyof NewWorkRequest) => errors[field]?.[0];

  const submit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSaveError(undefined);

    const problems = validateNewRequest(values);
    if (Object.keys(problems).length > 0) {
      setErrors(problems);
      return;
    }

    setSaving(true);
    try {
      onReported(await reportRequest(values));
    } catch (error) {
      if (error instanceof ApiError && Object.keys(error.fieldErrors).length > 0) {
        setErrors(error.fieldErrors);
      } else {
        setSaveError(error instanceof Error ? error.message : 'Unknown error.');
      }
      setSaving(false);
    }
  };

  return (
    <>
      <DrawerHeader overline="New request" title="Report a broken machine" titleId={titleId} onClose={onClose} />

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

        {saveError && <Alert severity="error">Couldn't report the request. {saveError}</Alert>}

        <Stack direction="row" sx={{ gap: 1, justifyContent: 'flex-end', mt: 'auto', pt: 1 }}>
          <Button variant="outlined" color="secondary" onClick={onClose} disabled={saving}>
            Cancel
          </Button>
          <Button type="submit" variant="contained" loading={saving}>
            Report request
          </Button>
        </Stack>
      </Stack>
    </>
  );
}
