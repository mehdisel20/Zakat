import {HttpClient, HttpHeaders, HttpUrlEncodingCodec} from '@angular/common/http';
import {Injectable} from '@angular/core';

import { Observable, of } from 'rxjs';
import { environment } from 'src/environments/environment.prod';
import { EmailUpdateModel } from '../models/email-update-model';
import { PasswordUpdateModel } from '../models/password-update-model';
import { RequestModel } from '../models/Request-model';
import { UserInfoModel } from '../models/user-info-model';
import { Userpost } from '../models/user-post';





@Injectable({
  providedIn: 'root',
})
export class UserService {
  //baseApiUrl: string = "http://localhost:45855";
  readonly baseUrl = environment.apiUrl;
  readonly baseUrl_Coop = environment.apiUrlCoop;
  progressNumber : number;
  //jwt: any;



  constructor(private http: HttpClient) {
    this.progressNumber = 0;
  }

  ///////////////////////////////////////////
  


  getCurrentUser():Observable<any>{ 
    return this.http.get<any>(this.baseUrl + 'User/current-user'); 
  }

  setProgressNumber(count: number)
  {
    this.progressNumber = count;
  }
  searchUser(value: string): Observable<any[]> {
    const codec = new HttpUrlEncodingCodec();
   // console.log(codec.encodeValue(value.replace('/', '!')));
    return this.http.get<any[]>(
      this.baseUrl + `user/search/${codec.encodeValue(value.replace('/', '!'))}`
    );
  }
  getProgressNumber()
  {
    return this.progressNumber;
  }
  

  getProgressUsers(): Observable<number> {
    return this.http.get<number>(this.baseUrl + `user/progress/list`);
  }

  /*getUserImg(filename: string): Observable<Blob> {
    return this.http.get(this.baseUrl + 'user/getimg?userId=' + filename, { responseType: 'blob' });
  }*/

  getUserImg(userId: string): Observable<Blob> {
    return this.http.get(`http://localhost:45855/user/getimg?userId=${userId}`, { responseType: 'blob' });
  }


  uploadImage(userId: string, file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('userId', userId);

    return this.http.post<any>('http://localhost:45855/user/addimg', formData);
    //return this.http.post<any>(`${this.baseUrl}/addimg`, formData, { headers: headers });
    
  }
  
  deleteImage(userId: string): Observable<any> {
    //return this.http.post<any>(`${this.baseUrl}/user/deleteimg?userId=${userId}`, null);
    console.log('Méthode deleteImage appelée avec userId:', userId);
    return this.http.delete(`${this.baseUrl}User/deleteimg/`+ userId );
    // return this.http.post<any>("http://localhost:45855/User/deleteimg?userId=",userId);
  }
  

  validateUsers(u: Userpost): Observable<Response> {
    return this.http.post<Response>(this.baseUrl + `user/validate`, u);
  } 
  sendRequest(request: RequestModel): Observable<Response> {
    return this.http.post<Response>(this.baseUrl + `user/sendrequest`, request);
  }

  rejectUsers(u: Userpost): Observable<Response> {
    return this.http.post<Response>(this.baseUrl + `user/reject`, u);
  }

  deleteUsers(u: Userpost): Observable<Response> {
    return this.http.post<Response>(this.baseUrl + `user/delete`, u);
  }
  getAllUsers(pagenumber: number, pagesize: number) {

    return this.http.get<any[]>(this.baseUrl + 'User/get-users?PageNumber=' + pagenumber + '&PageSize=' + pagesize);

  }
  GetApprouvedUsers (){
    return this.http.get<any>(this.baseUrl+ 'User/ApprouvedUsers');
  }
  updateUserInfo(userInfo: UserInfoModel): Observable<Response> {
    return this.http.put<Response>(this.baseUrl + `user/update/info`, userInfo);
  }

  updateEmail(userEmail: EmailUpdateModel): Observable<Response> {
    return this.http.put<Response>(
      this.baseUrl + `user/update/email`,
      userEmail
    );
  }

  updatePassword(userPassword: PasswordUpdateModel): Observable<Response> {
    return this.http.put<Response>(
      this.baseUrl + `user/update/password`,
      userPassword
    );
  }
  
  resetPassword(model: any) {
    return this.http.post(this.baseUrl +'Authenticate/ResetPassword', model);
  }
  

 


  // importation Users  //
  importAsCsv(bankAccountId: number) {

    this.http.get(this.baseUrl + '/csv/' + bankAccountId, { responseType: 'arraybuffer' }).subscribe(res =>
      this.downLoadFile(res, 'text/csv')
    );
  }

  importAsExcel(bankAccountId: number) {
    return this.http.get(this.baseUrl + '/excel/' + bankAccountId, { responseType: 'arraybuffer' }).subscribe(res =>
      this.downLoadFile(res, 'application/vnd.ms-excel ')
    );

  }

  importAsPdf(bankAccountId: number) {
    return this.http.get(this.baseUrl + '/pdf/' + bankAccountId, { responseType: 'arraybuffer' }).subscribe(res =>
      this.downLoadFile(res, 'application/pdf')
    );

  }

  importAllUsersAsCsv() {

    this.http.get(this.baseUrl + '/admin/csv', { responseType: 'arraybuffer' }).subscribe(res =>
      this.downLoadFile(res, 'text/csv')
    );
  }

  importAllUsersAsExcel() {
    return this.http.get(this.baseUrl + '/admin/excel', { responseType: 'arraybuffer' }).subscribe(res =>
      this.downLoadFile(res, 'application/vnd.ms-excel ')
    );

  }

  importAllUsersAsPdf() {
    return this.http.get(this.baseUrl + '/admin/pdf', { responseType: 'arraybuffer' }).subscribe(res =>
      this.downLoadFile(res, 'application/pdf')
    );

  }
  downLoadFile(data: any, type: string) {
    const blob = new Blob([data], { type: type });
    //saveAs(blob, 'Users');
  }


}
