import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { RegisterModel } from '../models/register-model';
import { AuthentificationService } from '../services/authentication.service';
import { JwtService } from '../services/jwt.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./registeralt.component.css']
})
export class RegisterComponent implements OnInit {
  registerModel:RegisterModel;
 
  constructor(private authService: AuthentificationService,
    private router: Router,
    private jwt: JwtService) {this.registerModel=new RegisterModel(); 
    this.registerModel.username="user";}

  ngOnInit(): void {

  }
  /*onSubmit(){
  
    this.authService.register(this.registerModel).subscribe(
      (res) => {
       
        Swal.fire({
          title: '¡Usuario creado con éxito!',
          text: "sucess",
          icon: 'success',
        });
      },
      (err) => {
        Swal.fire({
          title: 'Hay un problema!!!',
          text: err['error'],
          icon: 'error',
        });
      }
    );
  }*/

}
