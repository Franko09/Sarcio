<script setup lang="ts">
import { computed, ref } from 'vue';
import LoadErrorAlert from '../../components/alerts/LoadErrorAlert.vue';
import TextLink from '../../components/controls/TextLink.vue';
import DetailItem from '../../components/drawers/DetailItem.vue';
import DetailList from '../../components/drawers/DetailList.vue';
import DetailsSkeleton from '../../components/drawers/DetailsSkeleton.vue';
import DrawerActions from '../../components/drawers/DrawerActions.vue';
import type { ActionCopy } from '../../components/drawers/DrawerActions.vue';
import DrawerHeader from '../../components/drawers/DrawerHeader.vue';
import { isNotFound } from '../../lib/api';
import { useCurrentUser } from '../accounts/useCurrentUser';
import { usersWithRoleUrl } from '../users/filterParams';
import { roleActions } from './actions';
import type { RoleAction } from './actions';
import { deleteRole, updateRole } from './api';
import RoleForm from './RoleForm.vue';
import { isWithin, permissionAreas } from './rules';
import type { Role, RoleValues } from './types';
import { usePermissionCatalogue, useRole } from './useRoles';
import { valuesOf } from './values';

const props = defineProps<{ id: string }>();

const emit = defineEmits<{
  close: [];
  /** The role was edited and saved. */
  changed: [role: Role];
  deleted: [role: Role];
}>();

const actionCopy: Record<RoleAction, ActionCopy> = {
  delete: {
    label: 'Delete',
    icon: 'i-lucide-trash-2',
    explanation: "Nobody has this role, so it can be deleted for good. This can't be undone.",
    failure: "Couldn't delete the role.",
    destructive: true,
  },
};

const { state, retry, reload, setData } = useRole(() => props.id);
const { state: catalogue } = usePermissionCatalogue();
const { can, permissions: held } = useCurrentUser();
const editing = ref(false);
const role = computed(() => (state.value.status === 'loaded' ? state.value.data : undefined));
const notFound = computed(() => state.value.status === 'failed' && isNotFound(state.value.error));
const heading = computed(() => role.value?.name ?? (notFound.value ? 'Role not found' : 'Role'));
// Changing roles needs that permission, and nobody changes a role with permissions they don't have themselves.
const canChange = computed(
  () => role.value !== undefined && can('ManageRoles') && isWithin(role.value.permissions, held.value),
);
const areas = computed(() =>
  catalogue.value.status === 'loaded' && role.value
    ? permissionAreas(catalogue.value.data.filter((info) => role.value!.permissions.includes(info.permission)))
    : [],
);

function saved(updated: Role) {
  editing.value = false;
  setData(updated);
  emit('changed', updated);
}

async function runAction() {
  const current = role.value!;
  await deleteRole(current.id, current.version);
  emit('deleted', current);
}
</script>

<!-- Everything about one role: who has it and what it allows. It can be edited, and deleted while nobody has it. -->
<template>
  <template v-if="role && editing">
    <DrawerHeader :overline="role.name" title="Edit role" @close="$emit('close')" />
    <!-- A reload brings a new version: start again from its values. -->
    <RoleForm
      :key="role.version"
      :initial-values="valuesOf(role)"
      submit-label="Save changes"
      :is-administrator="role.isAdministrator"
      :on-submit="(values: RoleValues) => updateRole(role!.id, values, role!.version)"
      @saved="saved"
      @cancel="editing = false"
      @reload="reload"
    />
  </template>

  <template v-else>
    <DrawerHeader overline="Role" :title="heading" :loading="state.status === 'loading'" @close="$emit('close')">
      <template v-if="role && canChange" #actions>
        <UButton color="neutral" variant="outline" icon="i-lucide-pencil" @click="editing = true">Edit</UButton>
      </template>
    </DrawerHeader>

    <DetailsSkeleton v-if="state.status === 'loading'" label="Loading role" />
    <template v-else-if="state.status === 'failed'">
      <UAlert
        v-if="notFound"
        color="info"
        variant="subtle"
        icon="i-lucide-info"
        description="There is no such role. It may have been deleted, or the link was typed wrong."
      />
      <LoadErrorAlert v-else message="Couldn't load this role." :error="state.error" @retry="retry" />
    </template>

    <template v-if="role">
      <DetailList>
        <DetailItem label="Description" :value="role.description" />
        <DetailItem label="Users">
          <TextLink v-if="role.userCount > 0" :to="usersWithRoleUrl(role.name)">
            {{ role.userCount === 1 ? '1 user' : `${role.userCount} users` }}
          </TextLink>
          <span v-else class="text-muted">Nobody has this role</span>
        </DetailItem>
      </DetailList>

      <section aria-labelledby="role-permissions" class="flex flex-col gap-3">
        <h3 id="role-permissions" class="text-sm font-semibold text-highlighted">What it allows</h3>
        <p v-if="role.isAdministrator" class="text-sm text-muted">
          Everything, always: the administrator role keeps every permission, so someone can always manage the rest.
        </p>
        <p v-else-if="role.permissions.length === 0" class="text-sm text-muted">Nothing yet.</p>
        <USkeleton v-else-if="catalogue.status === 'loading'" class="h-32 w-full" />
        <div v-for="group in areas" v-else :key="group.area">
          <p class="text-xs font-medium tracking-wide text-muted uppercase">{{ group.area }}</p>
          <ul class="mt-1 flex flex-col gap-1">
            <li v-for="info in group.permissions" :key="info.permission" class="flex items-center gap-2 text-sm">
              <UIcon name="i-lucide-check" class="size-4 shrink-0 text-primary" aria-hidden="true" />
              {{ info.label }}
            </li>
          </ul>
        </div>
        <p v-if="can('ManageRoles') && !canChange" class="text-sm text-muted">
          It has permissions you don't have, so you can't change it.
        </p>
      </section>

      <DrawerActions
        v-if="canChange"
        :actions="roleActions(role)"
        :copy="actionCopy"
        :subject="role.name"
        conflict-message="This role was changed by someone else. Reload to see their changes, then decide again."
        :on-confirm="runAction"
        @reload="reload"
      />
    </template>
  </template>
</template>
