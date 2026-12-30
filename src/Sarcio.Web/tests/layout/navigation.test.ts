import { describe, expect, it } from 'vitest';
import { canOpen, findNavItem, visibleNavGroups, visibleNavItems } from '../../src/layout/navigation';

const labels = (items: { label: string }[]) => items.map((item) => item.label);

describe('findNavItem', () => {
  it('should find the page when the path is its list or a drawer over it', () => {
    expect(findNavItem('/equipment')?.label).toBe('Equipment');
    expect(findNavItem('/requests/WR-1042')?.label).toBe('Requests');
  });

  it('should find nothing when the path only starts with the same letters', () => {
    expect(findNavItem('/usersettings')).toBeUndefined();
    expect(findNavItem('/nowhere')).toBeUndefined();
  });
});

describe('canOpen', () => {
  it('should open the page when the role holds one of its permissions', () => {
    expect(canOpen(findNavItem('/roles'), ['ManageRoles'])).toBe(true);
    expect(canOpen(findNavItem('/roles/abc'), ['ViewUsers'])).toBe(true);
  });

  it('should refuse the page when the role holds none of its permissions', () => {
    expect(canOpen(findNavItem('/equipment/PRS-01'), ['ViewRequests', 'ManageEquipment'])).toBe(false);
  });

  it('should open a page outside the navigation when the role holds nothing', () => {
    expect(canOpen(findNavItem('/nowhere'), [])).toBe(true);
  });

  it('should open the page when who is signed in is not known yet', () => {
    expect(canOpen(findNavItem('/users'), undefined)).toBe(true);
  });
});

describe('visibleNavItems', () => {
  it('should list only the pages the role opens, in order, when it holds some view permissions', () => {
    expect(labels(visibleNavItems(['ViewUsers', 'ViewRequests']))).toEqual(['Requests', 'Users', 'Roles']);
    expect(labels(visibleNavItems(['ManageSignInSettings']))).toEqual(['Settings']);
  });

  it('should list nothing when the role holds no view permission', () => {
    expect(visibleNavItems(['TakeRepairs', 'ManageAccess'])).toEqual([]);
  });
});

describe('visibleNavGroups', () => {
  it('should group the pages in order, leaving out sections with none, when the role opens some', () => {
    const groups = visibleNavGroups(['ViewRequests', 'ManageRoles', 'ManageSignInSettings']);

    expect(groups.map((group) => [group.label, group.collapsible, labels(group.items)])).toEqual([
      ['Maintenance', false, ['Requests']],
      ['Management', true, ['Roles']],
      ['Configuration', true, ['Settings']],
    ]);
  });

  it('should leave out Configuration when the role cannot manage sign-in settings', () => {
    expect(visibleNavGroups(['ViewRequests', 'ViewUsers']).map((group) => group.label)).toEqual([
      'Maintenance',
      'Management',
    ]);
  });
});
