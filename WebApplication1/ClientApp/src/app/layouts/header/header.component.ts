import { Component, OnInit, Inject } from '@angular/core';
import { DOCUMENT } from '@angular/common'
import { JwtService } from 'src/app/services/jwt.service';
import { Router } from '@angular/router';
import { UserService } from '../../services/user-service.service';
import { TranslateService } from '@ngx-translate/core';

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

  public languages = [
    { name: 'English', code: 'en', flag: 'us' },
    { name: 'French', code: 'fr', flag: 'fr' },
    { name: 'German', code: 'de', flag: 'de' },
    { name: 'Spanish', code: 'es', flag: 'es' }
  ];
  constructor(@Inject(DOCUMENT) private document: Document,
  private router: Router,
    private jwt: JwtService,private userservice:UserService , private translateService:TranslateService) {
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
    this.lang = localStorage.getItem('lang') || 'en';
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
}


/*
import { Component, OnInit } from '@angular/core';
import { AuthentificationService } from 'src/app/services/authentication.service';

export interface DialogData {
  animal: string;
}

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent implements OnInit {
  lang: any;
  public selectedLanguage: string | undefined;

  public languages = [
    { name: 'English', code: 'en', flag: 'us' },
    { name: 'French', code: 'fr', flag: 'fr' },
    { name: 'German', code: 'de', flag: 'de' },
    { name: 'Spanish', code: 'es', flag: 'es' }
  ];
  constructor( private authentificationService: AuthentificationService) {
  }
  ngOnInit() {
    this.lang = localStorage.getItem('lang') || 'en';
  }
  onEdit() {
    window.scrollTo(0, 0);
  }

  isLoggedIn(): boolean {
    return this.authentificationService.IsLoggedIn();
  }
  public selectLanguage(language: string): void {
    this.selectedLanguage = language;
    // You can perform additional actions when a language is selected
    console.log('Selected language:', language);
  }
  changeLanguage(lang: any) {
    localStorage.setItem('lang', lang);
    window.location.reload();
  }
}
*/