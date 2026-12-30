import type { TableColumn } from '@nuxt/ui';
import UButton from '@nuxt/ui/components/Button.vue';
import { h } from 'vue';
import AppChip from '../controls/AppChip.vue';
import type { ChipAppearance } from '../controls/chipAppearance';

/** A column header that sorts the list when clicked: ascending, then descending. */
export function sortableHeader<R>(label: string): TableColumn<R>['header'] {
  return ({ column }) => {
    const sorted = column.getIsSorted();
    return h(UButton, {
      color: 'neutral',
      variant: 'ghost',
      label,
      trailingIcon:
        sorted === 'asc' ? 'i-lucide-arrow-up' : sorted === 'desc' ? 'i-lucide-arrow-down' : 'i-lucide-arrow-up-down',
      class: '-mx-2.5 font-semibold',
      onClick: () => column.toggleSorting(sorted === 'asc'),
    });
  };
}

/** A column shown as chips, sorted in the given order (e.g. by urgency) rather than by name. */
export function chipColumn<R, V extends string>(
  key: Extract<keyof R, string>,
  label: string,
  appearance: Record<V, ChipAppearance>,
  order: readonly V[],
): TableColumn<R> {
  return {
    accessorKey: key,
    header: sortableHeader<R>(label),
    sortingFn: (a, b) => order.indexOf(a.getValue<V>(key)) - order.indexOf(b.getValue<V>(key)),
    cell: ({ getValue }) => {
      const value = getValue<V | undefined>();
      return value && h(AppChip, { appearance: appearance[value] });
    },
  };
}
