import { HttpErrorResponse } from '@angular/common/http';

export function getApiErrorMessage(
  error: unknown,
  fallback: string,
  unavailableMessage = 'Unable to reach the service. Check your connection and try again.'
): string {
  if (!(error instanceof HttpErrorResponse)) {
    return fallback;
  }

  const body: unknown = error.error;
  if (typeof body === 'object' && body !== null) {
    if ('message' in body && typeof body.message === 'string' && body.message.trim()) {
      return body.message;
    }

    if ('errors' in body) {
      const errors = body.errors;
      if (Array.isArray(errors)) {
        const messages = errors.filter((item): item is string => typeof item === 'string');
        if (messages.length > 0) {
          return messages.join(' ');
        }
      } else if (typeof errors === 'object' && errors !== null) {
        const messages = Object.values(errors)
          .flatMap(value => Array.isArray(value) ? value : [])
          .filter((item): item is string => typeof item === 'string');
        if (messages.length > 0) {
          return messages.join(' ');
        }
      }
    }
  }

  return error.status === 0 ? unavailableMessage : fallback;
}
