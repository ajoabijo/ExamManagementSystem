import { HttpErrorResponse } from '@angular/common/http';

interface ProblemDetailsBody {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

export function getApiErrorMessage(
  error: unknown,
  fallback: string
): string {
  if (!(error instanceof HttpErrorResponse)) {
    return fallback;
  }

  if (error.status === 0) {
    return 'Cannot connect to the API. Start the ASP.NET Core project and try again.';
  }

  const body = error.error as ProblemDetailsBody | string | null;

  if (typeof body === 'string' && body.trim()) {
    return body;
  }

  if (body && typeof body === 'object') {
    const validationMessages = body.errors
      ? Object.values(body.errors).flat()
      : [];

    if (validationMessages.length > 0) {
      return validationMessages.join(' ');
    }

    return body.detail ?? body.title ?? fallback;
  }

  return fallback;
}
