import { Component, OnInit } from '@angular/core';
import { UserService } from '../../services/user-service.service';

@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.css']
})
export class SidebarComponent implements OnInit {
  isAdmin: any;
  constructor(private userservice: UserService) {
    userservice.getCurrentUser().subscribe(
      (user: any) => {
        this.isAdmin = user.isAdmin;
      });
  }

  ngOnInit(): void {
  }

}
