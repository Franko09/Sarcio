<script setup lang="ts">
import DrawerHeader from '../../components/drawers/DrawerHeader.vue';
import { createRole } from './api';
import RoleForm from './RoleForm.vue';
import type { Role } from './types';
import { emptyRoleValues } from './values';

defineEmits<{ close: []; created: [role: Role] }>();
</script>

<!-- Adding a role: the role form, empty. -->
<template>
  <DrawerHeader overline="New role" title="Add role" @close="$emit('close')" />
  <RoleForm
    :initial-values="emptyRoleValues"
    submit-label="Add role"
    :on-submit="createRole"
    @saved="(role: Role) => $emit('created', role)"
    @cancel="$emit('close')"
  />
</template>
