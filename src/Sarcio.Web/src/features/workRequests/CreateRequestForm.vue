<script setup lang="ts">
import DrawerHeader from '../../components/drawers/DrawerHeader.vue';
import { createRequest } from './api';
import RequestForm from './RequestForm.vue';
import type { WorkRequest } from './types';
import { emptyRequestValues } from './values';

defineEmits<{ close: []; created: [request: WorkRequest] }>();
</script>

<!-- Reporting broken equipment: the request form, empty, with "Reported by". -->
<template>
  <DrawerHeader overline="New request" title="Report a broken machine" @close="$emit('close')" />
  <RequestForm
    :initial-values="emptyRequestValues"
    mode="create"
    submit-label="Report request"
    :on-submit="createRequest"
    @saved="(request: WorkRequest) => $emit('created', request)"
    @cancel="$emit('close')"
  />
</template>
