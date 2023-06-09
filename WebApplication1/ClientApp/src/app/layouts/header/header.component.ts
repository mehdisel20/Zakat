import { Component, OnInit, Inject } from '@angular/core';
import { DOCUMENT } from '@angular/common'
import { JwtService } from 'src/app/services/jwt.service';
import { Router } from '@angular/router';
import { UserService } from '../../services/user-service.service';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent implements OnInit {
  name: any;
  Image: any;
  constructor(@Inject(DOCUMENT) private document: Document,
  private router: Router,
    private jwt: JwtService,private userservice:UserService) {
   userservice.getCurrentUser().subscribe(
    (user: any) => {
       this.name = user.name;
       this.userservice.getUserImg(user.id).subscribe((data) => {
         this.Image = this.createImageFromBlob(data);
       },
         (error) => {
           if (error.status === 404) {
             // Handle the case where no image is found (404 response)
             this.Image = "assets/img/user.jpg";
           } else {
             // Handle other errors
             console.error(error);
           }
         });
     });
    
   
  }

  ngOnInit(): void {

  }
  sidebarToggle()
  {
    //toggle sidebar function
    this.document.body.classList.toggle('toggle-sidebar');
  }
  logout(){
    this.jwt.removeToken();
  } createImageFromBlob(image: Blob) {
    const reader = new FileReader();
    reader.addEventListener('load', () => {
      // Convert the blob to base64 string
      this.Image = reader.result;
    }, false);
    if (image) {
      reader.readAsDataURL(image);
    }
  }
}
