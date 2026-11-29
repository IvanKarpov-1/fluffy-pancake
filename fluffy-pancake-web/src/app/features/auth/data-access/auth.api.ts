import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { LoginRequest, LoginResponse, RegisterRequest } from './auth.models';

@Injectable({
  providedIn: 'root',
})
export class AuthApi {
  private readonly http = inject(HttpClient);

  login(req: LoginRequest) {
    return this.http.post<LoginResponse>('/api/auth/login', req);
  }

  register(req: RegisterRequest) {
    return this.http.post<LoginResponse>('/api/auth/register', req);
  }
}
