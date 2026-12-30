<script setup lang="ts">
import { computed, ref } from 'vue';
import AppChip from '../../components/controls/AppChip.vue';
import DetailItem from '../../components/drawers/DetailItem.vue';
import DetailList from '../../components/drawers/DetailList.vue';
import DetailsSkeleton from '../../components/drawers/DetailsSkeleton.vue';
import DrawerActions from '../../components/drawers/DrawerActions.vue';
import type { ActionCopy } from '../../components/drawers/DrawerActions.vue';
import DrawerHeader from '../../components/drawers/DrawerHeader.vue';
import LoadErrorAlert from '../../components/alerts/LoadErrorAlert.vue';
import { isNotFound } from '../../lib/api';
import { formatDate, formatFullDateTime } from '../../lib/dates';
import { requestsAssignedToUrl, requestsReportedByUrl } from '../workRequests/filterParams';
import RequestCountsText from '../workRequests/RequestCountsText.vue';
import { userActions } from './actions';
import type { UserAction, UserChange } from './actions';
import { deactivateUser, deleteUser, reactivateUser, updateUser } from './api';
import type { User, UserValues } from './types';
import { roleAppearance, userStatusAppearance } from './userAppearance';
import UserForm from './UserForm.vue';
import { useUser } from './useUsers';
import { valuesOf } from './values';

const props = defineProps<{
  id: string;
  /** Teams already recorded, suggested when editing. */
  teams: readonly string[];
}>();

const emit = defineEmits<{
  close: [];
  /** The user was edited, deactivated or reactivated, and saved. */
  changed: [user: User, change: UserChange];
  deleted: [user: User];
}>();

/** The buttons and confirmations of the drawer's actions. */
const actionCopy: Record<UserAction, ActionCopy> = {
  deactivate: {
    label: 'Deactivate',
    icon: 'i-lucide-user-x',
    explanation:
      "They stay in the list as Deactivated, and on the requests they're named on, but can't be chosen for new ones. You can reactivate them later.",
    failure: "Couldn't deactivate the user.",
  },
  reactivate: {
    label: 'Reactivate',
    icon: 'i-lucide-user-check',
    explanation: 'They become active again, so new requests can choose them.',
    failure: "Couldn't reactivate the user.",
  },
  delete: {
    label: 'Delete',
    icon: 'i-lucide-trash-2',
    explanation: "No request names them, so they can be deleted for good. This can't be undone.",
    failure: "Couldn't delete the user.",
    destructive: true,
  },
};

const { state, retry, reload, setData } = useUser(() => props.id);
const editing = ref(false);
const user = computed(() => (state.value.status === 'loaded' ? state.value.data : undefined));
const notFound = computed(() => state.value.status === 'failed' && isNotFound(state.value.error));
const heading = computed(() => user.value?.name ?? (notFound.value ? 'User not found' : 'User'));

const deactivatedAt = computed(() => (user.value?.deactivatedAt ? new Date(user.value.deactivatedAt) : undefined));
const statusChip = computed(() => {
  if (!user.value) return undefined;
  const status = userStatusAppearance[user.value.status];
  return deactivatedAt.value ? { ...status, label: `${status.label} ${formatDate(deactivatedAt.value)}` } : status;
});

function saved(updated: User) {
  editing.value = false;
  setData(updated);
  emit('changed', updated, 'saved');
}

async function runAction(action: UserAction) {
  const current = user.value!;
  if (action === 'delete') {
    await deleteUser(current.id, current.version);
    emit('deleted', current);
    return;
  }
  const change = action === 'deactivate' ? deactivateUser : reactivateUser;
  const updated = await change(current.id, current.version);
  setData(updated);
  emit('changed', updated, action === 'deactivate' ? 'deactivated' : 'reactivated');
}
</script>

<!--
  Everything about one user: role, status and how to reach them. Their details can be corrected; they
  can be deactivated or reactivated, and deleted while no request names them.
-->
<template>
  <template v-if="user && editing">
    <DrawerHeader :overline="user.name" title="Edit user" @close="$emit('close')" />
    <!-- A reload brings a new version: start again from its values. -->
    <UserForm
      :key="user.version"
      :initial-values="valuesOf(user)"
      submit-label="Save changes"
      :teams="teams"
      :on-submit="(values: UserValues) => updateUser(user!.id, values, user!.version)"
      @saved="saved"
      @cancel="editing = false"
      @reload="reload"
    />
  </template>

  <template v-else>
    <DrawerHeader overline="User" :title="heading" :loading="state.status === 'loading'" @close="$emit('close')">
      <template v-if="user" #actions>
        <UButton color="neutral" variant="outline" icon="i-lucide-pencil" @click="editing = true">Edit</UButton>
      </template>
    </DrawerHeader>

    <DetailsSkeleton v-if="state.status === 'loading'" label="Loading user" />
    <template v-else-if="state.status === 'failed'">
      <UAlert
        v-if="notFound"
        color="info"
        variant="subtle"
        icon="i-lucide-info"
        description="There is no such user. They may have been deleted, or the link was typed wrong."
      />
      <LoadErrorAlert v-else message="Couldn't load this user." :error="state.error" @retry="retry" />
    </template>

    <template v-if="user && statusChip">
      <div class="flex flex-wrap gap-2">
        <AppChip :appearance="roleAppearance[user.role]" />
        <AppChip :appearance="statusChip" />
      </div>

      <DetailList>
        <DetailItem label="Email">
          <ULink v-if="user.email" :href="`mailto:${user.email}`" class="underline underline-offset-4">{{
            user.email
          }}</ULink>
          <span v-else class="text-muted">Not recorded</span>
        </DetailItem>
        <DetailItem label="Phone" :value="user.phone" />
        <DetailItem label="Team" :value="user.team" />
        <DetailItem label="Reported">
          <RequestCountsText :counts="user.reported" :list-url="requestsReportedByUrl(user.id)" />
        </DetailItem>
        <!-- Only for technicians, and anyone who still has requests from when they were one. -->
        <DetailItem v-if="user.role === 'Technician' || user.assigned.total > 0" label="Assigned">
          <RequestCountsText :counts="user.assigned" :list-url="requestsAssignedToUrl(user.id)" />
        </DetailItem>
        <DetailItem v-if="deactivatedAt" label="Deactivated" :value="formatFullDateTime(deactivatedAt)" />
      </DetailList>

      <DrawerActions
        :actions="userActions(user)"
        :copy="actionCopy"
        :subject="user.name"
        conflict-message="This user was changed by someone else. Reload to see their changes, then decide again."
        :on-confirm="runAction"
        @reload="reload"
      />
    </template>
  </template>
</template>
