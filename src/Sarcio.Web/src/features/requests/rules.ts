import type { FieldErrors } from '../../lib/api';
import type { NewWorkRequest, WorkRequestDetails } from './types';

/** Length limits for a request's text. Keep in step with the constants in WorkRequest.cs. */
export const requestLimits = {
  title: 120,
  machine: 100,
  personName: 100,
  description: 2000,
  cancellationReason: 500,
} as const;

/*
 * These check a request in the browser, so mistakes show at once. The API enforces the same rules
 * and answers with the same messages, keyed by the same field names.
 */

/** Checks the details a supervisor can edit. */
export function validateDetails(details: WorkRequestDetails): FieldErrors {
  return withoutPasses({
    title: required(details.title, requestLimits.title, 'Title'),
    machine: required(details.machine, requestLimits.machine, 'Machine'),
    description: tooLong(details.description.trim(), requestLimits.description, 'Description'),
  });
}

/** Checks a new request: its details, and who reported it. */
export function validateNewRequest(request: NewWorkRequest): FieldErrors {
  return {
    ...validateDetails(request),
    ...withoutPasses({ reportedBy: required(request.reportedBy, requestLimits.personName, 'Reported by') }),
  };
}

/** Checks the reason given to cancel a request. */
export function validateCancellation(reason: string): FieldErrors {
  return withoutPasses({ reason: required(reason, requestLimits.cancellationReason, 'Reason') });
}

/** Keeps only the fields that have a message, each as a one-message list. */
function withoutPasses(messages: Record<string, string | undefined>): FieldErrors {
  return Object.fromEntries(
    Object.entries(messages).flatMap(([field, message]) => (message ? [[field, [message]]] : [])),
  );
}

function required(value: string, maxLength: number, label: string): string | undefined {
  const text = value.trim();
  return text ? tooLong(text, maxLength, label) : `${label} is required.`;
}

function tooLong(text: string, maxLength: number, label: string): string | undefined {
  return text.length > maxLength ? `${label} can't be longer than ${maxLength} characters.` : undefined;
}
