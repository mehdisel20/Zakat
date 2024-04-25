import { Component } from '@angular/core';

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
    { name: 'German', code: 'de', flag: 'de' },
    { name: 'Spanish', code: 'es', flag: 'es' }
  ];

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
}
