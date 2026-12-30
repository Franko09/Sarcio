import { afterEach, describe, expect, it, vi } from 'vitest';
import { createApp, effectScope } from 'vue';
import { createMemoryHistory, createRouter } from 'vue-router';
import { ApiError } from '../../../src/lib/api';
import { useForm } from '../../../src/lib/composables/useForm';

interface Values {
  title: string;
}

// Each test's form is stopped afterwards, so its guards don't reach into the next test.
const scopes: ReturnType<typeof effectScope>[] = [];
afterEach(() => scopes.splice(0).forEach((scope) => scope.stop()));

/** A form inside a running app with a router, starting at /requests/new. */
async function setUp(
  onSubmit: (values: Values) => Promise<string> = async (values) => values.title,
  { askBeforeLeaving }: { askBeforeLeaving?: boolean } = {},
) {
  const router = createRouter({
    history: createMemoryHistory(),
    routes: [{ path: '/:any(.*)*', component: { render: () => null } }],
  });
  await router.push('/requests/new');
  const app = createApp({}).use(router);
  const onSaved = vi.fn();
  const onCancel = vi.fn();
  const scope = effectScope();
  scopes.push(scope);
  const form = app.runWithContext(() =>
    scope.run(() =>
      useForm<Values, string>({
        initialValues: { title: '' },
        validate: (values) => (values.title.trim() ? {} : { title: ['Title is required.'] }),
        onSubmit,
        onSaved,
        onCancel,
        askBeforeLeaving,
      }),
    ),
  )!;
  return { router, form, onSaved, onCancel, scope };
}

describe('useForm', () => {
  it('should show the rule errors and send nothing when the values break a rule', async () => {
    const onSubmit = vi.fn();
    const { form } = await setUp(onSubmit);

    await form.submit();

    expect(form.errorFor('title')).toBe('Title is required.');
    expect(onSubmit).not.toHaveBeenCalled();
  });

  it('should stop showing a field error when the field changes', async () => {
    const { form } = await setUp();
    await form.submit();

    form.change('title', 'Leak');

    expect(form.errorFor('title')).toBeUndefined();
  });

  it('should show the server field errors under the fields when the API refuses them', async () => {
    const { form, onSaved } = await setUp(async () => {
      throw new ApiError(400, 'Invalid.', { fieldErrors: { title: ['Title is taken.'] } });
    });
    form.change('title', 'Leak');

    await form.submit();

    expect(form.errorFor('title')).toBe('Title is taken.');
    expect(form.saveError.value).toBeUndefined();
    expect(form.saving.value).toBe(false);
    expect(onSaved).not.toHaveBeenCalled();
  });

  it('should keep any other failure for the alert when the save fails', async () => {
    const failure = new ApiError(409, 'Someone else saved first.', { code: 'concurrency' });
    const { form } = await setUp(async () => {
      throw failure;
    });
    form.change('title', 'Leak');

    await form.submit();

    expect(form.saveError.value).toBe(failure);
  });

  it('should hand over what was saved and leave without asking when the save succeeds', async () => {
    const { form, router, onSaved } = await setUp();
    form.change('title', 'Leak');

    await form.submit();
    await router.push('/requests');

    expect(onSaved).toHaveBeenCalledWith('Leak');
    expect(router.currentRoute.value.path).toBe('/requests');
  });

  it('should leave straight away when cancelling without changes', async () => {
    const { form, onCancel } = await setUp();

    form.cancel();

    expect(onCancel).toHaveBeenCalled();
    expect(form.discardDialog.open.value).toBe(false);
  });

  it('should ask, and leave only on discard, when cancelling with changes', async () => {
    const { form, onCancel } = await setUp();
    form.change('title', 'Leak');

    form.cancel();
    expect(form.discardDialog.open.value).toBe(true);
    form.discardDialog.keepEditing();
    expect(onCancel).not.toHaveBeenCalled();

    form.cancel();
    form.discardDialog.discard();
    expect(onCancel).toHaveBeenCalledOnce();
  });

  it('should hold a move in the app until the answer when there are changes', async () => {
    const { form, router, onCancel } = await setUp();
    form.change('title', 'Leak');

    const kept = router.push('/requests');
    await vi.waitFor(() => expect(form.discardDialog.open.value).toBe(true));
    form.discardDialog.keepEditing();
    await kept;
    expect(router.currentRoute.value.path).toBe('/requests/new');

    const discarded = router.push('/requests');
    await vi.waitFor(() => expect(form.discardDialog.open.value).toBe(true));
    form.discardDialog.discard();
    await discarded;
    expect(router.currentRoute.value.path).toBe('/requests');
    expect(onCancel).not.toHaveBeenCalled();
  });

  it('should leave without asking when it was told not to ask, even with changes', async () => {
    const { form, router, onCancel } = await setUp(undefined, { askBeforeLeaving: false });
    form.change('title', 'Leak');

    await router.push('/requests');
    form.cancel();

    expect(router.currentRoute.value.path).toBe('/requests');
    expect(form.discardDialog.open.value).toBe(false);
    expect(onCancel).toHaveBeenCalledOnce();
  });

  it('should stop guarding moves when the form is gone', async () => {
    const { form, router, scope } = await setUp();
    form.change('title', 'Leak');

    scope.stop();
    await router.push('/requests');

    expect(router.currentRoute.value.path).toBe('/requests');
  });
});
