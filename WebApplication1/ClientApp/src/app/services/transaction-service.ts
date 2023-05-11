import { HttpClient, HttpUrlEncodingCodec } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment.prod';
import { DonationPostModel } from '../models/DonationPost-model';
import { TransactionPostModel } from '../models/TransactionPost-model';
import { UpdateDonation } from '../models/UpdateDonation';




@Injectable({
  providedIn: 'root',
})
export class TransactionService {
  readonly baseUrl = environment.apiUrl;
  progressNumber: number;

  constructor(private http: HttpClient) {
    this.progressNumber = 0;
  }
  searchTransaction(value: string): Observable<any[]> {
    const codec = new HttpUrlEncodingCodec();
    // console.log(codec.encodeValue(value.replace('/', '!')));
    return this.http.get<any[]>(
      this.baseUrl + `Donation/search/${codec.encodeValue(value.replace('/', '!'))}`
    );
  }
  postTransaction(donation: DonationPostModel) {

    return this.http.post(this.baseUrl + 'Donation/add-transaction', donation);

  }
  getAllDonations(pagenumber: number, pagesize: number) {

    return this.http.get<any[]>(this.baseUrl + 'Donation/get-transactions?PageNumber=' + pagenumber + '&PageSize=' + pagesize);

  }
  validatedonations(u: UpdateDonation) {
    return this.http.post(this.baseUrl + 'Donation/validate', u);
  }
  userdonations(pagenumber: number, pagesize: number) {
    return this.http.get(this.baseUrl + 'Donation/userdonations?PageNumber=' + pagenumber + '&PageSize=' + pagesize);
  }
  rejectdonations(u: UpdateDonation) {
    return this.http.post(this.baseUrl + 'Donation/reject', u);
  }
  deletedonations(u: UpdateDonation) {
    return this.http.post(this.baseUrl + 'Donation/delete', u);
  }


}
