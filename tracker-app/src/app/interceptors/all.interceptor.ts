import { HttpInterceptorFn } from "@angular/common/http";
import { environment } from '../../environments/environment';

export const allInterceptor: HttpInterceptorFn = (req, next) => {

  req = req.clone({
    setHeaders: {
      "X-Api-Key": environment.apiKey,
      "Access-Control-Allow-Origin": environment.allowedOrigin
    }
  });

  return next(req);
}
