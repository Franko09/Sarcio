import type { FieldErrors } from './api';

/*
 * Building blocks for the rules a form checks in the browser, so mistakes show at once. The API
 * enforces the same rules and answers with the same messages, keyed by the same field names.
 */

/** Keeps only the fields that have a message, each as a one-message list. */
export function withoutPasses(messages: Record<string, string | undefined>): FieldErrors {
  return Object.fromEntries(
    Object.entries(messages).flatMap(([field, message]) => (message ? [[field, [message]]] : [])),
  );
}

/** "Label is required." when blank, or the too-long message; ignores surrounding spaces. */
export function required(value: string, maxLength: number, label: string): string | undefined {
  const text = value.trim();
  return text ? tooLong(text, maxLength, label) : `${label} is required.`;
}

/** "Label can't be longer than N characters." when the text, without surrounding spaces, is too long. */
export function tooLong(value: string, maxLength: number, label: string): string | undefined {
  return value.trim().length > maxLength ? `${label} can't be longer than ${maxLength} characters.` : undefined;
}
