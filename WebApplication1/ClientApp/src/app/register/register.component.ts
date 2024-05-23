import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { RegisterModel } from '../models/register-model';
import { AuthentificationService } from '../services/authentication.service';
import { JwtService } from '../services/jwt.service';
import Swal from 'sweetalert2';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./registeralt.component.css']
})
export class RegisterComponent implements OnInit {
  registerModel:RegisterModel;
  idFiscalFilled: boolean = false;
  cifFilled: boolean = false;
  EntidadFilled : boolean = false;
 
  constructor(private authService: AuthentificationService,
    private router: Router,
    private jwt: JwtService, private translateService: TranslateService) {

      
    this.registerModel = new RegisterModel();
    this.registerModel.name = this.registerModel.FirstName + " " + this.registerModel.LastName;
    this.registerModel.username = "user";
    this.registerModel.socialnumber = "1233";
      
  }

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

  onSubmit() {
    this.registerModel.name = this.registerModel.FirstName + " " + this.registerModel.LastName;

    console.log(this.registerModel);
    this.authService.register(this.registerModel).subscribe(
      (res) => {

        Swal.fire({
          title: this.translateService.instant('user created successfully!'),
          text: this.translateService.instant("you can log in after receiving acceptance by email"),
          icon: 'success',
        });
      },
      (err) => {
        Swal.fire({
          title: this.translateService.instant('There is a problem!!!'),
          text: err['error'],
          icon: 'error',
        });
      }
    );
  }
  onSubmitAdmin() {
    console.log(this.registerModel);
    this.authService.registerAdmin(this.registerModel).subscribe(
      (res) => {

        Swal.fire({
          title: this.translateService.instant('User created successfully!'),
          text: this.translateService.instant("sucess"),
          icon: 'success',
        });
      },
      (err) => {
        Swal.fire({
          title: this.translateService.instant('There is a problem!!!'),
          text: err['error'],
          icon: 'error',
        });
      }
    );
  }

  onIdFiscalChange() {
    this.idFiscalFilled = !!this.registerModel.IdFiscalNiDi;
  }

  onCifChange() {
    this.cifFilled = !!this.registerModel.IdFiscal;
  }

  onEntidadChange() {
    this.EntidadFilled = !!this.registerModel.Entity;
  }



}
