import { Component, ElementRef, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Router } from '@angular/router';
import Swal from 'sweetalert2';
import { BankAccountModel } from '../../models/bankAccount-model';
import { ProjectPostModel } from '../../models/ProjectPost-model';
import { UpdateProjectModel } from '../../models/updateproject-model';
import { ProjectaddPopupComponent } from '../../projectadd-popup/projectadd-popup.component';
import { BankAccountService } from '../../services/bankaccount-service';
import { JwtService } from '../../services/jwt.service';
import { TransactionService } from '../../services/transaction-service';
import { UserService } from '../../services/user-service.service';


@Component({
  selector: 'app-global',
  templateUrl: './global.component.html',
  styleUrls: ['./global.component.css']
})
export class GlobalComponent implements OnInit {
  cards = [
    { title: 'Card 1', content: 'Content 1' },
    { title: 'Card 2', content: 'Content 2' },
    { title: 'Card 3', content: 'Content 3' },
    // ... more card objects
  ];
  user: any;
  donations: any[] = [];
  projects: any[] = [];
  userId: any;
  amount!: number;
  projectpost: ProjectPostModel = new ProjectPostModel;
  donationsCount: any;
  breakpoint: any;
  uproject: UpdateProjectModel = new UpdateProjectModel;
  soldeCount: number | undefined;
  userCount: any;
  bankaccount!: BankAccountModel;
  showAmountField !: any;
  constructor(private dialog: MatDialog,private router: Router, private bankservice: BankAccountService, private elementRef: ElementRef, private jwt: JwtService, private userservice: UserService, private transactionservice: TransactionService) {
    this.userId = jwt.getConnectedUserIdcoop();
    this.userservice.getCurrentUser().subscribe(
      (data: any) => {
        this.user = data;
      },
      (err) => {
        this.jwt.removeToken();
        this.router.navigateByUrl('/login');
      });
  
  /*  this.bankservice.getBankAccount(this.userId).subscribe(
      (data: any) => {
        this.bankaccount = data;
      }
    );*/
    this.loadData();
   
    }
 

  ngOnInit(): void {
    this.breakpoint = (window.innerWidth <= 1060) ? 2 : 3; 
    this.breakpoint = (window.innerWidth <= 740) ? 1 : this.breakpoint;


    var s = document.createElement("script");
    s.type = "text/javascript";
    s.src = "../assets/js/main.js";
    this.elementRef.nativeElement.appendChild(s);

   

  }
  loadData() {
    this.transactionservice.getAllProjects().subscribe(
      (data: any) => {
        this.projects = data;
        console.log(data);
      }
    );
    this.userservice.getAllUsers(1, 10).subscribe(
      (data: any) => {
        
        this.userCount = data.pagination.totalRecords;
        console.log("dataaaaa",data);
      }
    );
    this.transactionservice.userdonations(0, 5).subscribe(
      (dono: any) => {
        this.donations = dono.response;
        console.log(this.donations);
      });
    this.transactionservice.getAllDonations(0, 5).subscribe(
      (dono: any) => {
        this.donationsCount = dono.pagination.totalRecords;
        this.soldeCount = dono.pagination.soldeTotal;


      }); }
  onResize(event: any) {
    this.breakpoint = (window.innerWidth <= 1060) ? 2 : 3; 
    this.breakpoint = (window.innerWidth <= 740) ? 1 : this.breakpoint;

 }
  deleteProjects(id: number) {
    this.transactionservice.deleteprojects(id).subscribe(
      (res: any) => {
        this.loadData();
      }, (err) => {
        Swal.fire({
          title: 'Hay un problema!!!',
          text: err.error['message'],
          icon: 'error',
        });
      });
}
  updateProject(id: number) {
    this.uproject.id = id;
    this.transactionservice.updateProject(this.uproject).subscribe(
      (res: any) => {
        this.loadData();

      }, (err) => {
        console.log(err);
        Swal.fire({
          title: 'Hay un problema!!!',
          text: err.error['message'],
          icon: 'error',
        });
      });
    

  }
  showUpdate(id:number) {
    this.showAmountField = id;
  }
  
  openPopup(): void {
    const dialogRef = this.dialog.open(ProjectaddPopupComponent, {
      width: '400px', // Adjust the width as needed
      data: {} // Pass any initial data to the popup if required
    });

    dialogRef.afterClosed().subscribe((result: any) => {
      // Handle the form submission here, result will contain the form data
      if (result) {
        // Perform any necessary actions with the form data
        this.projectpost.Amount = result.amount;
        this.projectpost.Name = result.name;
        this.projectpost.Balance = result.balance;
        this.projectpost.Description = result.description;



        this.transactionservice.postProjects(this.projectpost).subscribe(
          (res: any) => {
            this.loadData();
          }
        );
       
      }
    });
  }

  handleEnum(n: number): String {
    if (n == 0) { return "Progress"; }
    else if (n == 1) {
      return "Approuved";
    } else if (n==2)
    { return "Rejected";
    } else {return "Canceled";}
  }




}
