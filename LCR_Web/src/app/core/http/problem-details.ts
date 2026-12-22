import { HttpErrorResponse } from '@angular/common/http';
import { ValidationError } from '@angular/forms/signals';

/** The error body the API sends (RFC 9457), with field messages on validation errors. */
export interface ProblemDetails {
  title?: string;
  status?: number;
  detail?: string;
  code?: string;
  errors?: Record<string, string[]>;
}

type FormError = ValidationError.WithOptionalFieldTree;
type Field = FormError['fieldTree'];

const UNREACHABLE = 'Cannot reach the server. Check that it is running and try again.';
const UNEXPECTED = 'Something went wrong. Please try again.';

function readProblem(error: HttpErrorResponse): ProblemDetails | null {
  const body: unknown = error.error;
  return typeof body === 'object' && body !== null && 'status' in body
    ? (body as ProblemDetails)
    : null;
}

/** One message for the user, for any failed API call. */
export function errorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return UNEXPECTED;
  }

  const problem = readProblem(error);

  // Without the API behind it, a proxy answers 5xx with no problem details.
  if (error.status === 0 || (error.status >= 500 && !problem)) {
    return UNREACHABLE;
  }

  if (error.status === 429) {
    return 'Too many attempts. Wait a minute and try again.';
  }

  return error.status < 500 ? (problem?.detail ?? UNEXPECTED) : UNEXPECTED;
}

/**
 * Turns a failed API call into Signal Forms errors. Field messages go to the matching entry
 * in `fields` (keys in camelCase); everything else goes to the form as a whole.
 */
export function toFormErrors(error: unknown, fields: Record<string, Field>): FormError[] {
  const errors = error instanceof HttpErrorResponse ? readProblem(error)?.errors : undefined;
  const entries = Object.entries(errors ?? {});

  if (entries.length === 0) {
    return [{ kind: 'server', message: errorMessage(error) }];
  }

  return entries.flatMap(([name, messages]) => {
    const fieldTree = fields[name.charAt(0).toLowerCase() + name.slice(1)];
    return messages.map((message) => ({
      kind: 'server',
      message,
      ...(fieldTree && { fieldTree }),
    }));
  });
}
