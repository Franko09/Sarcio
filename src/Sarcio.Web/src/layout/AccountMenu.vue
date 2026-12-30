<script setup lang="ts">
import type { DropdownMenuItem } from '@nuxt/ui';
import { computed } from 'vue';
import { useRouter } from 'vue-router';
import { signOut } from '../features/accounts/api';
import { clearCurrentUser, useCurrentUser } from '../features/accounts/useCurrentUser';
import { roleAppearance } from '../features/users/userAppearance';
import { useNotify } from '../lib/composables/useNotify';

const router = useRouter();
const notify = useNotify();
const { currentUser } = useCurrentUser();

async function signOutAndLeave() {
  try {
    await signOut();
  } catch {
    // The session may be gone already; either way this browser is signed out below.
  }
  clearCurrentUser();
  await router.push('/sign-in');
  notify.saved('Signed out');
}

const items = computed<DropdownMenuItem[][]>(() => [
  [
    {
      type: 'label',
      label: currentUser.value?.name,
      description: currentUser.value ? roleAppearance[currentUser.value.role].label : undefined,
    },
  ],
  [{ label: 'Sign out', icon: 'i-lucide-log-out', onSelect: () => void signOutAndLeave() }],
]);
</script>

<!-- Who is signed in, and Sign out. On a phone only their initials show. -->
<template>
  <UDropdownMenu v-if="currentUser" :items="items" :content="{ align: 'end' }">
    <UButton color="neutral" variant="ghost" :aria-label="`Signed in as ${currentUser.name}`">
      <UAvatar :alt="currentUser.name" size="xs" />
      <span class="hidden max-w-40 truncate sm:inline">{{ currentUser.name }}</span>
      <UIcon name="i-lucide-chevron-down" class="size-4 text-dimmed" />
    </UButton>
  </UDropdownMenu>
</template>
