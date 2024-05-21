import { Component, OnInit, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import Swal from 'sweetalert2';
import { TokenModel } from '../../models/token-model';
import { AuthentificationService } from '../../services/authentication.service';
import { JwtService } from '../../services/jwt.service';
import { TranslateService } from '@ngx-translate/core';


@Component({
  selector: 'app-popup-login',
  templateUrl: './popup-login.component.html',
  styleUrls: ['./popup-login.component.css']
})
export class PopupLoginComponent implements OnInit {
  

  constructor(private authService: AuthentificationService,
    private router: Router,
    private jwt: JwtService,
    private translateService: TranslateService)
    { }

  ngOnInit(): void {
  }
  onSubmit() {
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
          title: this.translateService.instant('There is a problem!!!'),
          text: err[this.translateService.instant('error')],
          icon: this.translateService.instant('error'),
        });
      }
    );
  }
}
