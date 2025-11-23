export const API_BASE = process.env.NEXT_PUBLIC_API_BASE ??
  (process.env.NODE_ENV === 'development'
    ? process.env.NEXT_PUBLIC_API_BASE_LOCAL
    : process.env.NEXT_PUBLIC_API_BASE_PROD
  ) ?? 'https://api.councillistener.uk';