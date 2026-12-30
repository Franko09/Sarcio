<script setup lang="ts">
import type { BreadcrumbItem, NavigationMenuItem } from '@nuxt/ui';
import { computed } from 'vue';
import { useRoute } from 'vue-router';
import AccountMenu from './AccountMenu.vue';
import AppLogo from './AppLogo.vue';
import ColorModeMenu from './ColorModeMenu.vue';
import { useCurrentUser } from '../features/accounts/useCurrentUser';
import NoAccessPage from '../pages/NoAccessPage.vue';
import { canOpen, findNavItem, visibleNavItems } from './navigation';

const route = useRoute();
const current = computed(() => findNavItem(route.path));
const { currentUser } = useCurrentUser();
const held = computed(() => currentUser.value?.permissions);
// A page the role doesn't allow shows "You don't have access" at its own address.
const allowed = computed(() => canOpen(current.value, held.value));

const menu = computed<NavigationMenuItem[]>(() =>
  visibleNavItems(held.value).map((item) => ({
    label: item.label,
    icon: item.icon,
    to: item.path,
    active: item === current.value,
  })),
);

const breadcrumbs = computed<BreadcrumbItem[]>(() => [
  { label: 'Sarcio' },
  // The current page reads as plain bold text rather than a link.
  { label: current.value?.label ?? 'Page not found', ui: { link: 'font-semibold text-highlighted' } },
]);
</script>

<!-- Dashboard shell: side navigation (a slide-over on a phone), top bar, and the current page. -->
<template>
  <UDashboardGroup>
    <UDashboardSidebar :ui="{ header: 'border-b border-default', footer: 'hidden' }">
      <template #header>
        <AppLogo />
      </template>

      <template #default>
        <p class="px-2.5 pt-2 text-[0.6875rem] font-semibold tracking-[0.08em] text-muted uppercase">Maintenance</p>
        <UNavigationMenu :items="menu" orientation="vertical" aria-label="Maintenance" />
      </template>
    </UDashboardSidebar>

    <UDashboardPanel>
      <template #header>
        <!-- The page's own heading is the h1, so the bar's title is a plain block. -->
        <UDashboardNavbar :as="{ title: 'div' }">
          <template #title>
            <UBreadcrumb :items="breadcrumbs" />
          </template>
          <template #right>
            <ColorModeMenu />
            <AccountMenu />
          </template>
        </UDashboardNavbar>
      </template>

      <template #body>
        <!-- Grows to fill the panel, so a page can let its table take the remaining height. -->
        <main class="mx-auto flex min-h-0 w-full max-w-[1700px] flex-1 flex-col">
          <RouterView v-if="allowed" />
          <NoAccessPage v-else />
        </main>
      </template>
    </UDashboardPanel>
  </UDashboardGroup>
</template>
