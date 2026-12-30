import { createRouter, createWebHistory } from 'vue-router';
import AppLayout from './layout/AppLayout.vue';

export const router = createRouter({
  history: createWebHistory(),
  routes: [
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
        { path: ':pathMatch(.*)*', component: () => import('./pages/NotFoundPage.vue') },
      ],
    },
  ],
});
