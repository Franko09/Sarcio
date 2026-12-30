import { describe, expect, it, vi } from 'vitest';
import { ApiError } from '../../../src/lib/api';
import { useDialogForm } from '../../../src/lib/composables/useDialogForm';

/** A reason form, as in the cancel dialog: required, sent as "reason". */
function setUp(onSubmit: (reason: string) => Promise<string> = async (reason) => `saved ${reason}`) {
  const onSaved = vi.fn();
  const setSaving = vi.fn();
  const form = useDialogForm<string, string>({
    initialValue: '',
    field: 'reason',
    validate: (reason) => (reason.trim() ? undefined : 'Reason is required.'),
    onSubmit,
    onSaved,
    setSaving,
  });
  return { form, onSaved, setSaving };
}

describe('useDialogForm', () => {
  it('should show the rule error and send nothing when the value breaks the rule', async () => {
    const onSubmit = vi.fn();
    const { form, setSaving } = setUp(onSubmit);

    await form.submit();

    expect(form.error.value).toBe('Reason is required.');
    expect(onSubmit).not.toHaveBeenCalled();
    expect(setSaving).not.toHaveBeenCalled();
  });

  it('should clear the field error when the value changes', async () => {
    const { form } = setUp();
    await form.submit();

    form.change('Reported twice');

    expect(form.value.value).toBe('Reported twice');
    expect(form.error.value).toBeUndefined();
  });

  it('should send the value and pass on what was saved when the value passes the rule', async () => {
    const { form, onSaved, setSaving } = setUp();
    form.change('Reported twice');

    await form.submit();

    expect(setSaving).toHaveBeenCalledWith(true);
    expect(onSaved).toHaveBeenCalledWith('saved Reported twice');
  });

  it('should put the server error under the field when the API refuses that field', async () => {
    const refused = new ApiError(400, 'Invalid', { fieldErrors: { reason: ['Reason is too long.'] } });
    const { form, onSaved, setSaving } = setUp(() => Promise.reject(refused));
    form.change('x');

    await form.submit();

    expect(form.error.value).toBe('Reason is too long.');
    expect(form.saveError.value).toBeUndefined();
    expect(setSaving).toHaveBeenLastCalledWith(false);
    expect(onSaved).not.toHaveBeenCalled();
  });

  it('should keep any other failure for the alert when the API refuses for another reason', async () => {
    const conflict = new ApiError(409, 'Changed by someone else', { code: 'concurrency' });
    const { form, setSaving } = setUp(() => Promise.reject(conflict));
    form.change('x');

    await form.submit();

    expect(form.saveError.value).toBe(conflict);
    expect(form.error.value).toBeUndefined();
    expect(setSaving).toHaveBeenLastCalledWith(false);
  });

  it('should clear the last failure when submitting again', async () => {
    const onSubmit = vi.fn().mockRejectedValueOnce(new Error('Network down')).mockResolvedValueOnce('ok');
    const { form, onSaved } = setUp(onSubmit);
    form.change('x');
    await form.submit();

    await form.submit();

    expect(form.saveError.value).toBeUndefined();
    expect(onSaved).toHaveBeenCalledWith('ok');
  });
});
