import { AfterViewInit, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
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
//import { Chart } from 'chart.js';
import * as ApexCharts from 'apexcharts';
import Chart from 'chart.js/auto';
import { TranslateService } from '@ngx-translate/core';
import {MatDatepickerModule} from '@angular/material/datepicker';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { MatTableDataSource } from '@angular/material/table';







@Component({
  selector: 'app-global',
  templateUrl: './global.component.html',
  styleUrls: ['./global.component.css']
})
export class GlobalComponent implements OnInit {
[x: string]: any;

 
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
// ********** Chart ****************
  dateTransaction : any[] = []; 
  donationsByMonth : any[] = [];
  
  chart : any ;
  title = 'ng-chart';
  filterMode: string = this.translateService.instant('Year');
  filtrerParMois: boolean = false;
  startDate: Date = new Date();
  endDate: Date = new Date();

  isAdmin: any;
  @ViewChild(MatPaginator)paginator!: MatPaginator;
  isLoading = false;
  totalRows = 0;
  pageSize = 5;
  currentPage = 0;
  pageSizeOptions: number[] = [5, 10, 25, 100];
  dataSource: MatTableDataSource<any> = new MatTableDataSource();
  public showAmountField2: number | null = null;
  isArabic : boolean = false;
  selectedLanguage: string | null = null; 
 
  constructor(private dialog: MatDialog,private router: Router, private bankservice: BankAccountService, private elementRef: ElementRef, private jwt: JwtService, private userservice: UserService, private transactionservice: TransactionService , private translateService: TranslateService) {

    this.userId = jwt.getConnectedUserIdcoop();
    this.userservice.getCurrentUser().subscribe(
      (data: any) => {
        this.user = data;
      },
      (err) => {
        this.jwt.removeToken();
        this.router.navigateByUrl('/login');
      });

    userservice.getCurrentUser().subscribe(
      (user: any) => {
        this.isAdmin = user.isAdmin;
      });
      
    this.loadData();
    this.updateFilterMode();

    this.selectedLanguage = localStorage.getItem('lang');
    if( this.selectedLanguage == 'ar'){
      this.isArabic = true;
    }
   
    }

    

  async ngOnInit(): Promise<void> {
    this.breakpoint = (window.innerWidth <= 1060) ? 2 : 3; 
    this.breakpoint = (window.innerWidth <= 740) ? 1 : this.breakpoint

    const userData = await this.userservice.getCurrentUser().toPromise();
    this.user = userData;
    console.log(this.user);

    this.initChart();
    this.updateChart();
    
    
  }

  
 
  updateFilterMode() {
    const translationKey = this.filterMode === 'Month' ? 'Month' : 'Year';
    this.filterMode = this.translateService.instant(translationKey);
  }

  updateDates(): void {
    this.updateChart();
  }
  

  formatDate(date: Date): string {
    const year = date.getFullYear();
    const month = (date.getMonth() + 1).toString().padStart(2, '0'); 
    const day = date.getDate().toString().padStart(2, '0'); 
    return `${year}-${month}-${day}`;
  }

  
  initChart() {
    this.chart = new Chart('canvas', {
      type: 'line',
      data: {
        labels: [],
        datasets: [
          {
            label: this.translateService.instant('donations'),
            data: [],
            borderWidth: 1,
            borderColor : 'green',
            backgroundColor : 'green',
          },
          {
            label: this.translateService.instant('Balance'),
            data: [],
            borderWidth: 1,
            borderColor : '#F33810',
            backgroundColor: 'rgb(205, 92, 92)',
            
          }
        ],
      },
      options: {
        scales: {
          x: {
            grid: {
              display: false
            }
          },
          y: {
            grid: {
              display: true
            },
            beginAtZero: true,
          },
        },
      },
    });

  }


  setFilterMode(mode: string) {
    this.filterMode = mode;
    this.updateChart();
    if (mode === 'Month') {
      this.filtrerParMois = true;
    } else {
      this.filtrerParMois = false;
    }
  }


updateChart() {
  if (this.filterMode === 'Month' && this.startDate && this.endDate) {
      this.transactionservice.GetNumberOfDonationsByMonth(this.formatDate(this.startDate), this.formatDate(this.endDate)).subscribe(
        (dons: any[]) => {
          this.updateGraphData(dons);
        },
        (error) => {
          console.error('Erreur lors de la récupération des données :', error);
        }
      );

    this.transactionservice.getBalanceByMonth(this.formatDate(this.startDate), this.formatDate(this.endDate)).subscribe((soldeBalance: any[]) => {
      this.updateGraphSoldeBalance(soldeBalance);
    }); 
    
  } else if (this.filterMode === 'Year') {
    this.transactionservice.getDonationsByYear().subscribe((dons: any[]) => {
      this.updateGraphData(dons);
    });
    this.transactionservice.getBalanceByYear().subscribe((solde: any[]) => {
      this.updateGraphSoldeBalance(solde);
    });
  }
}



  updateGraphData(data: any[]) {
    const labels = [];
    const donations = [];

    if (this.filterMode === 'Month' ) {
      labels.push(...data.map(d => {
        const monthNames = [this.translateService.instant('Jan'),
        this.translateService.instant('Fév'),
        this.translateService.instant('Mar'),
        this.translateService.instant('Avr'),
        this.translateService.instant('Mai'),
        this.translateService.instant('Juin'),
        this.translateService.instant('Juil'), 
        this.translateService.instant('Août'),
        this.translateService.instant('Sep'),
        this.translateService.instant('Oct'),
        this.translateService.instant('Nov'),
        this.translateService.instant('Déc')];
        return monthNames[d.month - 1];
      }));
    } else if (this.filterMode === 'Year') {
      labels.push(...data.map(d => d.year));
    }

    donations.push(...data.map(d => d.number));

    this.chart.data.labels = labels;
    this.chart.data.datasets[0].data = donations;
    this.chart.update();
  }
 
  
  updateGraphSoldeBalance(data: any[]) {
    const balance = [];
  
    if (this.filterMode === 'Month') {
      balance.push(...data.map(d => d.balance));
    } else if (this.filterMode === 'Year') {
      balance.push(...data.map(d => d.balance));
    }
  
    this.chart.data.datasets[1].data = balance;
    this.chart.update();
  }

  loadData() {
    this.isLoading = true;
   
    this.userservice.GetApprouvedUsers().subscribe(
      (data : any) => {
        this.userCount = data;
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
      }); 

    this.transactionservice.getAllProjects(this.currentPage, this.pageSize).subscribe(
      (data:any) => {
        console.log(data);
        this.projects = data.response;
        this.totalRows= data.pagination.totalRecords;
        console.log(this.projects);
       
      }
    );
    
    this.isLoading = false;
    
    }
    pageChanged(event: PageEvent) {
      console.log({ event });
      this.pageSize = event.pageSize;
      this.currentPage = event.pageIndex;
      this.loadData();
    }
  onResize(event: any) {
    this.breakpoint = (window.innerWidth <= 1060) ? 2 : 3; 
    this.breakpoint = (window.innerWidth <= 740) ? 1 : this.breakpoint;
 }

  deleteProjects(id: number) {
    // Afficher une boîte de dialogue de confirmation
    Swal.fire({
      title: this.translateService.instant('Are you sure  to delete this project?'),
      text: this.translateService.instant("This action is irreversible !"),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6',
      confirmButtonText: this.translateService.instant('Yes, delete !'),
      cancelButtonText: this.translateService.instant('Cancel')
    }).then((result) => {
      if (result.isConfirmed) {
        this.transactionservice.deleteprojects(id).subscribe(
          (res: any) => {
            const deletedProjectIndex = this.projects.findIndex(project => project.id === id);
            if (deletedProjectIndex !== -1) {
              this.projects[deletedProjectIndex].isArchived = true; 
            }
            this.loadData();
            Swal.fire(
              this.translateService.instant('Deleted successfully'),
              this.translateService.instant('Project deleted successfully'),
              'success'
            );
          }, (err) => {
            Swal.fire({
              title: this.translateService.instant('A problem has occurred'),
              text: err.error['message'],
              icon: 'error',
            });
          }
        );
      }
    });
  }


  updateProject(id: number) {
    this.uproject.id = id;
    const difference = this.uproject.balance - this.projects.find(p => p.id === id)?.balance;

    if (this.soldeCount !== undefined && ((this.soldeCount > difference) || (this.soldeCount == difference))) {
        
        Swal.fire({
            title: this.translateService.instant('Are you sure to update this project?'),
            text: this.translateService.instant("This action can modify project details."),
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: this.translateService.instant('Yes, update!'),
            cancelButtonText: this.translateService.instant('Cancel')
        }).then((result) => {
            if (result.isConfirmed) {
                this.transactionservice.updateProject(this.uproject).subscribe(
                    (res: any) => {
                        this.loadData();
                        Swal.fire(
                          this.translateService.instant('Updated successfully'),
                          this.translateService.instant('Project updated successfully'),
                            'success'
                        );
                    }, (err) => {
                        console.log(err);
                        Swal.fire({
                            title: this.translateService.instant('A problem has occurred'),
                            text: err.error['message'],
                            icon: 'error',
                        });
                    });
            }
        });
    } else {
        Swal.fire({
            title: this.translateService.instant('Insufficient balance'),
            text: this.translateService.instant('Your balance is insufficient to carry out this operation.'),
            icon: 'error',
        });
    }
}

  showUpdate(id:number) {
    this.showAmountField = id;
  }
  
  openPopup(): void {
    const dialogRef = this.dialog.open(ProjectaddPopupComponent, {
      width: '400px',
      data: {} 
    });

    dialogRef.afterClosed().subscribe((result: any) => {
      if (result) {
        this.projectpost.Amount = result.amount;
        this.projectpost.Name = result.name;
        this.projectpost.Balance = result.balance;
        this.projectpost.Description = result.description;

        if(this.projectpost.Amount > this.projectpost.Balance){
          if (this.soldeCount !== undefined && ((this.soldeCount >this.projectpost.Balance )|| (this.soldeCount == this.projectpost.Balance) )) {
            this.transactionservice.postProjects(this.projectpost).subscribe(
              (res: any) => {
                this.loadData();
              },
              (err) => {
                console.error(err);
                Swal.fire({
                  title: this.translateService.instant('A problem has occurred'),
                  text: err.error['message'],
                  icon: 'error',
                });
              }
            );
          } else {
            Swal.fire({
              title: this.translateService.instant('Insufficient balance'),
              text: this.translateService.instant('Your balance is insufficient to carry out this operation.'),
              icon: 'error',
            });
          }
        }
        else{
          Swal.fire({
            title: this.translateService.instant('Objective exceeded'),
            text:this.translateService.instant( 'Objective exceeded'), 
            icon: 'error',
          });
        }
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

  toggleEditMode(projectId: number) {
    // Si le champ est déjà en cours d'édition pour ce projet, le désactiver
    if (this.showAmountField === projectId) {
      this.showAmountField = null;
    } else {
      // Sinon, activer l'édition pour ce projet
      this.showAmountField = projectId;
    }
  }
  


}
