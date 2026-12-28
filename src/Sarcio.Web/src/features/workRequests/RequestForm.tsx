import Chip from '@mui/material/Chip';
import MenuItem from '@mui/material/MenuItem';
import OutlinedInput from '@mui/material/OutlinedInput';
import Select from '@mui/material/Select';
import Stack from '@mui/material/Stack';
import FormActions from '../../components/FormActions';
import FormField from '../../components/FormField';
import SaveErrorAlert from '../../components/SaveErrorAlert';
import { useForm } from '../../lib/useForm';
import { priorityAppearance } from './requestAppearance';
import { requestLimits, validateDetails, validateRequest } from './rules';
import { prioritiesByUrgency } from './types';
import type { WorkRequestValues, Priority, WorkRequest } from './types';

interface RequestFormProps {
  initialValues: WorkRequestValues;
  /** Shows "Reported by": only when reporting a new request, since it can't be changed later. */
  showReporter: boolean;
  submitLabel: string;
  /** Sends the values to the API and returns the saved request. Throws an ApiError when refused. */
  onSubmit: (values: WorkRequestValues) => Promise<WorkRequest>;
  onSaved: (request: WorkRequest) => void;
  /** Leaves the form; asks first when there are unsaved changes. */
  onCancel: () => void;
  /** Loads the latest version after someone else saved first. Offered on that error only. */
  onReload?: () => void;
}

/**
 * The form to report a request or correct one. Checks the rules before sending, shows the API's
 * errors under each field, and asks before leaving with unsaved changes (see useForm).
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
  const { values, change, errorFor, submit, saving, saveError, cancel, discardDialog } = useForm({
    initialValues,
    validate: showReporter ? validateRequest : validateDetails,
    onSubmit,
    onSaved,
    onCancel,
  });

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
        <SaveErrorAlert
          error={saveError}
          failure="Couldn't save the request."
          conflictMessage="This request was changed by someone else. Reload to see their changes, then edit again."
          onReload={onReload}
        />
      )}

      <FormActions submitLabel={submitLabel} saving={saving} onCancel={cancel} discardDialog={discardDialog} />
    </Stack>
  );
}
