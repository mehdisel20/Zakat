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
  idCurrentUser : string="";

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
    // Récupérer l'ID de l'utilisateur actuel lors du chargement du composant
    this.userservice.getCurrentUser().subscribe(
      (data: any) => {
        // Vérifier si l'ID de l'utilisateur est disponible
        if (data && data.id) {
          // Assigner l'ID de l'utilisateur à une propriété du composant
          this.idCurrentUser = data.id;
          console.log("Current user ID:", this.idCurrentUser);
        } else {
          console.error("User ID not found.");
        }
      },
      (error) => {
        console.error("Error fetching current user ID:", error);
      }
    );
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
    this.userservice.uploadImage(this.idCurrentUser, this.selectedFile).subscribe(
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
   
    this.userservice.deleteImage(this.idCurrentUser).subscribe(
      () => {
        console.log('Image deleted successfully.');
        // Gérer le cas de succès, par exemple, actualiser l'affichage de l'image
        this.imageData = null; // Réinitialiser les données de l'image dans le composant
      },
      (error) => {
        console.error('Error deleting image:', error);
        // Gérer le cas d'erreur
      }
    );

    //this.profileImage = null;
  }

  /*deleteImage() {
    const userId = this.jwt.getConnectedUserIdcoop();
    if (!userId) {
      console.error('User ID not found.');
      return;
    }
    this.userservice.deleteUserImage(userId).subscribe(
      () => {
        console.log('Image deleted successfully.');
        // Gérer le cas de suppression réussie
      },
      (error) => {
        console.error('Error deleting image:', error);
        // Gérer le cas d'erreur
      }
    );
  }*/
  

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
