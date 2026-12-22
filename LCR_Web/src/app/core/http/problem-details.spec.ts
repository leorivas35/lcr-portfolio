import { HttpErrorResponse } from '@angular/common/http';

import { errorMessage, toFormErrors } from './problem-details';

const failure = (status: number, error: unknown = null) => new HttpErrorResponse({ status, error });

describe('errorMessage', () => {
  it.each([
    ['no connection', failure(0), 'Cannot reach the server'],
    ['a proxy without the API', failure(500, ''), 'Cannot reach the server'],
    ['a server error', failure(500, { status: 500, detail: 'secret' }), 'Something went wrong'],
    ['the rate limit', failure(429), 'Too many attempts'],
    ['an API message', failure(401, { status: 401, detail: 'Wrong password.' }), 'Wrong password.'],
    ['anything else', new Error('x'), 'Something went wrong'],
  ])('explains %s', (_name, error, expected) => {
    expect(errorMessage(error)).toContain(expected);
  });
});

describe('toFormErrors', () => {
  it('sends unknown fields and general errors to the form', () => {
    const errors = { Account: ['Not allowed.'] };
    expect(toFormErrors(failure(400, { status: 400, errors }), {})).toEqual([
      { kind: 'server', message: 'Not allowed.' },
    ]);
    expect(toFormErrors(failure(429), {})).toEqual([
      { kind: 'server', message: 'Too many attempts. Wait a minute and try again.' },
    ]);
  });
});
