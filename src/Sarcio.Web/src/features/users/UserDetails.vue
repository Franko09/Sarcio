<script setup lang="ts">
import { computed, ref } from 'vue';
import CopyLinkDialog from '../../components/dialogs/CopyLinkDialog.vue';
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
import { useCurrentUser } from '../accounts/useCurrentUser';
import RequestCountsText from '../workRequests/RequestCountsText.vue';
import { setupLinkActions, userActions } from './actions';
import type { UserAction, UserChange } from './actions';
import {
  deactivateUser,
  deleteUser,
  giveUserAccess,
  reactivateUser,
  removeUserAccess,
  resetUserMfa,
  updateUser,
} from './api';
import { mfaAppearance } from '../accounts/mfaAppearance';
import type { User, UserValues } from './types';
import { isWithin } from '../roles/rules';
import { useRoles } from '../roles/useRoles';
import { roleAppearanceOf, userAccessAppearance, userStatusAppearance } from './userAppearance';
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
  'give-access': {
    label: 'Give access',
    icon: 'i-lucide-key-round',
    explanation:
      'Sarcio makes a setup link, valid for 48 hours, for them to choose a password and sign in with their email. You send them the link.',
    failure: "Couldn't give access.",
  },
  'new-setup-link': {
    label: 'New setup link',
    icon: 'i-lucide-link',
    explanation:
      'The link sent before stops working, and Sarcio makes a new one, valid for 48 hours, for you to send them.',
    failure: "Couldn't make a new link.",
  },
  'reset-password': {
    label: 'Reset password',
    icon: 'i-lucide-rotate-ccw-key',
    explanation:
      "They're signed out and their password stops working. Sarcio makes a setup link, valid for 48 hours, for them to choose a new one. You send them the link.",
    failure: "Couldn't reset the password.",
  },
  'reset-mfa': {
    label: 'Reset MFA',
    icon: 'i-lucide-shield-off',
    explanation:
      "Their MFA is turned off: their authenticator app's codes, recovery codes and remembered devices stop working. If their role requires MFA, they set it up again at their next sign-in.",
    failure: "Couldn't reset MFA.",
  },
  'remove-access': {
    label: 'Remove access',
    icon: 'i-lucide-lock',
    explanation:
      "They're signed out and can't sign in any more. They stay a user, on their requests. You can give access again later.",
    failure: "Couldn't remove access.",
  },
  deactivate: {
    label: 'Deactivate',
    icon: 'i-lucide-user-x',
    explanation:
      "They stay in the list as Deactivated, and on the requests they're named on, but can't be chosen for new ones, and can't sign in. You can reactivate them later.",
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
const { can, permissions: held } = useCurrentUser();
const { state: roles } = useRoles();
// The setup link just made, to copy and send.
const setupLink = ref<string>();
const editing = ref(false);
const user = computed(() => (state.value.status === 'loaded' ? state.value.data : undefined));
const notFound = computed(() => state.value.status === 'failed' && isNotFound(state.value.error));
// Nobody changes someone whose role has permissions they don't have themselves (see Grants.cs).
const canChange = computed(() => {
  const role = roles.value.status === 'loaded' ? roles.value.data.find((r) => r.id === user.value?.roleId) : undefined;
  return role !== undefined && isWithin(role.permissions, held.value);
});
const canManageUsers = computed(() => canChange.value && can('ManageUsers'));
const canManageAccess = computed(() => canChange.value && can('ManageAccess'));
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

/** The other actions: what each calls, and how the change reads in the message. */
const statusChanges = {
  'remove-access': [removeUserAccess, 'removed from sign-in'],
  deactivate: [deactivateUser, 'deactivated'],
  reactivate: [reactivateUser, 'reactivated'],
} satisfies Partial<Record<UserAction, [typeof deactivateUser, UserChange]>>;

async function runAction(action: UserAction) {
  const current = user.value!;
  if (action === 'delete') {
    await deleteUser(current.id, current.version);
    emit('deleted', current);
    return;
  }
  if (action === 'reset-mfa') {
    const updated = await resetUserMfa(current.id);
    setData(updated);
    emit('changed', updated, 'can set up MFA again');
    return;
  }
  if (setupLinkActions.includes(action)) {
    const given = await giveUserAccess(current.id, current.version);
    setData(given.user);
    setupLink.value = new URL(given.setupPath, window.location.origin).href;
    emit('changed', given.user, 'given access');
    return;
  }
  const [change, done] = statusChanges[action as keyof typeof statusChanges];
  const updated = await change(current.id, current.version);
  setData(updated);
  emit('changed', updated, done);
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
      <template v-if="user && canManageUsers" #actions>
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
        <AppChip :appearance="roleAppearanceOf(user)" />
        <AppChip :appearance="statusChip" />
        <AppChip :appearance="userAccessAppearance[user.access]" />
        <AppChip v-if="user.access === 'Active' || user.hasMfa" :appearance="mfaAppearance(user.hasMfa)" />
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
        <!-- Only for those whose role takes repairs, and anyone who still has requests from when it did. -->
        <DetailItem v-if="user.takesRepairs || user.assigned.total > 0" label="Assigned">
          <RequestCountsText :counts="user.assigned" :list-url="requestsAssignedToUrl(user.id)" />
        </DetailItem>
        <DetailItem v-if="deactivatedAt" label="Deactivated" :value="formatFullDateTime(deactivatedAt)" />
        <DetailItem
          v-if="canManageAccess && user.status === 'Active' && user.access === 'None' && !user.email"
          label="Sign-in"
        >
          <span class="text-muted">Add an email to give them access: it's what they sign in with.</span>
        </DetailItem>
      </DetailList>

      <p
        v-if="roles.status === 'loaded' && !canChange && (can('ManageUsers') || can('ManageAccess'))"
        class="text-sm text-muted"
      >
        Their role has permissions you don't have, so you can't change them.
      </p>
      <DrawerActions
        v-else-if="canChange"
        :actions="userActions(user, { canManageUsers, canManageAccess })"
        :copy="actionCopy"
        :subject="user.name"
        conflict-message="This user was changed by someone else. Reload to see their changes, then decide again."
        :on-confirm="runAction"
        @reload="reload"
      />
      <CopyLinkDialog
        :open="setupLink !== undefined"
        title="Send this setup link"
        :explanation="`Anyone with this link can choose ${user.name}'s password, so send it only to them. It works once, for 48 hours.`"
        :link="setupLink ?? ''"
        @close="setupLink = undefined"
      />
    </template>
  </template>
</template>
