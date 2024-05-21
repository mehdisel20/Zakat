import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { LoginModel } from 'src/app/models/login-model';
import { TokenModel } from 'src/app/models/token-model';
import { AuthentificationService } from 'src/app/services/authentication.service';
import { JwtService } from 'src/app/services/jwt.service';
import Swal from 'sweetalert2';
import { LoginModel2 } from '../models/login-model2';
import { TranslateService } from '@ngx-translate/core';


@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./loginalt.component.css']
})
export class LoginComponent implements OnInit {
  public showPassword: boolean = false;
  loginModel: LoginModel;
  loginModel2: LoginModel2;

  constructor(private authService: AuthentificationService,
    private router: Router,
    private jwt: JwtService,
    private translateService: TranslateService) {
    this.loginModel = new LoginModel();
    this.loginModel2 = new LoginModel2();
    if (this.jwt.isConnected()) {
      this.router.navigateByUrl('/dashboard/global');

    }
  }

  ngOnInit(): void {
  }
  onSubmit() {
    this.authService.login(this.loginModel).subscribe(
      (res) => {
        let tokenModel = new TokenModel(res);
        console.log(tokenModel);
        if (this.jwt.saveToken(tokenModel) && this.jwt.isConnected()) {
          this.router.navigateByUrl('/dashboard/global');
        }
      },
      (err) => {
        Swal.fire({
          title: this.translateService.instant('There is a problem!!!'),
          text: err[this.translateService.instant('error')],
          icon: 'error',
        });
      }
    );
   // this.loginModel2.email = "admin@mail.com";
     this.loginModel2.email = this.loginModel.username;
    this.loginModel2.password = this.loginModel.password;

    /*this.authService.login2(this.loginModel2).subscribe(
      (res) => {
        let tokenModel = new TokenModel(res);
        this.jwt.saveToken2(tokenModel);
        console.log(tokenModel);

      },
      (err) => {
        Swal.fire({
          title: 'Hay un problema!!!',
          text: "Ha ocurrido un error de inicio de sesión. Por favor, verifique sus credenciales e intente de nuevo.",
          icon: 'error',
        });
      }
    );*/


  }
  navigateToRegister() {
    this.router.navigateByUrl('./register');
  }

}
