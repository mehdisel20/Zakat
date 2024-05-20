import { Component, OnInit, ElementRef } from '@angular/core';
import { Router } from '@angular/router';
import { TokenModel } from '../models/token-model';
import { JwtService } from '../services/jwt.service';
import { TransactionService } from '../services/transaction-service';
import { UserService } from '../services/user-service.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
 
  donations: any[]=[];
  isArabic : boolean = false;
  selectedLanguage: string | null = null; 


  constructor(private router: Router, private userservice: UserService ,private elementRef: ElementRef, private jwt: JwtService, private transactionservice:TransactionService) {
    this.userservice.getCurrentUser().subscribe(
      (data: any) => {
        
      },
      (err) => {
        this.jwt.removeToken();
        this.router.navigateByUrl('/login');
      });
   

      this.selectedLanguage = localStorage.getItem('lang');
    if( this.selectedLanguage == 'ar'){
      this.isArabic = true;
    }

  }

  ngOnInit(): void {
    var s = document.createElement("script");
    s.type = "text/javascript";
    s.src = "../assets/js/main.js";
    this.elementRef.nativeElement.appendChild(s);
  }
}
