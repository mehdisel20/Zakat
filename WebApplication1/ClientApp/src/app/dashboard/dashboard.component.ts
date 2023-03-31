import { Component, OnInit, ElementRef } from '@angular/core';
import { Router } from '@angular/router';
import { TokenModel } from '../models/token-model';
import { JwtService } from '../services/jwt.service';
import { TransactionService } from '../services/transaction-service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
 
  donations: any[]=[];
  constructor(private router:Router ,private elementRef: ElementRef, private jwt: JwtService, private transactionservice:TransactionService) {
   
   
  }

  ngOnInit(): void {
   
    var s = document.createElement("script");
    s.type = "text/javascript";
    s.src = "../assets/js/main.js";
    this.elementRef.nativeElement.appendChild(s);

   

      

   
  }

}
