<script setup lang="ts">
import { computed } from 'vue';
import { textChoices, textsPicked } from '../../lib/textFilters';
import MultiSelectFilter from './MultiSelectFilter.vue';

const props = defineProps<{
  label: string;
  /** The texts recorded on the records, e.g. every location. */
  recorded: readonly string[];
}>();

/** The ticked texts, or null when the filter is off. */
const picked = defineModel<string[] | null>({ required: true });

const options = computed(() => textChoices(props.recorded, picked.value).map((value) => ({ value, label: value })));
const selected = computed({
  get: () => picked.value ?? [...props.recorded],
  set: (values: string[]) => (picked.value = textsPicked(values, props.recorded)),
});
</script>

<!--
  A drop-down filter over free text people typed, such as locations or teams. Every text ticked means
  no filter, so records with nothing recorded still show; see lib/textFilters.
-->
<template>
  <MultiSelectFilter v-model="selected" :label="label" :options="options" />
</template>
