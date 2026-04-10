import { HttpInterceptorFn, HttpRequest, HttpHandlerFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { BASE_API_URL } from '../api-base-url.token'; // Define this token below

export const apiBaseUrlInterceptor: HttpInterceptorFn = (req, next) => {
  const baseUrl = inject(BASE_API_URL);
console.log("url base interceptor: " + baseUrl);

  req.clone({
    url: `${baseUrl}/${req.url}`
  });
  return next(req);
};