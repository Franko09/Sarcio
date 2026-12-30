<script setup lang="ts">
import { computed } from 'vue';
import { permissionAreas, togglePermission } from './rules';
import type { Permission, PermissionInfo } from './types';

const props = defineProps<{
  catalogue: readonly PermissionInfo[];
  /** Permissions that can't be ticked or unticked here, e.g. ones the signed-in user doesn't have. */
  locked?: readonly Permission[];
  /** Why a locked permission can't be changed, shown under it. */
  lockedHint?: string;
  /** Everything read-only, e.g. for the Administrator role, which always has every permission. */
  disabled?: boolean;
}>();

const ticked = defineModel<Permission[]>({ required: true });
const areas = computed(() => permissionAreas(props.catalogue));
const isLocked = (permission: Permission) => props.disabled || (props.locked ?? []).includes(permission);

function toggle(permission: Permission, on: boolean) {
  ticked.value = togglePermission(ticked.value, permission, on, props.catalogue);
}
</script>

<!-- The permissions of a role, as a ticked list grouped by area. -->
<template>
  <div class="flex flex-col gap-4">
    <fieldset v-for="group in areas" :key="group.area" class="flex flex-col gap-2">
      <legend class="mb-1 text-sm font-semibold text-highlighted">{{ group.area }}</legend>
      <!-- Its own id, so its label ticks it, not the first box: a form field would give them all the same one. -->
      <UCheckbox
        v-for="info in group.permissions"
        :id="`permission-${info.permission}`"
        :key="info.permission"
        :model-value="ticked.includes(info.permission)"
        :label="info.label"
        :description="isLocked(info.permission) && !disabled ? lockedHint : undefined"
        :disabled="isLocked(info.permission)"
        @update:model-value="toggle(info.permission, $event === true)"
      />
    </fieldset>
  </div>
</template>
