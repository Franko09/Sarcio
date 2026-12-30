import { ref, shallowRef } from 'vue';
import type { Ref } from 'vue';
import { ApiError } from '../api';

interface UseDialogFormOptions<V, R> {
  /** The field's starting value, e.g. '' for a reason not typed yet. */
  initialValue: V;
  /** The API's name for the field, so a server error about it shows under it, e.g. "reason". */
  field: string;
  /** Returns the message when the value breaks a rule, e.g. "Reason is required."; nothing sends then. */
  validate: (value: V) => string | undefined;
  /** Sends the value and returns what the API saved. Throws an ApiError when refused. */
  onSubmit: (value: V) => Promise<R>;
  onSaved: (saved: R) => void;
  /** From FormDialog: says when the dialog is saving, so it can't be closed meanwhile. */
  setSaving: (saving: boolean) => void;
}

/**
 * A small form with one field in a FormDialog, such as a cancel reason or a technician: checks the value,
 * saves it, and puts a server error about the field under it and any other failure in a SaveErrorAlert.
 */
export function useDialogForm<V, R>({
  initialValue,
  field,
  validate,
  onSubmit,
  onSaved,
  setSaving,
}: UseDialogFormOptions<V, R>) {
  const value = ref(initialValue) as Ref<V>;
  /** The message under the field. */
  const error = ref<string>();
  /** Any other failure, for SaveErrorAlert. */
  const saveError = shallowRef<unknown>();

  return {
    value,
    error,
    saveError,
    change: (next: V) => {
      value.value = next;
      error.value = undefined;
    },
    submit: async (event?: Event) => {
      event?.preventDefault();
      saveError.value = undefined;
      const problem = validate(value.value);
      if (problem) {
        error.value = problem;
        return;
      }
      setSaving(true);
      let saved: R;
      try {
        saved = await onSubmit(value.value);
      } catch (failure) {
        const fieldError = failure instanceof ApiError ? failure.fieldErrors[field]?.[0] : undefined;
        if (fieldError) error.value = fieldError;
        else saveError.value = failure;
        setSaving(false);
        return;
      }
      onSaved(saved);
    },
  };
}
