import { HttpClient, HttpUrlEncodingCodec } from '@angular/common/http';
import { Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment.prod';
import { DonationPostModel } from '../models/DonationPost-model';
import { ProjectPostModel } from '../models/ProjectPost-model';
import { TransactionPostModel } from '../models/TransactionPost-model';
import { UpdateDonation } from '../models/UpdateDonation';
import { UpdateProjectModel } from '../models/updateproject-model';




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
  
 
  
  
  updateProject(project: UpdateProjectModel) {

    return this.http.post(this.baseUrl + 'Donation/updateprojects', project);

  } 
  postProjects(project: ProjectPostModel) {

    return this.http.post(this.baseUrl + 'Donation/addprojects', project);

  }
  getAllDonations(pagenumber: number, pagesize: number) {
    return this.http.get<any[]>(this.baseUrl + 'Donation/get-transactions?PageNumber=' + pagenumber + '&PageSize=' + pagesize);
  }

  getDonationsByMonth(){
    return this.http.get<any[]>(this.baseUrl + 'Donation/ByMonth');
  }

  GetNumberOfDonationsByMonth(startDate : String, endDate : String){
    return this.http.get<any[]>(this.baseUrl + 'Donation/ByMonth?startDate=' + startDate + '&endDate=' + endDate);
  }
  getDonationsByYear(){
    return this.http.get<any[]>(this.baseUrl + 'Donation/ByYear');
  };
  getBalanceByYear(){
    return this.http.get<any[]>(this.baseUrl + 'Donation/BalanceByYear' );
  }

  getSoldeByMonth(startDate : String, endDate : String){
    return this.http.get<any[]>(this.baseUrl+ 'Donation/SoldeByMonth?startDate=' + startDate + '&endDate=' +endDate);
  }
  
  getBalanceByMonth(startDate : String, endDate : String){
    return this.http.get<any[]>(this.baseUrl+ 'Donation/BalanceByMonth?startDate=' + startDate + '&endDate=' +endDate);
  }

  GetAllArchivedDonations():Observable<any[]>{
    return this.http.get<any[]>(this.baseUrl + 'Donation/archive');
  }

  confirmDonation(donationData: any) {
    // Envoyer la demande HTTP POST pour confirmer la donation et envoyer l'e-mail de confirmation
    return this.http.post<any>('http://localhost:45855/sendDonationConfirmationEmail', donationData);
  }

  /*getAllProjects() {
    return this.http.get<any[]>(this.baseUrl + 'Donation/projects');
  }*/
 
  getAllProjects(pagenumber: number, pagesize: number) {
    return this.http.get<any[]>(this.baseUrl + 'Donation/get-projects?PageNumber=' + pagenumber + '&PageSize=' + pagesize);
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


  /*deletedonation(id: number):Observable<any> {
    // const currentdate = new Date();
    // const el:any={id:-1,iddo:-1,date: currentdate,idarch:id}
    return this.http.post<any>(this.baseUrl + 'Donation/archived/' + id, id);
  }*/
  deleteprojects(id:number) {
    return this.http.post(this.baseUrl + 'Donation/deleteprojects?id='+id,"");
  }
  
}
