import { Component, OnInit, ViewChild ,  EventEmitter, Output  } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TransactionService } from 'src/app/services/transaction-service';
import { DonationPostModel } from '../models/DonationPost-model';
import { TransactionPostModel } from '../models/TransactionPost-model';
import { JwtService } from '../services/jwt.service';
import { ActivatedRoute, Router } from '@angular/router';

import { PopupLoginComponent } from './popup-login/popup-login.component';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatButtonModule } from '@angular/material/button';
import Swal from 'sweetalert2';



@Component({
  selector: 'app-donation',
  templateUrl: './donation.component.html',
  styleUrls: ['./donation.component.css']
})
export class DonationComponent implements OnInit {

  showPaymentForm: boolean = false; 
  
  
  @ViewChild(PopupLoginComponent)popupLoginComponent: PopupLoginComponent | undefined;
  donation!: DonationPostModel;
  
  constructor(private transactionservice: TransactionService, private jwt: JwtService, public dialog: MatDialog, private router: Router) {
    
  
    
    
  }
  submitDonation() {
    const amount = this.donation.transaction.amount;
    this.showPaymentForm = true;
    console.log("date"+this.donation.transaction.dateTransaction)


   }
  
  ngOnInit(): void {
    this.donation = new DonationPostModel();
    this.donation.SocialNumber = "";
    this.donation.transaction.dateTransaction = new Date();
    this.donation.transaction.currency="eur";
    
    console.log("myDate = "+this.donation.transaction.dateTransaction)
  }

  openDialog() {
    this.dialog.open(PopupLoginComponent);
    
  }

}
