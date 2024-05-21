import { Component, HostListener } from '@angular/core';

import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'nav-item',
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent {

  lang: any;
  public selectedLanguage: string | undefined;

  public languages = [
    { name: 'English', code: 'en', flag: 'us' },
    { name: 'French', code: 'fr', flag: 'fr' },
    { name: 'Arabic', code: 'ar', flag: 'ma' },
    { name: 'Spanish', code: 'es', flag: 'es' }
  ];
  isNavbarFixed: boolean = false;

  

  constructor(private translateService:TranslateService){

  }


  ngOnInit(): void {
    this.lang = localStorage.getItem('lang') || 'en';
  }

  
  changeLanguage(lang: any) {
    localStorage.setItem('lang', lang);
    this.translateService.use(this.lang);
    window.location.reload();

  }

  @HostListener('window:scroll', [])
  onWindowScroll() {
    const offset = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0;
    this.isNavbarFixed = offset >  0; // Vous pouvez ajuster ce nombre selon votre besoin
  }
}
