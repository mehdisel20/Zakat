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
  selectedFile!: File ;
  profileImage!: string | ArrayBuffer | null;

  imageData: any;

  constructor(private userservice: UserService, private jwt: JwtService) {
    
   
    console.log(this.jwt.getConnectedUserIdcoop());
    userservice.getCurrentUser().subscribe(
      (user: any) => {
        this.userdetails = user;
        console.log(this.userdetails);
        this.passupdate.uid = user.id;
        this.userinfo.uid = user.id;
        this.userservice.getUserImg(this.userinfo.uid).subscribe((data) => {
          this.imageData = this.createImageFromBlob(data);
        },
          (error) => {
            if (error.status === 404) {
              // Handle the case where no image is found (404 response)
              this.imageData = "assets/img/user.jpg";
            } else {
              // Handle other errors
              console.error(error);
            }
          });
      });
  }

  ngOnInit(): void {
    
    
  } 
  createImageFromBlob(image: Blob) {
    const reader = new FileReader();
    reader.addEventListener('load', () => {
      // Convert the blob to base64 string
      this.imageData = reader.result;
    }, false);
    if (image) {
      reader.readAsDataURL(image);
    }
  }
  onFileSelected(event: any) {
    this.selectedFile = event.target.files[0];
    if (this.selectedFile) {
      const reader = new FileReader();
      reader.readAsDataURL(this.selectedFile);
      reader.onload = () => {
        this.profileImage = reader.result;
      };
    }
  }

  uploadImage() {
    this.userservice.uploadImage("6681e700-62c9-49af-81c9-c72987e416f6", this.selectedFile).subscribe(
      () => {
        console.log('Image uploaded successfully.');
        // Handle success case
      },
      (error) => {
        console.error('Error uploading image:', error);
        // Handle error case
      }
    );
  }

  
  removeImage() {
   
    this.profileImage = null;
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
