import { Component, OnInit } from '@angular/core';
import Swal from 'sweetalert2';
import { PasswordUpdateModel } from '../../models/password-update-model';
import { UserInfoModel } from '../../models/user-info-model';
import { JwtService } from '../../services/jwt.service';
import { UserService } from '../../services/user-service.service';
import { DomSanitizer } from '@angular/platform-browser';
import { TranslateService } from '@ngx-translate/core';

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
  imagePath: string = 'assets/img/default-profile-image.jpg';
  imageData: any;
  //imageData: string | ArrayBuffer | null = null;
  constructor(private userservice: UserService, private jwt: JwtService ,  private sanitizer: DomSanitizer,  private translateService: TranslateService) {
    
   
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
              this.imageData = "assets/img/user.jpg";
            } else {
              console.error(error);
            }
          });
      });
  }

  ngOnInit(): void {
    // Récupérer l'ID de l'utilisateur actuel lors du chargement du composant
    this.userservice.getCurrentUser().subscribe(
      (data: any) => {
        if (data && data.id) {
          this.idCurrentUser = data.id;
          console.log("Current user ID:", this.idCurrentUser);
        } else {
          console.error("ID de l'utilisateur non trouvé.");
        }
      },
      (error) => {
        console.error("Erreur lors de la récupération de l'ID utilisateur actuel :", error);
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
      return null;
    }
    return null;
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
//////
  uploadImage() {
    if (!this.selectedFile) {
      console.error('Aucun fichier sélectionné.');
      return;
    }

    this.userservice.uploadImage(this.idCurrentUser, this.selectedFile).subscribe(
      (response) => {
        console.log('Image téléchargée avec succès.'); 
        this.refreshImage();      
      },
      (error) => {
        console.error('Erreur lors de l envoi de l image:', error);
      }
    );

  }

  refreshImage() {
    this.userservice.getUserImg(this.idCurrentUser).subscribe(
      (res) => {
        console.log("Image récupérée avec succès:", res);
        const blobURL = URL.createObjectURL(res);
      this.imageData = this.sanitizer.bypassSecurityTrustUrl(blobURL);
      },
      (error) => {
        console.error('Erreur lors de la récupération de l image:', error);
      }
    );
  }
  

  removeImage() {
   
    const dialogRef = Swal.fire({
      title: this.translateService.instant('Are you sure to delete this image'),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: this.translateService.instant('Yes, delete !'),
      cancelButtonText: this.translateService.instant('Cancel')
    });
    dialogRef.then((result) => {
      if (result.isConfirmed) {
        this.userservice.deleteImage(this.idCurrentUser).subscribe(
          () => {
            console.log('Image supprimée avec succès.');
            this.imageData = null; 
            Swal.fire( 
              this.translateService.instant( 'Deleted successfully'), 
              this.translateService.instant('The image was eliminated exitosely'), 
              'success');
          },
          (error) => {
            console.error('Erreur lors de la suppression de l image:', error);
            Swal.fire(
              this.translateService.instant('A problem has occurred'),
              this.translateService.instant('An error occurs when eliminating the image'), 
              'error');
          }
        );
      }else if(result.dismiss === Swal.DismissReason.cancel) {
        console.log('Suppression de l image annulée.');
      }
    });

        //this.profileImage = null;
  }
  
  onSubmit() {
    console.log(this.userinfo);
    this.userservice.updateUserInfo(this.userinfo).subscribe(
      (res: any) => {
   
        Swal.fire({
          title: this.translateService.instant('Updated successfully'),
          text: res['mensaje'],
          icon: 'success',
        });
      },


      (err) => {
        Swal.fire({
          title: this.translateService.instant('A problem has occurred'),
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
          title: this.translateService.instant('Updated successfully'),
          text: res['mensaje'],
          icon: 'success',
        });
      },


      (err) => {
        Swal.fire({
          title: this.translateService.instant('A problem has occurred'),
          text: err['error'],
          icon: 'error',
        });
      }
    );
  }
   
}
