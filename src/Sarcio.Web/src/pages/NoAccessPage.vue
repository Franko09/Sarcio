<script setup lang="ts">
import { computed } from 'vue';
import { useCurrentUser } from '../features/accounts/useCurrentUser';
import PageHeader from '../layout/PageHeader.vue';
import { visibleNavItems } from '../layout/navigation';

const { currentUser, permissions } = useCurrentUser();
const pages = computed(() => visibleNavItems(permissions.value));
</script>

<!-- Shown instead of a page the signed-in user's role doesn't allow, keeping its address. -->
<template>
  <PageHeader
    title="You don't have access"
    :description="`Your role, ${currentUser?.roleName ?? 'unknown'}, doesn't allow this page. Ask an administrator if you need it.`"
  />
  <div v-if="pages.length > 0" class="flex flex-wrap gap-2">
    <UButton v-for="page in pages" :key="page.path" :to="page.path" :icon="page.icon" color="neutral" variant="outline">
      {{ page.label }}
    </UButton>
  </div>
  <p v-else class="text-sm text-muted">Your role doesn't open any page yet.</p>
</template>
