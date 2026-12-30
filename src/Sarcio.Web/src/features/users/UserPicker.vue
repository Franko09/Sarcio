<script setup lang="ts">
import { computed } from 'vue';
import type { UserRole } from './types';
import { useUsers } from './useUsers';

const props = defineProps<{
  placeholder: string;
  /** Only users with these roles; all roles when left out. */
  roles?: readonly UserRole[];
  /** A user to leave out, e.g. the technician a request already has. */
  excludeId?: string;
  /** A user to keep among the choices even if inactive or of another role, e.g. the technician a request has. */
  keepId?: string;
  /** Hides the clear button, when the choice can change but not be removed. */
  disableClearable?: boolean;
  autofocus?: boolean;
}>();

/** The chosen user's id, or '' for none. */
const value = defineModel<string>({ required: true });

const { state, retry } = useUsers();
const items = computed(() =>
  (state.value.status === 'loaded' ? state.value.data : [])
    .filter(
      (user) =>
        user.id === props.keepId ||
        (user.status === 'Active' && (!props.roles || props.roles.includes(user.role)) && user.id !== props.excludeId),
    )
    // Names aren't unique: tell people with the same name apart by team, then role.
    .map((user) => ({ value: user.id, label: user.name, hint: user.team ?? user.role })),
);
const chosen = computed({
  get: () => value.value || undefined,
  set: (id: string | undefined) => (value.value = id ?? ''),
});
</script>

<!-- Picks an active user, searching by name, optionally of some roles only. Loads the user list itself. -->
<template>
  <USelectMenu
    v-model="chosen"
    :items="items"
    value-key="value"
    :clear="!disableClearable && !!chosen"
    :loading="state.status === 'loading'"
    :placeholder="placeholder"
    :autofocus="autofocus"
    :search-input="{ placeholder: 'Search by name…' }"
    class="w-full"
    @update:open="(open: boolean) => open && state.status === 'failed' && retry()"
  >
    <template #item-trailing="{ item }">
      <span class="text-sm text-muted">{{ item.hint }}</span>
    </template>
    <template #empty>
      {{
        state.status === 'loading'
          ? 'Loading people…'
          : state.status === 'failed'
            ? "Couldn't load the people."
            : 'No one matches.'
      }}
    </template>
  </USelectMenu>
</template>
