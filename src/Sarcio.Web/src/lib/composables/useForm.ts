import { useEventListener } from '@vueuse/core';
import { computed, onScopeDispose, ref, shallowRef } from 'vue';
import type { Ref } from 'vue';
import { useRouter } from 'vue-router';
import { ApiError } from '../api';
import type { FieldErrors } from '../api';

interface UseFormOptions<V, R> {
  initialValues: V;
  /** The browser-side rules: an error list per field, empty when the values can be sent. */
  validate: (values: V) => FieldErrors;
  /** Sends the values to the API and returns what it saved. Throws an ApiError when refused. */
  onSubmit: (values: V) => Promise<R>;
  onSaved: (saved: R) => void;
  /** Leaves the form; called straight away, or once the user agrees to discard their changes. */
  onCancel?: () => void;
  /**
   * Whether to ask before unsaved changes are lost (default true). Off for forms with nothing worth
   * keeping, such as signing in.
   */
  askBeforeLeaving?: boolean;
}

/**
 * The state of a form that saves to the API: its values, the errors under each field, the save in
 * progress and any other save error. Unless told not to, it asks before leaving with unsaved changes, however the user
 * leaves: Cancel, the drawer's close button, Esc, a click outside, the browser's Back button, a link
 * in the app, or leaving the app altogether (Back past a direct link, refresh, closing the tab).
 */
export function useForm<V extends object, R>({
  initialValues,
  validate,
  onSubmit,
  onSaved,
  onCancel = () => {},
  askBeforeLeaving = true,
}: UseFormOptions<V, R>) {
  const router = useRouter();
  const values = ref({ ...initialValues }) as Ref<V>;
  const errors = ref<FieldErrors>({});
  const saving = ref(false);
  const saveError = shallowRef<unknown>();
  const confirmingCancel = ref(false);
  // A move within the app waiting for the user to keep editing (false) or discard (true).
  const pendingMove = shallowRef<(proceed: boolean) => void>();

  const isDirty = computed(() =>
    (Object.keys(initialValues) as (keyof V)[]).some((field) => values.value[field] !== initialValues[field]),
  );
  // Set once the form may be left without asking: after saving, or once the user chose to discard.
  let leaving = false;
  const mayLeave = () => !askBeforeLeaving || leaving || !isDirty.value;

  // Moves within the app wait for the answer; this covers links, Back and closing a drawer by URL.
  const removeGuard = router.beforeEach(() =>
    mayLeave() ? true : new Promise<boolean>((resolve) => (pendingMove.value = resolve)),
  );
  onScopeDispose(removeGuard);
  // Leaving the page is caught by the browser's own "Leave site?" question, shown when beforeunload is cancelled.
  useEventListener('beforeunload', (event: BeforeUnloadEvent) => {
    if (!mayLeave()) event.preventDefault();
  });

  const answerMove = (proceed: boolean) => {
    pendingMove.value?.(proceed);
    pendingMove.value = undefined;
  };

  return {
    values,
    /** Changes a field, and stops showing its old error since it is being fixed. */
    change: <K extends keyof V>(field: K, value: V[K]) => {
      values.value = { ...values.value, [field]: value };
      errors.value = { ...errors.value, [field as string]: undefined };
    },
    /** The first error to show under a field, if any. */
    errorFor: (field: keyof V & string) => errors.value[field]?.[0],
    submit: async (event?: Event) => {
      event?.preventDefault();
      saveError.value = undefined;

      const problems = validate(values.value);
      if (Object.keys(problems).length > 0) {
        errors.value = problems;
        return;
      }

      saving.value = true;
      let saved: R;
      try {
        saved = await onSubmit(values.value);
      } catch (error) {
        if (error instanceof ApiError && Object.keys(error.fieldErrors).length > 0) errors.value = error.fieldErrors;
        else saveError.value = error;
        saving.value = false;
        return;
      }
      leaving = true;
      onSaved(saved);
    },
    saving,
    /** Why the last save failed, when it wasn't a field error; show it with SaveErrorAlert. */
    saveError,
    isDirty,
    /** Leaves the form, asking first when there are unsaved changes. */
    cancel: () => (mayLeave() ? onCancel() : (confirmingCancel.value = true)),
    /** For DiscardChangesDialog. */
    discardDialog: {
      open: computed(() => confirmingCancel.value || pendingMove.value !== undefined),
      keepEditing: () => {
        confirmingCancel.value = false;
        answerMove(false);
      },
      discard: () => {
        leaving = true;
        const wasMoving = pendingMove.value !== undefined;
        confirmingCancel.value = false;
        answerMove(true);
        if (!wasMoving) onCancel();
      },
    },
  };
}

/** Asks before unsaved changes are lost; give it to FormActions. */
export type DiscardDialog = ReturnType<typeof useForm>['discardDialog'];
