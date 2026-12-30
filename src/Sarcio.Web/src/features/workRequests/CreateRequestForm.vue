<script setup lang="ts">
import DrawerHeader from '../../components/drawers/DrawerHeader.vue';
import { useCurrentUser } from '../accounts/useCurrentUser';
import { createRequest } from './api';
import RequestForm from './RequestForm.vue';
import type { WorkRequest } from './types';
import { emptyRequestValues } from './values';

defineEmits<{ close: []; created: [request: WorkRequest] }>();

// Most people report for themselves; someone reporting for another picks them instead.
const { currentUser } = useCurrentUser();
const initialValues = { ...emptyRequestValues, reportedById: currentUser.value?.id ?? '' };
</script>

<!-- Reporting broken equipment: the request form, empty, with "Reported by" set to whoever is signed in. -->
<template>
  <DrawerHeader overline="New request" title="Report a broken machine" @close="$emit('close')" />
  <RequestForm
    :initial-values="initialValues"
    mode="create"
    submit-label="Report request"
    :on-submit="createRequest"
    @saved="(request: WorkRequest) => $emit('created', request)"
    @cancel="$emit('close')"
  />
</template>
