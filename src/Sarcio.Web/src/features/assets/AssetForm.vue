<script setup lang="ts">
import { computed } from 'vue';
import FormActions from '../../components/controls/FormActions.vue';
import SaveErrorAlert from '../../components/alerts/SaveErrorAlert.vue';
import SuggestingInput from '../../components/controls/SuggestingInput.vue';
import { useForm } from '../../lib/composables/useForm';
import { categoryAppearance } from './assetAppearance';
import { assetLimits, validateAsset } from './rules';
import { assetCategories } from './types';
import type { Asset, AssetCategory, AssetValues } from './types';

const props = defineProps<{
  initialValues: AssetValues;
  /** False when editing: the tag identifies the equipment and is shown, but can't be changed. */
  tagEditable: boolean;
  submitLabel: string;
  /** Locations already recorded, offered as suggestions so the same place is spelled the same way. */
  locations: string[];
  /** Sends the values to the API and returns the saved equipment. Throws an ApiError when refused. */
  onSubmit: (values: AssetValues) => Promise<Asset>;
}>();

const emit = defineEmits<{
  saved: [asset: Asset];
  /** Leaves the form; asked first when there are unsaved changes. */
  cancel: [];
  /** Loads the latest version after someone else saved first. */
  reload: [];
}>();

const { values, change, errorFor, submit, saving, saveError, cancel, discardDialog } = useForm({
  initialValues: props.initialValues,
  validate: validateAsset,
  onSubmit: props.onSubmit,
  onSaved: (asset) => emit('saved', asset),
  onCancel: () => emit('cancel'),
});

const categoryItems = assetCategories.map((value) => ({
  value,
  label: categoryAppearance[value].label,
  icon: categoryAppearance[value].icon,
}));
const category = computed({
  get: () => values.value.category || undefined,
  set: (value: AssetCategory | undefined) => change('category', value ?? ''),
});
</script>

<!--
  The form to add a piece of equipment or correct one. Checks the rules before sending, shows the
  API's errors under each field, and asks before leaving with unsaved changes (see useForm).
-->
<template>
  <form novalidate class="flex flex-1 flex-col gap-5" @submit="submit">
    <UFormField
      label="Asset tag"
      required
      :error="errorFor('assetTag')"
      :help="
        tagEditable ? 'The code on the machine\'s label: letters, digits and dashes' : 'The tag can\'t be changed.'
      "
    >
      <!-- Tags are stored in upper case; show them that way as they are typed. -->
      <UInput
        :model-value="values.assetTag"
        :disabled="!tagEditable"
        :autofocus="tagEditable"
        placeholder="e.g. PRS-04"
        :maxlength="assetLimits.assetTag"
        autocapitalize="characters"
        :spellcheck="false"
        class="w-full"
        @update:model-value="(value: string) => change('assetTag', value.toUpperCase())"
      />
    </UFormField>

    <UFormField label="Name" required :error="errorFor('name')">
      <UInput
        :model-value="values.name"
        :autofocus="!tagEditable"
        placeholder="e.g. Press 4"
        :maxlength="assetLimits.name"
        class="w-full"
        @update:model-value="(value: string) => change('name', value)"
      />
    </UFormField>

    <UFormField label="Category" required :error="errorFor('category')">
      <USelect v-model="category" :items="categoryItems" placeholder="Choose a category" class="w-full" />
    </UFormField>

    <UFormField label="Location" :error="errorFor('location')">
      <SuggestingInput
        :model-value="values.location"
        :suggestions="locations"
        placeholder="Where it stands, e.g. Press Shop"
        :maxlength="assetLimits.detail"
        @update:model-value="(value: string) => change('location', value)"
      />
    </UFormField>

    <div class="flex flex-col gap-5 sm:flex-row">
      <UFormField label="Manufacturer" :error="errorFor('manufacturer')" class="flex-1">
        <UInput
          :model-value="values.manufacturer"
          placeholder="e.g. Amada"
          :maxlength="assetLimits.detail"
          class="w-full"
          @update:model-value="(value: string) => change('manufacturer', value)"
        />
      </UFormField>
      <UFormField label="Model" :error="errorFor('model')" class="flex-1">
        <UInput
          :model-value="values.model"
          placeholder="e.g. HFE 100"
          :maxlength="assetLimits.detail"
          class="w-full"
          @update:model-value="(value: string) => change('model', value)"
        />
      </UFormField>
    </div>

    <UFormField label="Serial no." :error="errorFor('serialNumber')">
      <UInput
        :model-value="values.serialNumber"
        :maxlength="assetLimits.detail"
        class="w-full"
        @update:model-value="(value: string) => change('serialNumber', value)"
      />
    </UFormField>

    <UFormField label="Notes" :error="errorFor('notes')" :help="`${values.notes.length} / ${assetLimits.notes}`">
      <UTextarea
        :model-value="values.notes"
        :rows="3"
        autoresize
        placeholder="Anything the maintenance team should know"
        :maxlength="assetLimits.notes"
        class="w-full"
        @update:model-value="(value: string) => change('notes', value)"
      />
    </UFormField>

    <SaveErrorAlert
      v-if="saveError !== undefined"
      :error="saveError"
      failure="Couldn't save the equipment."
      conflict-message="This equipment was changed by someone else. Reload to see their changes, then edit again."
      @reload="$emit('reload')"
    />

    <FormActions :submit-label="submitLabel" :saving="saving" :discard-dialog="discardDialog" @cancel="cancel" />
  </form>
</template>
