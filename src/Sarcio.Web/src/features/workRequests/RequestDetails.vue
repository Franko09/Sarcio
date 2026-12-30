<script setup lang="ts">
import { useCurrentUser } from '../accounts/useCurrentUser';
import { computed, ref } from 'vue';
import AppChip from '../../components/controls/AppChip.vue';
import DetailItem from '../../components/drawers/DetailItem.vue';
import DetailList from '../../components/drawers/DetailList.vue';
import DetailsSkeleton from '../../components/drawers/DetailsSkeleton.vue';
import DetailText from '../../components/drawers/DetailText.vue';
import DrawerHeader from '../../components/drawers/DrawerHeader.vue';
import FormDialog from '../../components/dialogs/FormDialog.vue';
import LoadErrorAlert from '../../components/alerts/LoadErrorAlert.vue';
import TextLink from '../../components/controls/TextLink.vue';
import { isNotFound } from '../../lib/api';
import { formatFullDateTime } from '../../lib/dates';
import { drawerPath } from '../../lib/composables/useDrawerUrl';
import { assetLabel } from '../assets/assetAppearance';
import { updateRequest } from './api';
import AssigneeText from './AssigneeText.vue';
import AssignRequestForm from './AssignRequestForm.vue';
import CancelRequestForm from './CancelRequestForm.vue';
import RequestForm from './RequestForm.vue';
import { overdueAppearance, priorityAppearance, statusAppearance } from './requestAppearance';
import type { RequestChange, WorkRequest, WorkRequestValues } from './types';
import { useRequest } from './useRequests';
import { valuesOf } from './values';

const props = defineProps<{ number: string }>();

const emit = defineEmits<{
  close: [];
  /** The request was changed and saved. */
  changed: [request: WorkRequest, change: RequestChange];
}>();

const { state, retry, reload, setData } = useRequest(() => props.number);
const { can } = useCurrentUser();
const editing = ref(false);
const assigning = ref(false);
const cancelling = ref(false);
const request = computed(() => (state.value.status === 'loaded' ? state.value.data : undefined));
// What the request's state allows, and the signed-in user's role too.
const mayEdit = computed(() => !!request.value?.isEditable && can('EditRequests'));
const mayAssign = computed(() => !!request.value?.canAssign && can('AssignRequests'));
const mayCancel = computed(() => !!request.value?.canCancel && can('CancelRequests'));
const notFound = computed(() => state.value.status === 'failed' && isNotFound(state.value.error));
const heading = computed(() => request.value?.title ?? (notFound.value ? 'Request not found' : 'Request'));

function changed(saved: WorkRequest, change: RequestChange) {
  setData(saved);
  emit('changed', saved, change);
}

function edited(saved: WorkRequest) {
  const before = request.value?.assignedTo?.id;
  editing.value = false;
  changed(saved, saved.assignedTo?.id === before ? 'saved' : 'assigned');
}

function assigned(saved: WorkRequest) {
  assigning.value = false;
  changed(saved, 'assigned');
}

function cancelled(saved: WorkRequest) {
  cancelling.value = false;
  changed(saved, 'cancelled');
}

/** After someone else saved first: close the dialog and show their version. */
function reloadFromDialog() {
  assigning.value = false;
  cancelling.value = false;
  reload();
}
</script>

<!--
  Everything about one request: chips, description and the remaining fields. While it is open it can
  be edited, assigned or cancelled; once cancelled it shows when and why.
-->
<template>
  <!-- Editing ends by itself if a reload shows the request was closed meanwhile. -->
  <template v-if="request && mayEdit && editing">
    <DrawerHeader :overline="number" title="Edit request" @close="$emit('close')" />
    <!-- A reload brings a new version: start again from its values. -->
    <RequestForm
      :key="request.version"
      :initial-values="valuesOf(request)"
      mode="edit"
      submit-label="Save changes"
      :on-submit="(values: WorkRequestValues) => updateRequest(number, values, request!.version)"
      @saved="edited"
      @cancel="editing = false"
      @reload="reload"
    />
  </template>

  <template v-else>
    <DrawerHeader :overline="number" :title="heading" :loading="state.status === 'loading'" @close="$emit('close')">
      <template v-if="mayEdit" #actions>
        <UButton color="neutral" variant="outline" icon="i-lucide-pencil" @click="editing = true">Edit</UButton>
      </template>
    </DrawerHeader>

    <DetailsSkeleton v-if="state.status === 'loading'" label="Loading request" />
    <template v-else-if="state.status === 'failed'">
      <UAlert
        v-if="notFound"
        color="info"
        variant="subtle"
        icon="i-lucide-info"
        :description="`There is no work request ${number}. It may have been typed wrong in the link.`"
      />
      <LoadErrorAlert v-else message="Couldn't load this request." :error="state.error" @retry="retry" />
    </template>

    <template v-if="request">
      <div class="flex flex-wrap gap-2">
        <AppChip :appearance="priorityAppearance[request.priority]" />
        <AppChip :appearance="statusAppearance[request.status]" />
        <AppChip v-if="request.isOverdue" :appearance="overdueAppearance" />
      </div>

      <UAlert
        v-if="request.cancelledAt"
        color="info"
        variant="subtle"
        icon="i-lucide-ban"
        :title="`Cancelled ${formatFullDateTime(new Date(request.cancelledAt))}`"
        :description="request.cancellationReason ?? undefined"
        :ui="{ description: 'whitespace-pre-line' }"
      />

      <DetailText heading="Description" :text="request.description" empty-text="No description given." />

      <USeparator />

      <DetailList>
        <DetailItem label="Asset">
          <TextLink :to="drawerPath('/equipment', request.asset.assetTag)">{{ assetLabel(request.asset) }}</TextLink>
        </DetailItem>
        <DetailItem label="Reported by">
          <TextLink :to="drawerPath('/users', request.reportedBy.id)">{{ request.reportedBy.name }}</TextLink>
        </DetailItem>
        <DetailItem label="Assigned to">
          <TextLink v-if="request.assignedTo" :to="drawerPath('/users', request.assignedTo.id)">
            {{ request.assignedTo.name }}
          </TextLink>
          <AssigneeText v-else :name="null" />
        </DetailItem>
        <DetailItem label="Reported" :value="formatFullDateTime(new Date(request.reportedAt))" />
        <DetailItem label="Due">
          <span :class="{ 'font-semibold text-error': request.isOverdue }">
            {{ formatFullDateTime(new Date(request.dueAt)) }}
          </span>
        </DetailItem>
      </DetailList>

      <div v-if="mayAssign || mayCancel" class="mt-auto flex flex-wrap justify-end gap-2 pt-2">
        <UButton v-if="mayAssign" color="neutral" variant="outline" icon="i-lucide-user-cog" @click="assigning = true">
          {{ request.assignedTo ? 'Reassign' : 'Assign' }}
        </UButton>
        <UButton v-if="mayCancel" color="error" variant="outline" icon="i-lucide-ban" @click="cancelling = true">
          Cancel request
        </UButton>
      </div>

      <FormDialog
        v-if="mayAssign"
        :open="assigning"
        :title="`${request.assignedTo ? 'Reassign' : 'Assign'} ${request.number}`"
        :description="
          request.assignedTo
            ? `It is assigned to ${request.assignedTo.name}. Choose who takes it over.`
            : 'Choose the technician who will repair it.'
        "
        @close="assigning = false"
      >
        <template #default="{ saving, setSaving }">
          <AssignRequestForm
            :request="request"
            :saving="saving"
            :set-saving="setSaving"
            @close="assigning = false"
            @assigned="assigned"
            @reload="reloadFromDialog"
          />
        </template>
      </FormDialog>

      <FormDialog
        v-if="mayCancel"
        :open="cancelling"
        :title="`Cancel ${request.number}?`"
        description="Cancel it when no repair is needed. It stays in the history as Cancelled, with your reason, and can't be reopened."
        @close="cancelling = false"
      >
        <template #default="{ saving, setSaving }">
          <CancelRequestForm
            :request="request"
            :saving="saving"
            :set-saving="setSaving"
            @close="cancelling = false"
            @cancelled="cancelled"
            @reload="reloadFromDialog"
          />
        </template>
      </FormDialog>
    </template>
  </template>
</template>
