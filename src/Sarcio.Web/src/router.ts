import { createRouter, createWebHistory } from 'vue-router';
import { installSignInGuard } from './features/accounts/signInGuard';
import AppLayout from './layout/AppLayout.vue';

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    // Open without signing in, outside the app's frame.
    { path: '/sign-in', component: () => import('./pages/SignInPage.vue'), meta: { public: true } },
    // The page of the one-time link an administrator sends, where someone chooses their password.
    { path: '/setup', component: () => import('./pages/SetUpAccountPage.vue'), meta: { public: true } },
    {
      path: '/',
      component: AppLayout,
      children: [
        { path: '', redirect: '/requests' },
        // Each page loads when first opened, so the first visit doesn't download every page.
        // The optional number opens that request's details drawer over the list.
        { path: 'requests/:number?', component: () => import('./pages/WorkRequestsPage.vue') },
        // The optional asset tag opens that equipment's details drawer over the list.
        { path: 'equipment/:tag?', component: () => import('./pages/AssetsPage.vue') },
        // The optional id opens that user's details drawer over the list.
        { path: 'users/:id?', component: () => import('./pages/UsersPage.vue') },
        { path: 'roles/:id?', component: () => import('./pages/RolesPage.vue') },
        // App-wide settings, one section each (MFA so far).
        { path: 'settings', component: () => import('./pages/SettingsPage.vue') },
        // The signed-in user's own MFA, from the account menu.
        { path: 'security', component: () => import('./pages/SecurityPage.vue'), meta: { title: 'Security' } },
        { path: ':pathMatch(.*)*', component: () => import('./pages/NotFoundPage.vue') },
      ],
    },
  ],
});

installSignInGuard(router);
