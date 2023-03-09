import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment.prod';
import { DonationPostModel } from '../models/DonationPost-model';
import { TransactionPostModel } from '../models/TransactionPost-model';




@Injectable({
  providedIn: 'root',
})
export class TransactionService {
  readonly baseUrl = environment.apiUrl;
  progressNumber: number;

  constructor(private http: HttpClient) {
    this.progressNumber = 0;
  }

  postTransaction(transaction: TransactionPostModel) {
    
    return this.http.post(this.baseUrl +'Donation/add-transcation', transaction);

  }
  
 
}
