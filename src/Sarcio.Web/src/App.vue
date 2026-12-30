<template>
  <!--
    UApp provides toasts, tooltips and the overlays' portal for the whole app. Toasts show at the bottom
    centre, clear of the drawer and its action buttons on the right.
  -->
  <UApp :toaster="{ position: 'bottom-center' }">
    <RouterView />
  </UApp>
</template>
