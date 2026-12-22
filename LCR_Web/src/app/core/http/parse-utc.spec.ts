import { parseUtc } from './parse-utc';

describe('parseUtc', () => {
  it.each(['2026-12-22T00:30:00', '2026-12-22T00:30:00Z', '2026-12-21T19:30:00-05:00'])(
    'reads %s as the same moment',
    (value) => {
      expect(parseUtc(value).toISOString()).toBe('2026-12-22T00:30:00.000Z');
    },
  );
});
