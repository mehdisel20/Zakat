import { Component, OnInit } from '@angular/core';
import { UserService } from '../../services/user-service.service';

@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.css']
})
export class SidebarComponent implements OnInit {
  isAdmin: any;
  isArabic : boolean = false;
  selectedLanguage: string | null = null;
  
  
  constructor(private userservice: UserService) {
    userservice.getCurrentUser().subscribe(
      (user: any) => {
        this.isAdmin = user.isAdmin;
      });

      this.selectedLanguage = localStorage.getItem('lang');
      if( this.selectedLanguage == 'ar'){
        this.isArabic = true;
      }
  }

  ngOnInit(): void {
  }

}
