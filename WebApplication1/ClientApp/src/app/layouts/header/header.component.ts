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
  constructor(@Inject(DOCUMENT) private document: Document,
  private router: Router,
    private jwt: JwtService,private userservice:UserService) {
   userservice.getCurrentUser().subscribe(
    (user: any) => {
      this.name = user.name;
     });
   
    console.log("sadsad" + this.name);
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
   

  }
}
