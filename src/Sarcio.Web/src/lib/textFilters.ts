import { sameMembers } from './composables/useUrlFilters';

/*
 * Filters on free text people typed, such as an equipment location or a user's team: the choices come
 * from the records, null means "no filter" (so records with nothing recorded still show), and in the
 * URL each value is its own parameter, since text can hold commas.
 */

/** The distinct texts recorded on the items, in alphabetical order, leaving out items with none. */
export function distinctTexts<T>(items: readonly T[], textOf: (item: T) => string | null): string[] {
  const texts = new Set(items.flatMap((item) => textOf(item) ?? []));
  return [...texts].sort((a, b) => a.localeCompare(b));
}

/**
 * The choices to offer: the recorded texts, then any a link picked that no record has any more, so
 * they show and can be unticked.
 */
export function textChoices(recorded: readonly string[], picked: readonly string[] | null): string[] {
  return [...recorded, ...(picked ?? []).filter((text) => !recorded.includes(text))];
}

/** Whether a record's text passes the filter: everything passes when it is off (null). */
export function matchesTexts(picked: readonly string[] | null, text: string | null): boolean {
  return picked === null || (text !== null && picked.includes(text));
}

/** What a filter becomes when these are ticked: every recorded text ticked means no filter. */
export function textsPicked(selected: readonly string[], recorded: readonly string[]): string[] | null {
  return sameMembers(selected, recorded) ? null : [...selected];
}

/** Reads a text filter from the query string: missing is off (null); a single empty value is none. */
export function readTexts(params: URLSearchParams, key: string): string[] | null {
  const values = params.getAll(key);
  return values.length === 0 ? null : values.filter((value) => value !== '');
}

/** Writes a text filter to the query string, leaving it out when off. */
export function writeTexts(params: URLSearchParams, key: string, picked: readonly string[] | null): void {
  if (picked?.length === 0) params.set(key, '');
  for (const text of picked ?? []) params.append(key, text);
}
