import { Component, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import Swal from 'sweetalert2';
import { RequestModel } from '../models/Request-model';
import { UserService } from '../services/user-service.service';

@Component({
  selector: 'app-request',
  templateUrl: './request.component.html',
  styleUrls: ['./request.component.css']
})
export class RequestComponent implements OnInit {
  request: RequestModel = new RequestModel;
  isArabic : boolean = false;
  selectedLanguage: string | null = null; 
 
  constructor(private userservice:UserService,private router:Router) {
    this.selectedLanguage = localStorage.getItem('lang');
    if( this.selectedLanguage == 'ar'){
      this.isArabic = true;
    }
   }

  ngOnInit(): void {
    UserService
  }
  goBack() {
    this.router.navigateByUrl('login');
  }
  submitForm() {
    this.userservice.sendRequest(this.request).subscribe(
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
          text: "error",
          icon: 'error',
        });
      });
   
  }
}
