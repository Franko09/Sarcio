import type { ChangeEvent } from 'react';
import Box from '@mui/material/Box';
import Chip from '@mui/material/Chip';
import MenuItem from '@mui/material/MenuItem';
import OutlinedInput from '@mui/material/OutlinedInput';
import Select from '@mui/material/Select';
import Stack from '@mui/material/Stack';
import FormActions from '../../components/FormActions';
import FormField from '../../components/FormField';
import SaveErrorAlert from '../../components/SaveErrorAlert';
import SuggestingInput from '../../components/SuggestingInput';
import { useForm } from '../../lib/useForm';
import { userLimits, validateUser } from './rules';
import { userRoles } from './types';
import type { User, UserRole, UserValues } from './types';
import { roleAppearance } from './userAppearance';

interface UserFormProps {
  initialValues: UserValues;
  submitLabel: string;
  /** Teams already recorded, offered as suggestions so the same team is spelled the same way. */
  teams: readonly string[];
  /** Sends the values to the API and returns the saved user. Throws an ApiError when refused. */
  onSubmit: (values: UserValues) => Promise<User>;
  onSaved: (user: User) => void;
  /** Leaves the form; asks first when there are unsaved changes. */
  onCancel: () => void;
  /** Loads the latest version after someone else saved first. Offered on that error only. */
  onReload?: () => void;
}

/**
 * The form to add a user or correct one. Checks the rules before sending, shows the API's errors under
 * each field, and asks before leaving with unsaved changes (see useForm).
 */
export default function UserForm({ initialValues, submitLabel, teams, onSubmit, onSaved, onCancel, onReload }: UserFormProps) {
  const { values, change, errorFor, submit, saving, saveError, cancel, discardDialog } = useForm({
    initialValues,
    validate: validateUser,
    onSubmit,
    onSaved,
    onCancel,
  });

  const text = (field: 'name' | 'email' | 'phone', maxLength: number, placeholder: string) => ({
    placeholder,
    value: values[field],
    onChange: (event: ChangeEvent<HTMLInputElement>) => change(field, event.target.value),
    inputProps: { maxLength },
  });

  return (
    <Stack component="form" noValidate onSubmit={submit} sx={{ gap: 2.5, flexGrow: 1 }}>
      <FormField label="Name" required error={errorFor('name')}>
        {(input) => <OutlinedInput {...input} autoFocus {...text('name', userLimits.name, 'e.g. Dana Roy')} />}
      </FormField>

      <FormField
        label="Role"
        required
        error={errorFor('role')}
        helperText="Only technicians can be assigned repairs."
      >
        {({ id, ...describedBy }) => (
          <Select
            id={id}
            inputProps={describedBy}
            displayEmpty
            value={values.role}
            onChange={(event) => change('role', event.target.value as UserRole)}
            renderValue={(role) =>
              role ? (
                <Chip size="small" {...roleAppearance[role]} />
              ) : (
                <Box component="span" sx={{ color: 'text.secondary' }}>
                  Choose a role
                </Box>
              )
            }
          >
            {userRoles.map((role) => (
              <MenuItem key={role} value={role}>
                {roleAppearance[role].label}
              </MenuItem>
            ))}
          </Select>
        )}
      </FormField>

      <FormField label="Email" error={errorFor('email')}>
        {(input) => (
          <OutlinedInput
            {...input}
            type="email"
            autoComplete="off"
            {...text('email', userLimits.email, 'e.g. dana.roy@example.com')}
          />
        )}
      </FormField>

      <Stack direction={{ xs: 'column', sm: 'row' }} sx={{ gap: 2.5 }}>
        <FormField label="Phone" error={errorFor('phone')} helperText="A number or an extension">
          {(input) => <OutlinedInput {...input} type="tel" {...text('phone', userLimits.phone, 'e.g. x214')} />}
        </FormField>

        <FormField label="Team" error={errorFor('team')}>
          {(input) => (
            <SuggestingInput
              {...input}
              value={values.team}
              onChange={(team) => change('team', team)}
              suggestions={teams}
              placeholder="e.g. Day shift"
              maxLength={userLimits.team}
            />
          )}
        </FormField>
      </Stack>

      {saveError !== undefined && (
        <SaveErrorAlert
          error={saveError}
          failure="Couldn't save the user."
          conflictMessage="This user was changed by someone else. Reload to see their changes, then edit again."
          onReload={onReload}
        />
      )}

      <FormActions submitLabel={submitLabel} saving={saving} onCancel={cancel} discardDialog={discardDialog} />
    </Stack>
  );
}
