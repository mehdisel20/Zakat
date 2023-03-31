import {HttpClient} from '@angular/common/http';
import {Injectable} from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment.prod';




@Injectable({
  providedIn: 'root',
})
export class UserService {
  readonly baseUrl = environment.apiUrl;
  progressNumber : number;

  constructor(private http: HttpClient) {
    this.progressNumber = 0;
  }
  getCurrentUser() { return this.http.get(this.baseUrl + 'User/current-user'); }
  setProgressNumber(count: number)
  {
    this.progressNumber = count;
  }
  getProgressNumber()
  {
    return this.progressNumber;
  }
  

  getProgressUsers(): Observable<number> {
    return this.http.get<number>(this.baseUrl + `user/progress/list`);
  }

  

  

  validateUsers(userList: Array<string>): Observable<Response> {
    return this.http.post<Response>(this.baseUrl + `user/validate`, userList);
  }

  rejectUsers(userList: Array<string>): Observable<Response> {
    return this.http.post<Response>(this.baseUrl + `user/reject`, userList);
  }

  deleteUsers(userList: Array<string>): Observable<Response> {
    return this.http.post<Response>(this.baseUrl + `user/delete`, userList);
  }
  getAllUsers(pagenumber: number, pagesize: number) {

    return this.http.get<any[]>(this.baseUrl + 'User/get-users?PageNumber=' + pagenumber + '&PageSize=' + pagesize);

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
