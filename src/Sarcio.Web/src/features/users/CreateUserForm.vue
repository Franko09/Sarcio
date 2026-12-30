<script setup lang="ts">
import DrawerHeader from '../../components/drawers/DrawerHeader.vue';
import { createUser } from './api';
import type { User } from './types';
import UserForm from './UserForm.vue';
import { emptyUserValues } from './values';

defineProps<{
  /** Teams already recorded, suggested in the form. */
  teams: readonly string[];
}>();

defineEmits<{ close: []; created: [user: User] }>();
</script>

<!-- Adding a person to the user list: the user form, empty. -->
<template>
  <DrawerHeader overline="New user" title="Add user" @close="$emit('close')" />
  <UserForm
    :initial-values="emptyUserValues"
    submit-label="Add user"
    :teams="teams"
    :on-submit="createUser"
    @saved="(user: User) => $emit('created', user)"
    @cancel="$emit('close')"
  />
</template>
