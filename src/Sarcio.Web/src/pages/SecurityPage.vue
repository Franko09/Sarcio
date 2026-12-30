<script setup lang="ts">
import MfaCard from '../features/accounts/MfaCard.vue';
import PageHeader from '../layout/PageHeader.vue';
</script>

<!-- The signed-in user's own sign-in security, from the account menu. -->
<template>
  <PageHeader title="Security" description="How you sign in to Sarcio." />
  <div class="max-w-2xl">
    <MfaCard />
  </div>
</template>
