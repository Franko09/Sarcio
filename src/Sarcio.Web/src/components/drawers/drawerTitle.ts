import type { InjectionKey, Ref } from 'vue';

/**
 * The title of the side drawer's current content. DrawerHeader sets it and SideDrawer names the drawer
 * after it, so a screen reader announces e.g. "WR-1042 Hydraulic leak, dialog".
 */
export const drawerTitleKey: InjectionKey<Ref<string>> = Symbol('drawerTitle');
