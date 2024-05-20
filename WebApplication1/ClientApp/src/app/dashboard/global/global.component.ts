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
  filterMode: string = this.translateService.instant('Annee');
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
  
  /*  this.bankservice.getBankAccount(this.userId).subscribe(
      (data: any) => {
        this.bankaccount = data;
      }
    );*/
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
    this.breakpoint = (window.innerWidth <= 740) ? 1 : this.breakpoint;

    /*this.signalRService.startConnection();
    console.log('coneeeeeeeeeeeeexion done');
    this.signalRService.addNotificationListener((user: string, message: string) => {
      console.log("notifffffffffff",`${user}: ${message}`);
    });*/
    /*this.signalRService.startConnection();
    console.log('coneeeeeeeeeeeeexion done');
    var notification;
    this.signalRService.addNotificationListener((user: string, message: string) => {
      notification= `${user}: ${message}`;
      console.log(`${user}: ${message}`);
    });
    console.log('after notiiiiif', notification);
*/



    const userData = await this.userservice.getCurrentUser().toPromise();
    this.user = userData;
    console.log("current user !!!!!!!");
    console.log(this.user);


    /*this.dataSource.paginator = this.paginator;
    this.loadData();*/

    this.initChart();
    this.updateChart();
    
    
  }

  
 
  updateFilterMode() {
    const translationKey = this.filterMode === 'Mois' ? 'Mois' : 'Annee';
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
            label: 'donations',
            data: [],
            borderWidth: 1,
            borderColor : 'green',
            backgroundColor : 'green',
          },
          {
            label: 'Solde ',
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
    if (mode === 'Mois') {
      this.filtrerParMois = true;
    } else {
      this.filtrerParMois = false;
    }
  }


updateChart() {
  if (this.filterMode === 'Mois' && this.startDate && this.endDate) {
      this.transactionservice.GetNumberOfDonationsByMonth(this.formatDate(this.startDate), this.formatDate(this.endDate)).subscribe(
        (dons: any[]) => {
          this.updateGraphData(dons);
        },
        (error) => {
          console.error('Erreur lors de la récupération des données :', error);
        }
      );
    /*this.transactionservice.getSoldeByMonth(this.formatDate(this.startDate), this.formatDate(this.endDate)).subscribe((solde: any[]) => {
      this.updateGraphSolde(solde);
    }); */
    
    this.transactionservice.getBalanceByMonth(this.formatDate(this.startDate), this.formatDate(this.endDate)).subscribe((soldeBalance: any[]) => {
      this.updateGraphSoldeBalance(soldeBalance);
    }); 
    
  } else if (this.filterMode === 'Annee') {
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

    if (this.filterMode === 'Mois' ) {
      labels.push(...data.map(d => {
        const monthNames = ['Jan', 'Fév', 'Mar', 'Avr', 'Mai', 'Juin', 'Juil', 'Août', 'Sep', 'Oct', 'Nov', 'Déc'];
        return monthNames[d.month - 1];
      }));
    } else if (this.filterMode === 'Annee') {
      labels.push(...data.map(d => d.year));
    }

    donations.push(...data.map(d => d.number));

    this.chart.data.labels = labels;
    this.chart.data.datasets[0].data = donations;
    this.chart.update();
  }

  /*updateGraphSolde(data: any[]) {
    const solde = [];
    if (this.filterMode === 'Annee') {
      solde.push(...data.map(d => d.solde));
    }
  
    this.chart.data.datasets[1].data = solde;
    this.chart.update();
  }
*/
 
  
  updateGraphSoldeBalance(data: any[]) {
    const balance = [];
  
    if (this.filterMode === 'Mois') {
      balance.push(...data.map(d => d.balance));
    } else if (this.filterMode === 'Annee') {
      balance.push(...data.map(d => d.balance));
    }
  
    this.chart.data.datasets[1].data = balance;
    this.chart.update();
  }

  loadData() {
    this.isLoading = true;
    /*this.transactionservice.getAllProjects().subscribe(
      (data: any) => {
        this.projects = data;
        console.log(data);
      }
    );*/
  /* this.userservice.getAllUsers(1, 10).subscribe(
      (data: any) => {
        
        //this.userCount = data.pagination.totalRecords;
        
      }
    );*/
   
    this.userservice.GetApprouvedUsers().subscribe(
      (data : any) => {
        console.log('useeeersssssss:', data);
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
        //this.dataSource.data = data.response;
        console.log("dataaaaaa",data);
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


 /* deleteProjects(id: number) {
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
  }*/ 
 /* deleteProjects(id: number) {
    this.transactionservice.deleteprojects(id).subscribe(
      (res: any) => {
        const deletedProjectIndex = this.projects.findIndex(project => project.id === id);
        if (deletedProjectIndex !== -1) {
          this.projects[deletedProjectIndex].isArchived = true; // Marquer le projet comme supprimé
        }
        this.loadData();
      }, (err) => {
        Swal.fire({
          title: 'Hay un problema!!!',
          text: err.error['message'],
          icon: 'error',
        });
      });
  }*/

  deleteProjects(id: number) {
    // Afficher une boîte de dialogue de confirmation
    Swal.fire({
      title: this.translateService.instant('Êtes-vous sûr de vouloir supprimer ce projet ?'),
      text: this.translateService.instant("Cette action est irréversible !"),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6',
      confirmButtonText: this.translateService.instant('Oui, supprimer !'),
      cancelButtonText: this.translateService.instant('Annuler')
    }).then((result) => {
      if (result.isConfirmed) {
        // Si l'utilisateur clique sur "Oui, supprimer", effectuer la suppression
        this.transactionservice.deleteprojects(id).subscribe(
          (res: any) => {
            const deletedProjectIndex = this.projects.findIndex(project => project.id === id);
            if (deletedProjectIndex !== -1) {
              this.projects[deletedProjectIndex].isArchived = true; // Marquer le projet comme supprimé
            }
            this.loadData();
            Swal.fire(
              'Projet supprimé !',
              'Le projet a été supprimé avec succès.',
              'success'
            );
          }, (err) => {
            // En cas d'erreur lors de la suppression, afficher un message d'erreur
            Swal.fire({
              title: 'Erreur',
              text: err.error['message'],
              icon: 'error',
            });
          }
        );
      }
    });
  }
  
 /* updateProject(id: number) {
    this.uproject.id = id;
    const difference = this.uproject.balance - this.projects.find(p => p.id === id)?.balance;

    if (this.soldeCount !== undefined  && ((this.soldeCount> difference) || (this.soldeCount == difference))) {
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
    }else{
      Swal.fire({
        title: 'Solde insuffisant',
        text: 'Votre solde est insuffisant pour effectuer cette opération.',
        icon: 'error',
      });
    }
  }*/

  updateProject(id: number) {
    this.uproject.id = id;
    const difference = this.uproject.balance - this.projects.find(p => p.id === id)?.balance;

    if (this.soldeCount !== undefined && ((this.soldeCount > difference) || (this.soldeCount == difference))) {
        // Afficher une boîte de dialogue de confirmation
        Swal.fire({
            title: this.translateService.instant('Êtes-vous sûr de vouloir mettre à jour ce projet ?'),
            text: this.translateService.instant("Cette action peut modifier les détails du projet."),
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: this.translateService.instant('Oui, mettre à jour !'),
            cancelButtonText: this.translateService.instant('Annuler')
        }).then((result) => {
            if (result.isConfirmed) {
                this.transactionservice.updateProject(this.uproject).subscribe(
                    (res: any) => {
                        this.loadData();
                        Swal.fire(
                            'Projet mis à jour !',
                            'Le projet a été mis à jour avec succès.',
                            'success'
                        );
                    }, (err) => {
                        console.log(err);
                        Swal.fire({
                            title: 'Erreur',
                            text: err.error['message'],
                            icon: 'error',
                        });
                    });
            }
        });
    } else {
        Swal.fire({
            title: 'Solde insuffisant',
            text: 'Votre solde est insuffisant pour effectuer cette opération.',
            icon: 'error',
        });
    }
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

        if(this.projectpost.Amount > this.projectpost.Balance){
          if (this.soldeCount !== undefined && ((this.soldeCount >this.projectpost.Balance )|| (this.soldeCount == this.projectpost.Balance) )) {
            // Si le solde est suffisant, effectuez l'appel API pour ajouter le projet
            this.transactionservice.postProjects(this.projectpost).subscribe(
              (res: any) => {
                this.loadData();
              },
              (err) => {
                console.error(err);
                Swal.fire({
                  title: 'Erreur',
                  text: err.error['message'],
                  icon: 'error',
                });
              }
            );
          } else {
            Swal.fire({
              title: 'Solde insuffisant',
              text: 'Votre solde est insuffisant pour effectuer cette opération.',
              icon: 'error',
            });
          }
        }
        else{
          Swal.fire({
            title: 'Objectif dépassé ',
            text: 'Objectif dépassé ', 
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
