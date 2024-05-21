import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AuthentificationService } from '../services/authentication.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-forgotpassword',
  templateUrl: './forgotpassword.component.html',
  styleUrls: ['./forgotpassword.component.css']
})
export class ForgotpasswordComponent implements OnInit {

  email : string ='';

  constructor(private route: ActivatedRoute, private authService : AuthentificationService) { }
 

  ngOnInit(): void {
  }

  // onSubmit(){
  //   this.authService.requestPasswordReset(this.email).subscribe(response =>{
  //     console.log(response);
  //   }, (error: any) =>{
  //     console.error(error);
  //   } 
  // )
  // }

  onSubmit() {
    this.authService.requestPasswordReset(this.email).subscribe(
      response => {
        console.log(response);
        
      },
      (error: any) => {
        console.error(error);
        
      }
    );
  }
 

}
