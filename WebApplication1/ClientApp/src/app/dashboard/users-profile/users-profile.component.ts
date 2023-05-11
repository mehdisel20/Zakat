import { Component, OnInit } from '@angular/core';
import Swal from 'sweetalert2';
import { PasswordUpdateModel } from '../../models/password-update-model';
import { UserInfoModel } from '../../models/user-info-model';
import { JwtService } from '../../services/jwt.service';
import { UserService } from '../../services/user-service.service';

@Component({
  selector: 'app-users-profile',
  templateUrl: './users-profile.component.html',
  styleUrls: ['./users-profile.component.css']
})
export class UsersProfileComponent implements OnInit {
  userinfo: UserInfoModel = new UserInfoModel;
  passupdate: PasswordUpdateModel = new PasswordUpdateModel();
  userdetails: any;
  constructor(private userservice: UserService, private jwt: JwtService) {
    
   
    console.log(this.jwt.getConnectedUserIdcoop());
    userservice.getCurrentUser().subscribe(
      (user: any) => {
        this.userdetails = user;
        console.log(this.userdetails);
        this.passupdate.uid = user.id;
        this.userinfo.uid = user.id;
      });
  }

  ngOnInit(): void {
  }
  onSubmit() {
    console.log(this.userinfo);
    this.userservice.updateUserInfo(this.userinfo).subscribe(
      (res: any) => {
   
        Swal.fire({
          title: 'OK!!!',
          text: res['message'],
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
  }
  onSubmit2() {
    this.userservice.updatePassword(this.passupdate).subscribe(
      (res: any) => {

        Swal.fire({
          title: 'OK!!!',
          text: res['message'],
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
  }
   
}
