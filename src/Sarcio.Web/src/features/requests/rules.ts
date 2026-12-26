import type { FieldErrors } from '../../lib/api';
import type { NewWorkRequest } from './types';

/** Length limits for a request's text. Keep in step with the constants in WorkRequest.cs. */
export const requestLimits = {
  title: 120,
  machine: 100,
  personName: 100,
  description: 2000,
} as const;

/**
 * Checks a new request in the browser, so mistakes show at once. The API enforces the same rules
 * and answers with the same messages, keyed by the same field names.
 */
export function validateNewRequest(request: NewWorkRequest): FieldErrors {
  const errors: FieldErrors = {};
  const check = (field: keyof NewWorkRequest, message: string | undefined) => {
    if (message) errors[field] = [message];
  };

  check('title', required(request.title, requestLimits.title, 'Title'));
  check('machine', required(request.machine, requestLimits.machine, 'Machine'));
  check('description', tooLong(request.description.trim(), requestLimits.description, 'Description'));
  check('reportedBy', required(request.reportedBy, requestLimits.personName, 'Reported by'));
  return errors;
}

function required(value: string, maxLength: number, label: string): string | undefined {
  const text = value.trim();
  return text ? tooLong(text, maxLength, label) : `${label} is required.`;
}

function tooLong(text: string, maxLength: number, label: string): string | undefined {
  return text.length > maxLength ? `${label} can't be longer than ${maxLength} characters.` : undefined;
}
