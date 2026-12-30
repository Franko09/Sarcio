<!-- App icon and name, shown at the top of the side menu. -->
<template>
  <RouterLink
    to="/"
    class="flex items-center gap-2.5 rounded-full focus-visible:outline-2 focus-visible:outline-primary"
  >
    <span
      class="flex size-7 items-center justify-center rounded-full bg-linear-135 from-blue-500 to-blue-800 text-blue-50 shadow-[inset_0_1px_2px_rgba(255,255,255,0.35)]"
    >
      <UIcon name="i-lucide-wrench" class="size-4" />
    </span>
    <span class="text-lg font-bold tracking-tight text-highlighted">Sarcio</span>
  </RouterLink>
</template>
