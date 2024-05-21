import { Component, OnInit } from '@angular/core';
import { trigger, state, style, animate, transition } from '@angular/animations';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-accueil',
  templateUrl: './accueil.component.html',
  styleUrls: ['./accueil.component.css'],
  animations: [
    trigger('fadeInOut', [
      state('in', style({ opacity: 1 })),
      transition(':enter', [
        style({ opacity: 0 }),
        animate(600)
      ]),
      transition(':leave',
        animate(100, style({ opacity: 0 })))
    ])
  ]
})
export class AccueilComponent implements OnInit {
  
  hiddenContentVisible: boolean = false;
  buttonText: string = this.translateService.instant("Learn More");

  isArabic : boolean = false;
  selectedLanguage: string | null = null; 

  constructor( private router: Router , private translateService: TranslateService) { 
    this.selectedLanguage = localStorage.getItem('lang');
    if( this.selectedLanguage == 'ar'){
      this.isArabic = true;
    }
  }

  ngOnInit(): void {
    
  }

  toggleHiddenContent() {
    this.hiddenContentVisible = !this.hiddenContentVisible;
    this.buttonText = this.hiddenContentVisible ? this.translateService.instant("Show Less") : this.translateService.instant("Learn More");
  }

}
