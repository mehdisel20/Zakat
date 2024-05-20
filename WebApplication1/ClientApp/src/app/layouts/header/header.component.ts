import { Component, OnInit, Inject } from '@angular/core';
import { DOCUMENT } from '@angular/common'
import { JwtService } from 'src/app/services/jwt.service';
import { Router } from '@angular/router';
import { UserService } from '../../services/user-service.service';
import { TranslateService } from '@ngx-translate/core';
import { NotificationService } from 'src/app/services/notification.service';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent implements OnInit {
  name: any;
  Image: any;
  lang: any;
  public selectedLanguage: string | undefined;
  //public notifications: any[] = [];
  notifications: string[] = [];
  public languages = [
    { name: 'English', code: 'en', flag: 'us' },
    { name: 'French', code: 'fr', flag: 'fr' },
    { name: 'German', code: 'de', flag: 'de' },
    { name: 'Spanish', code: 'es', flag: 'es' }
  ];

  isAdmin: any;

  constructor(@Inject(DOCUMENT) private document: Document,
  private router: Router,
    private jwt: JwtService,
    private userservice:UserService,
    private translateService:TranslateService,
    private notificationService: NotificationService,
) {
  userservice.getCurrentUser().subscribe(
    (user: any) => {
      this.isAdmin = user.isAdmin;
    });
  }
 
 
  ngOnInit(): void {
    this.lang = localStorage.getItem('lang') || 'en';
    this.userservice.getCurrentUser().subscribe(
      (user: any) => {
        this.name = user.name;
        this.userservice.getUserImg(user.id).subscribe((data) => {
          this.Image = this.createImageFromBlob(data);
        },
        (error) => {
          if (error.status === 404) {
            this.Image = "assets/img/user.jpg";
          } else {
            console.error(error);
          }
        });
      });
   
    this.notificationService.getNotifications().subscribe(notification => {

      this.notifications.push(notification);
     console.log("notiiif ", this.notifications);
    });
  }
  loadNotifications(): void {
    
  }  


  sidebarToggle()
  {
    //toggle sidebar function
    this.document.body.classList.toggle('toggle-sidebar');
  }
  logout(){
    this.jwt.removeToken();
  } 
  
  createImageFromBlob(image: Blob) {
    const reader = new FileReader();
    reader.addEventListener('load', () => {
      // Convert the blob to base64 string
      this.Image = reader.result;
    }, false);
    if (image) {
      reader.readAsDataURL(image);
    }
  }
  public selectLanguage(language: string): void {
    this.selectedLanguage = language;
    // You can perform additional actions when a language is selected
    console.log('Selected language:', language);
  }

  changeLanguage(lang: any) {
    //const CurrentPath = window.location.pathname;
    //localStorage.setItem('path', CurrentPath);
    localStorage.setItem('lang', lang);
    this.translateService.use(this.lang);
    window.location.reload();

   // window.location.pathname=localStorage.getItem('path')?.toString() ?? " ";
  }

  goToDonationsList(){
    this.router.navigate(['/dashboard/donations']);
  }

  goToUsersList(){
    this.router.navigate(['/dashboard/users']);
  }


}
