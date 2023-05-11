import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TransactionService } from 'src/app/services/transaction-service';
import { DonationPostModel } from '../models/DonationPost-model';
import { TransactionPostModel } from '../models/TransactionPost-model';
import { JwtService } from '../services/jwt.service';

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
  @ViewChild(PopupLoginComponent)popupLoginComponent: PopupLoginComponent | undefined;
  donation: DonationPostModel;
  
  constructor(private transactionservice: TransactionService, private jwt: JwtService, public dialog: MatDialog ) {
    this.donation = new DonationPostModel();
  
    this.donation.transaction.dateTransaction = new Date();
    this.donation.SocialNumber = "";
  }
  submitDonation() {
    console.log(this.donation)
    this.transactionservice.postTransaction(this.donation).subscribe(
      (res) => {
        Swal.fire({
          title: '¡Operación exitosa!',
          text: "Exitoso",
          icon: 'success',
        });
      },
      (err) => {
        Swal.fire({
          title: 'Hay un problema!!!',
          text:"error" ,
          icon: 'error',
        });
      });
}

  ngOnInit(): void {
  }
  

  openDialog() {
    this.dialog.open(PopupLoginComponent);
    
  }
  


}
