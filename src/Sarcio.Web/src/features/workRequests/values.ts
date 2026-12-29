import type { WorkRequest, WorkRequestValues } from './types';

/** The request form when creating: everything blank, Normal priority. */
export const emptyRequestValues: WorkRequestValues = {
  title: '',
  assetTag: '',
  priority: 'Normal',
  description: '',
  reportedById: '',
  technicianId: '',
};

/** The request form when editing: the saved values, with blank text for a missing description. */
export function valuesOf(request: WorkRequest): WorkRequestValues {
  return {
    title: request.title,
    assetTag: request.asset.assetTag,
    priority: request.priority,
    description: request.description ?? '',
    reportedById: request.reportedBy.id,
    technicianId: request.assignedTo?.id ?? '',
  };
}
