// Dates show in the browser's local time zone and language.
const dayAndTime: Intl.DateTimeFormatOptions = {
  month: 'short',
  day: 'numeric',
  hour: 'numeric',
  minute: '2-digit',
};
const shortFormat = new Intl.DateTimeFormat(undefined, dayAndTime);
const withYearFormat = new Intl.DateTimeFormat(undefined, { ...dayAndTime, year: 'numeric' });
const dateFormat = new Intl.DateTimeFormat(undefined, { dateStyle: 'medium' });
const fullFormat = new Intl.DateTimeFormat(undefined, { dateStyle: 'full', timeStyle: 'short' });

/** Short date and time, e.g. "Dec 24, 8:15 AM"; the year is added only when it differs. */
export function formatShortDateTime(value: Date): string {
  const format = value.getFullYear() === new Date().getFullYear() ? shortFormat : withYearFormat;
  return format.format(value);
}

/** Full date and time, e.g. "Thursday, December 24, 2026 at 8:15 AM". */
export function formatFullDateTime(value: Date): string {
  return fullFormat.format(value);
}

/** The date alone, e.g. "Dec 24, 2026". */
export function formatDate(value: Date): string {
  return dateFormat.format(value);
}
