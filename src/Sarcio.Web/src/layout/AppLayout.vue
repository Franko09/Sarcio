<script setup lang="ts">
import type { BreadcrumbItem, NavigationMenuItem } from '@nuxt/ui';
import { computed } from 'vue';
import { useRoute } from 'vue-router';
import AccountMenu from './AccountMenu.vue';
import AppLogo from './AppLogo.vue';
import ColorModeMenu from './ColorModeMenu.vue';
import { useCurrentUser } from '../features/accounts/useCurrentUser';
import MfaRequiredPage from '../pages/MfaRequiredPage.vue';
import NoAccessPage from '../pages/NoAccessPage.vue';
import { canOpen, findNavItem, visibleNavGroups } from './navigation';

const route = useRoute();
const current = computed(() => findNavItem(route.path));
const { currentUser } = useCurrentUser();
const held = computed(() => currentUser.value?.permissions);
// A page the role doesn't allow shows "You don't have access" at its own address.
const allowed = computed(() => canOpen(current.value, held.value));

// Each section is its own menu; the collapsible ones open and close when their name is clicked.
const sections = computed(() =>
  visibleNavGroups(held.value).map((group) => {
    const links: NavigationMenuItem[] = group.items.map((item) => ({
      label: item.label,
      icon: item.icon,
      to: item.path,
      active: item === current.value,
    }));
    return {
      label: group.label,
      collapsible: group.collapsible,
      items: group.collapsible ? [{ label: group.label, icon: group.icon, defaultOpen: true, children: links }] : links,
    };
  }),
);

const breadcrumbs = computed<BreadcrumbItem[]>(() => {
  // Pages outside the menu, such as Security, name themselves in the route.
  const page = route.meta.title ?? current.value?.label ?? 'Page not found';
  const group = current.value && current.value.group !== 'Maintenance' ? [{ label: current.value.group }] : [];
  // The current page reads as plain bold text rather than a link.
  return [{ label: 'Sarcio' }, ...group, { label: page, ui: { link: 'font-semibold text-highlighted' } }];
});
</script>

<!-- Dashboard shell: side navigation (a slide-over on a phone), top bar, and the current page. -->
<template>
  <UDashboardGroup>
    <UDashboardSidebar :ui="{ header: 'border-b border-default', footer: 'hidden' }">
      <template #header>
        <AppLogo />
      </template>

      <template #default>
        <template v-for="section in sections" :key="section.label">
          <p
            v-if="!section.collapsible"
            class="px-2.5 pt-2 text-[0.6875rem] font-semibold tracking-[0.08em] text-muted uppercase"
          >
            {{ section.label }}
          </p>
          <UNavigationMenu :items="section.items" orientation="vertical" :aria-label="section.label" />
        </template>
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
          <MfaRequiredPage v-if="currentUser?.mfaSetupRequired" />
          <RouterView v-else-if="allowed" />
          <NoAccessPage v-else />
        </main>
      </template>
    </UDashboardPanel>
  </UDashboardGroup>
</template>
