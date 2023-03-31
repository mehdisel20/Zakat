import { Component, ElementRef, OnInit } from '@angular/core';
import { Router } from '@angular/router';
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
  constructor(private router: Router, private elementRef: ElementRef, private jwt: JwtService,private userservice:UserService, private transactionservice: TransactionService) {
    this.userservice.getCurrentUser().subscribe(
      (data: any) => {
        this.user = data;
   }
    );
    this.transactionservice.getAllDonations(1, 10).subscribe(
      (dono: any[]) => {
        this.donations = dono;
        console.log(this.donations);
      });

  }

  ngOnInit(): void {

    var s = document.createElement("script");
    s.type = "text/javascript";
    s.src = "../assets/js/main.js";
    this.elementRef.nativeElement.appendChild(s);






  }


}
