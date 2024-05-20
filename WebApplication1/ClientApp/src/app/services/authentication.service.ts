import { HttpClient } from '@angular/common/http';
import {Injectable} from '@angular/core';
import { Observable, tap } from 'rxjs';

import {environment} from 'src/environments/environment.prod';

import {LoginModel} from '../models/login-model';
import { LoginModel2 } from '../models/login-model2';
import {RegisterModel} from '../models/register-model';

import {TokenModel} from '../models/token-model';
import { NotificationService } from './notification.service';

@Injectable({
  providedIn: 'root',
})
export class AuthentificationService {
  readonly baseUrl = environment.apiUrl;
  readonly baseUrl2 = "http://localhost:33124/";

  constructor(private http: HttpClient , private notificationService: NotificationService) {
  }
  register(registerModel: RegisterModel): Observable<Response> {
    return this.http.post<Response>(
      this.baseUrl + 'Authenticate/register',
      registerModel,
      {headers: {skip: 'true'}}
    );
  }

  registerAdmin(registerModel: RegisterModel): Observable<Response> {
    return this.http.post<Response>(
      this.baseUrl + 'Authenticate/register-admin',
      registerModel,
      {headers: {skip: 'true'}}
    );
  }

  confirmEmail(url: string): Observable<Response> {
    return this.http.get<Response>(this.baseUrl + `authentification${url}`, {
      headers: {skip: 'true'},
    });
  }

  login(loginModel: LoginModel): Observable<TokenModel> {
    return this.http.post<TokenModel>(
      this.baseUrl + 'Authenticate/login',
      loginModel,
      {headers: {skip: 'true'}}
    );
  }
  login2(loginModel2: LoginModel2): Observable<TokenModel> {
    return this.http.post<TokenModel>(
      this.baseUrl2 + 'authentification/login',
      loginModel2,
      { headers: { skip: 'true' } }
    );
  }

  IsLoggedIn() {
    return localStorage.getItem('token') != null;
  }

  /*forgetPassword(forgetModel: ForgetPasswordModel): Observable<Response> {
    return this.http.post<Response>(
      this.baseUrl + 'authentification/forget-password',
      forgetModel,
      {headers: {skip: 'true'}}
    );
  }

  resetPassword(resetModel: ResetPasswordModel): Observable<Response> {
    return this.http.post<Response>(
      this.baseUrl + 'authentification/reset-password',
      resetModel,
      {headers: {skip: 'true'}}
    );
  }*/

  requestPasswordReset(email : string): Observable <any> {
    return this.http.post<any>(`${this.baseUrl}Authenticate/forgotpassword`, {email});
  }
}
