/** A yes-or-no test on one item, such as one filter on a list. */
export type Predicate<T> = (item: T) => boolean;

/**
 * Combines tests into one that passes when they all do (Specification pattern):
 * each filter is a small rule, so adding a filter means adding one rule.
 */
export function allOf<T>(predicates: readonly Predicate<T>[]): Predicate<T> {
  return (item) => predicates.every((predicate) => predicate(item));
}

/** A test that passes when any of the texts contains the search term, ignoring case. A blank term passes everything. */
export function matchesSearch<T>(search: string, texts: (item: T) => readonly (string | null)[]): Predicate<T> {
  const term = search.trim().toLocaleLowerCase();
  if (term === '') return () => true;
  return (item) => texts(item).some((text) => text?.toLocaleLowerCase().includes(term));
}
