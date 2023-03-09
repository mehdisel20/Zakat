import { Component, OnInit, ElementRef } from '@angular/core';
import { TokenModel } from '../models/token-model';
import { JwtService } from '../services/jwt.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
 

  constructor(private elementRef: ElementRef, private jwt: JwtService) {
    
  }

  ngOnInit(): void {

    var s = document.createElement("script");
    s.type = "text/javascript";
    s.src = "../assets/js/main.js";
    this.elementRef.nativeElement.appendChild(s);
   
  }

}
