import { Component, ElementRef, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { BankAccountModel } from '../../models/bankAccount-model';
import { BankAccountService } from '../../services/bankaccount-service';
import { JwtService } from '../../services/jwt.service';
import { TransactionService } from '../../services/transaction-service';
import { UserService } from '../../services/user-service.service';

@Component({
  selector: 'app-global',
  templateUrl: './global.component.html',
  styleUrls: ['./global.component.css']
})
export class GlobalComponent implements OnInit {
  user: any;
  donations: any[] = [];
  userId: any;
  donationsCount: any;
  userCount: any;
  bankaccount!: BankAccountModel;
  constructor(private router: Router, private bankservice: BankAccountService, private elementRef: ElementRef, private jwt: JwtService, private userservice: UserService, private transactionservice: TransactionService) {
    this.userId = jwt.getConnectedUserIdcoop();
    this.userservice.getCurrentUser().subscribe(
      (data: any) => {
        this.user = data;
      },
      (err) => {
        this.jwt.removeToken();
        this.router.navigateByUrl('/login');
      });
  
  /*  this.bankservice.getBankAccount(this.userId).subscribe(
      (data: any) => {
        this.bankaccount = data;
      }
    );*/
    this.userservice.getAllUsers(1,10).subscribe(
      (data: any) => {
        this.userCount = data.pagination.totalRecords;
      }
    );
      this.transactionservice.userdonations(0, 5).subscribe(
        (dono: any) => {
          this.donations = dono.response;
          console.log(this.donations);
        });
    this.transactionservice.getAllDonations(0,5).subscribe(
      (dono: any) => {
        this.donationsCount = dono.pagination.totalRecords;
        console.log(this.donationsCount);
      });
    }
 

  ngOnInit(): void {

    var s = document.createElement("script");
    s.type = "text/javascript";
    s.src = "../assets/js/main.js";
    this.elementRef.nativeElement.appendChild(s);

  }
  handleEnum(n: number): String {
    if (n == 0) { return "Progress"; }
    else if (n == 1) {
      return "Approuved";

    } else { return "Rejected"; }

  }


}
