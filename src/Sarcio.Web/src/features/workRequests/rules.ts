import type { FieldErrors } from '../../lib/api';
import { required, tooLong, withoutPasses } from '../../lib/validation';
import type { WorkRequestValues, WorkRequestDetails } from './types';

/** Length limits for a request's text. Keep in step with the constants in WorkRequest.cs. */
export const requestLimits = {
  title: 120,
  machine: 100,
  personName: 100,
  description: 2000,
  cancellationReason: 500,
} as const;

/** Checks the details a supervisor can edit. */
export function validateDetails(details: WorkRequestDetails): FieldErrors {
  return withoutPasses({
    title: required(details.title, requestLimits.title, 'Title'),
    machine: required(details.machine, requestLimits.machine, 'Machine'),
    description: tooLong(details.description, requestLimits.description, 'Description'),
  });
}

/** Checks a new request: its details, and who reported it. */
export function validateRequest(request: WorkRequestValues): FieldErrors {
  return {
    ...validateDetails(request),
    ...withoutPasses({ reportedBy: required(request.reportedBy, requestLimits.personName, 'Reported by') }),
  };
}

/** Checks the reason given to cancel a request. */
export function validateCancellation(reason: string): FieldErrors {
  return withoutPasses({ reason: required(reason, requestLimits.cancellationReason, 'Reason') });
}
