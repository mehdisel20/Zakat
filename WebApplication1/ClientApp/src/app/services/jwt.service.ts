import {Injectable} from '@angular/core';
import {TokenModel} from '../models/token-model';

@Injectable({
  providedIn: 'root',
})
export class JwtService {
  jwt: TokenModel | null = null;
  jwt_coop: TokenModel | null = null;
  switchBtn: boolean;

  constructor() {
    const res = localStorage.getItem('auth');
    const res2 = localStorage.getItem('authcoop');
    if (res) {
      this.jwt = JSON.parse(res);
     
    }
    this.switchBtn = true;
    if (res2) {
      this.jwt_coop = JSON.parse(res2);
    }
  }

  saveToken(tokenModel: TokenModel) {
    this.jwt = tokenModel;
    localStorage.setItem('auth', JSON.stringify(tokenModel));
    return true;
  }
  saveToken2(tokenModel: TokenModel) {
    this.jwt = tokenModel;
    localStorage.setItem('authcoop', JSON.stringify(tokenModel));
    return true;
  }

  isConnected() {
    return this.jwt != null;
  }

  isAdmin() {
    return this.jwt?.isAdmin;
  }

  getToken() {
    return this.jwt?.token;
  }
  getTokencoop() {
    return this.jwt_coop?.token;
  }
 
  getBankcoop() {
    return this.jwt_coop?.bank;
  }

  removeToken() {
    this.jwt = null;
    this.switchBtn = true;
    localStorage.removeItem('auth');
  }

  getConnectedUserId() {
    return this.jwt?.cif;
  }
  getConnectedUserIdcoop() {
    return this.jwt_coop?.cif;
  }
  parseDate()
  {

    return Date.parse(this.jwt ? this.jwt.validTo.toString():"");
  }
}
