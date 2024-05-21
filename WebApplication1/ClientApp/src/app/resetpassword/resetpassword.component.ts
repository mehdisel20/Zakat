import { Component, Input, OnInit } from '@angular/core';
import { AuthentificationService } from '../services/authentication.service';
import { ActivatedRoute , Route, Router } from '@angular/router';
import { UserService } from '../services/user-service.service';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { HttpUrlEncodingCodec } from '@angular/common/http';
import Swal from 'sweetalert2';



@Component({
  selector: 'app-resetpassword',
  templateUrl: './resetpassword.component.html',
  styleUrls: ['./resetpassword.component.css']
})
export class ResetpasswordComponent implements OnInit {



  responsedata: any;
  @Input() email: any; 
  constructor( private Route:ActivatedRoute ,private route: Router, private authService : AuthentificationService, private userService: UserService) { }

  ResetPass = new FormGroup({
    newpassword: new FormControl('', Validators.required),
    token: new FormControl('', Validators.required),
    email: new FormControl('', Validators.required),
  }
);
  ngOnInit(): void {
    console.log("uuurrrl22",this.Route.url);
  }

  ResetPassword(){

    //console.log("uuurrrlll",this.route.url);
    console.log("uuurrrl22",this.Route.snapshot.queryParams['email']);
    // this.ResetPass.patchValue({
    //   userid: this.userService.GetId(),
    // });

    const emailfromurl = this.Route.snapshot.queryParams['email'];
    const tokenfromurl = this.Route.snapshot.queryParams['token'];

    //const emailfromurl = this.route.url.split('email=')[1].split('&token=')[0];
    const codec = new HttpUrlEncodingCodec();

    //const tokenfromurl = this.route.url.split('email=')[1].split('&token=')[1];
    const decodedtoken = codec.decodeValue(tokenfromurl).replace(/ /g, "+");



    this.ResetPass.patchValue({
      email: emailfromurl,
     token:decodedtoken
    });
    console.log("valuee:::", this.ResetPass.value);

    if(this.ResetPass.valid){
      
      this.userService.resetPassword(this.ResetPass.value).subscribe(result => {
        if (result != null) {
          console.log("s");
          this.responsedata = result;
          
          Swal.fire({
            title: 'Succès',
            text: 'Votre mot de passe a été réinitialisé avec succès.',
            icon: 'success',
            confirmButtonText: 'OK'
          }).then(() => {
            // Rediriger vers la page de login après avoir fermé l'alerte
            this.route.navigate(['login']);
          });

        }
      }); 
    }




  }

}
