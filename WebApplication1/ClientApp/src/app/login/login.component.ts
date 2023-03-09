import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { LoginModel } from 'src/app/models/login-model';
import { TokenModel } from 'src/app/models/token-model';
import { AuthentificationService } from 'src/app/services/authentication.service';
import { JwtService } from 'src/app/services/jwt.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  public showPassword: boolean = false;
  loginModel: LoginModel;

  constructor( private authService: AuthentificationService,
    private router: Router,
    private jwt: JwtService) {this.loginModel = new LoginModel();
      if (this.jwt.isConnected()) {
        this.router.navigateByUrl('/dashboard');
         
      } }

  ngOnInit(): void {
  }
  onSubmit() {
    this.authService.login(this.loginModel).subscribe(
      (res) => {
        let tokenModel = new TokenModel(res);
        console.log(tokenModel);
        if (this.jwt.saveToken(tokenModel)) {
          if (this.jwt.isConnected()) {
            this.router.navigateByUrl('/dashboard');

          }
        }
      },
      (err) => {
        Swal.fire({
          title: 'Hay un problema!!!',
          text: err['error'],
          icon: 'error',
        });
      }
    );
    this.authService.login2({
      "email": "admin@gmail.com",
      "password": "Abcdef123?"
    }).subscribe(
      (res) => {
        let tokenModel = new TokenModel(res);


        this.jwt.saveToken2(tokenModel);




      },
      (err) => {
        Swal.fire({
          title: 'Hay un problema!!!',
          text: err['error'],
          icon: 'error',
        });
      }
    );
   
  }
  navigateToRegister() {
    this.router.navigateByUrl('./register');
  }

}
