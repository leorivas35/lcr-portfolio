/**
 * Reads a UTC date from the API. Dates that come from the database have no "Z",
 * and JavaScript would read those as local time.
 */
export function parseUtc(value: string): Date {
  return new Date(/(Z|[+-]\d{2}:\d{2})$/.test(value) ? value : `${value}Z`);
}
