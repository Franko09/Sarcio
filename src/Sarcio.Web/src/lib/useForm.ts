import { useEffect, useRef, useState } from 'react';
import type { FormEvent } from 'react';
import { useBlocker } from 'react-router';
import { ApiError } from './api';
import type { FieldErrors } from './api';

interface UseFormOptions<V, R> {
  initialValues: V;
  /** The browser-side rules: an error list per field, empty when the values can be sent. */
  validate: (values: V) => FieldErrors;
  /** Sends the values to the API and returns what it saved. Throws an ApiError when refused. */
  onSubmit: (values: V) => Promise<R>;
  onSaved: (saved: R) => void;
  /** Leaves the form; called straight away, or once the user agrees to discard their changes. */
  onCancel: () => void;
}

/**
 * The state of a form that saves to the API: its values, the errors under each field, the save in
 * progress and any other save error. It asks before leaving with unsaved changes, however the user
 * leaves: Cancel, the drawer's close button, Esc, a click outside, the browser's Back button, or
 * leaving the app altogether (Back past a direct link, refresh, closing the tab).
 */
export function useForm<V extends object, R>({ initialValues, validate, onSubmit, onSaved, onCancel }: UseFormOptions<V, R>) {
  const [values, setValues] = useState(initialValues);
  const [errors, setErrors] = useState<FieldErrors>({});
  const [saving, setSaving] = useState(false);
  const [saveError, setSaveError] = useState<unknown>();
  const [confirmingCancel, setConfirmingCancel] = useState(false);

  const isDirty = (Object.keys(values) as (keyof V)[]).some((field) => values[field] !== initialValues[field]);
  // Set once the form may be left without asking: after saving, or once the user chose to discard.
  const leaving = useRef(false);
  const blocker = useBlocker(() => isDirty && !leaving.current);

  // The blocker only sees moves within the app. Leaving the page is caught by the browser's own
  // "Leave site?" question, which it shows when beforeunload is cancelled.
  useEffect(() => {
    if (!isDirty) return;
    const warn = (event: BeforeUnloadEvent) => {
      if (!leaving.current) event.preventDefault();
    };
    window.addEventListener('beforeunload', warn);
    return () => window.removeEventListener('beforeunload', warn);
  }, [isDirty]);

  const change = <K extends keyof V>(field: K, value: V[K]) => {
    setValues((current) => ({ ...current, [field]: value }));
    // The field is being fixed, so stop showing its old error.
    setErrors((current) => ({ ...current, [field]: undefined }));
  };

  const submit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSaveError(undefined);

    const problems = validate(values);
    if (Object.keys(problems).length > 0) {
      setErrors(problems);
      return;
    }

    setSaving(true);
    let saved: R;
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

  return {
    values,
    change,
    /** The first error to show under a field, if any. */
    errorFor: (field: keyof V & string) => errors[field]?.[0],
    submit,
    saving,
    /** Why the last save failed, when it wasn't a field error; show it with SaveErrorAlert. */
    saveError,
    /** Leaves the form, asking first when there are unsaved changes. */
    cancel: () => (isDirty ? setConfirmingCancel(true) : onCancel()),
    /** Props for DiscardChangesDialog. */
    discardDialog: {
      open: confirmingCancel || blocker.state === 'blocked',
      onKeepEditing: () => {
        setConfirmingCancel(false);
        blocker.reset?.();
      },
      onDiscard: () => {
        leaving.current = true;
        setConfirmingCancel(false);
        if (blocker.state === 'blocked') blocker.proceed();
        else onCancel();
      },
    },
  };
}
