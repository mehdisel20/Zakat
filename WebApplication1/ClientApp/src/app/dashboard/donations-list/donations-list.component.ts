import { Component, Inject, OnInit, ViewChild } from '@angular/core';
import { JwtService } from '../../services/jwt.service';
import { TransactionService } from '../../services/transaction-service';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { MatDialog, MatDialogConfig, MAT_DIALOG_DATA } from '@angular/material/dialog';
import Swal from 'sweetalert2';
import { UserService } from '../../services/user-service.service';
import { UpdateDonation } from '../../models/UpdateDonation';
import { UserDetailsComponent } from './user-details/user-details.component';

import { TranslateService } from '@ngx-translate/core';

export interface DialogData {
  name: string,
country:string

}


const COLUMNS_SCHEMA = [
  {
    key: 'isSelected',
    type: 'isSelected',
    label: '',
  },
  {
    key: 'dateTransaction',
    type: 'date',
    label: 'Fecha',

  },
  {
    key: 'user',
    type: 'objectname',
    label: 'Nombre completo',
  },
  {
    key: 'objectsocio',
    type: 'objectsocio',
    label: 'Número de socio CoopHalal',
  },
  /*{
    key: 'senderAccount',
    type: 'text',
    label: 'Cuenta bancaria',
  },
  
  {
    key: 'projectInfo',
    type: 'text',
    label: 'Proyecto',
  },*/
 
  {
    key: 'amount',
    type: 'number',
    label: 'Cantidad',
  },

  {
    key: 'status',
    type: 'enum',
    label: 'Estado',
  },

  {
    key: 'reference',
    type: 'text',
    label: 'referencia',
  },

  {
    key: 'isEdit',
    type: 'isEdit',
    label: '',
  },
];
@Component({
  selector: 'app-donations-list',
  templateUrl: './donations-list.component.html',
  styleUrls: ['./donations-list.component.css']
})
export class DonationsListComponent {
  @ViewChild(UserDetailsComponent) userDetailsComponent: UserDetailsComponent | undefined;
  displayedColumns: string[] = COLUMNS_SCHEMA.map((col) => col.key);

  columnsSchema: any = COLUMNS_SCHEMA;
  @ViewChild(MatPaginator)
  paginator!: MatPaginator;
  donations: any[] = [];
  isLoading = false;
  totalRows = 0;
  pageSize = 5;
  currentPage = 0;
  pageSizeOptions: number[] = [5,10, 25, 100];
  dataSource: MatTableDataSource<any> = new MatTableDataSource();
  user: any;

  update: UpdateDonation;
  isArabic : boolean = false;

  selectedLanguage: string | null = null; 
  searchReference: string = '';

  constructor(private transactionservice: TransactionService, private jwt: JwtService, public dialog: MatDialog, userservice: UserService , private translateService: TranslateService) {
    this.update = new UpdateDonation();
   // this.update.token = this.jwt.getTokencoop();
   // this.update.token = "";
    userservice.getCurrentUser().subscribe(
      (user: any) => {
        this.user = user;
        console.log("hereeeee");
        console.log(this.user);
        if (this.user.isAdmin) {
          this.loadData();
        } else { this.loadUserdata(); }
      });
      this.selectedLanguage = localStorage.getItem('lang');
      if( this.selectedLanguage == 'ar'){
        this.isArabic = true;
      }
  }

  loadData() {
    this.isLoading = true;
    this.transactionservice.getAllDonations(this.currentPage, this.pageSize).subscribe(
      (data: any) => {
        this.donations = data.response;
        this.dataSource.data = data.response;
        console.log(data);
        setTimeout(() => {
          this.paginator.pageIndex = this.currentPage;
          this.paginator.length = data.pagination.totalRecords;
        });
      });

    
    this.isLoading = false;

  }
  loadUserdata() {
    this.isLoading = true;
    this.transactionservice.userdonations(this.currentPage, this.pageSize).subscribe(
      (data: any) => {
        this.dataSource.data = data.response;
        console.log(data);
        setTimeout(() => {
          this.paginator.pageIndex = this.currentPage;
          this.paginator.length = data.pagination.totalRecords;
        });

      });

    this.isLoading = false;
  }
  ngOnInit(): void {


    //Load initial data
    //this.loadData();
  }
  ngAfterViewInit() {
    this.dataSource.paginator = this.paginator;
  }
  pageChanged(event: PageEvent) {
    console.log({ event });
    this.pageSize = event.pageSize;
    this.currentPage = event.pageIndex;
    this.loadData();
  }
  applyFilter(filterValue: string) {
    if (filterValue == "") { this.loadData(); } else {
      console.log(filterValue);
      this.isLoading = true;
      this.transactionservice.searchTransaction(filterValue).subscribe(
        (data: any) => {
          this.dataSource.data = data;
          console.log(data);
          setTimeout(() => {
            this.paginator.pageIndex = this.currentPage;

          });

        });

      this.isLoading = false;
    }
  }

  addRow() {
    const newRow = {
      id: Date.now(),
      name: '',
      occupation: '',
      dateOfBirth: '',
      age: 0,
      isEdit: true,
    };
    this.dataSource.data = [newRow, ...this.dataSource.data];
  }
  deleteRow(id: number) {
    let arrayOfIDs: number[] = [];

    arrayOfIDs.push(id);
    this.update.ids = arrayOfIDs;

    Swal.fire({
      title: this.translateService.instant('Êtes-vous sûr de vouloir supprimer cette donation ?'),
      text: this.translateService.instant('Cette action est irréversible !'),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: this.translateService.instant('Oui, supprimer !'),
      cancelButtonText: this.translateService.instant('Annuler')
    }).then((result) => {
      if (result.isConfirmed) {
        this.transactionservice.deletedonations(this.update).subscribe(
          (res: any) => {
            this.loadData();
            Swal.fire({
              title: 'OK!!!',
              text: res['message'],
              icon: 'success',
            });
          },
          (err)=> {
            Swal.fire({
              title: 'Hay un problema!!!',
              text: err['error'],
              icon: 'error',
            });
          }
        );
      }
    });
      
  }


  validateRow(id: number) {
    let arrayOfIDs: number[] = [];

    arrayOfIDs.push(id);
    this.update.ids = arrayOfIDs;
    console.log(this.update);
    Swal.fire({
      title: this.translateService.instant('Êtes-vous sûr de vouloir valider cette donation ?'),
      text: this.translateService.instant('Cette action est irréversible !'),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: this.translateService.instant('Oui, valider !'),
      cancelButtonText: this.translateService.instant('Annuler')
    }).then((result) => {
      if (result.isConfirmed) {
        this.transactionservice.validatedonations(this.update).subscribe(
          (res: any) => {
            this.loadData();
            Swal.fire({
              title: 'OK!!!',
              text: res['message'],
              icon: 'success',
            });
          },
          (err) => {
            Swal.fire({
              title: 'Hay un problema!!!',
              text: err['error'],
              icon: 'error',
            });
          }
        );
      }
    });
  }
  

  rejectRow(id: number) {
    let arrayOfIDs: number[] = [];

    arrayOfIDs.push(id);
    this.update.ids = arrayOfIDs;
    Swal.fire({
      title: this.translateService.instant('Êtes-vous sûr de vouloir rejeter cette donation ?'),
      text: this.translateService.instant('Cette action est irréversible !'),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6',
      confirmButtonText: this.translateService.instant('Oui, rejeter !'),
      cancelButtonText: this.translateService.instant('Annuler')
    }).then((result) => {
      if (result.isConfirmed) {
        this.transactionservice.rejectdonations(this.update).subscribe(
          (res: any) => {
            this.loadData();
            Swal.fire({
              title: 'OK!!!',
              text: res['message'],
              icon: 'success',
            });
          },
          (err)=> {
            Swal.fire({
              title: 'Hay un problema!!!',
              text: err['error'],
              icon: 'error',
            });
          }
        );
      }
    });
  }


  validateSelectedRows() {
    let arrayOfIDs: number[] = [];

    this.dataSource.data.filter((u: any) => u.isSelected).forEach((object) => {
      arrayOfIDs.push(object.id);
    });
    this.update.ids = arrayOfIDs;
    console.log(this.update);

    Swal.fire({
      title: this.translateService.instant('Êtes-vous sûr de vouloir valider les donations selectionées ?'),
      text: this.translateService.instant('Cette action est irréversible !'),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6',
      confirmButtonText: this.translateService.instant('Oui, valider !'),
      cancelButtonText: this.translateService.instant('Annuler')
    }).then((result) => {
      if (result.isConfirmed) {
        this.transactionservice.validatedonations(this.update).subscribe(
          (res) => {

            console.log(res);

          },
          (err) => {
            Swal.fire({
              title: 'Hay un problema!!!',
              text: err['error'],
              icon: 'error',
            });
          }
        );
      }
    });
  }
  rejectSelectedRows() {

    let arrayOfIDs: number[] = [];
    this.dataSource.data.filter((u: any) => u.isSelected).forEach((object) => {
      arrayOfIDs.push(object.id);
    });
    this.update.ids = arrayOfIDs;
    Swal.fire({
      title: this.translateService.instant('Êtes-vous sûr de vouloir rejeter tous les donations selectionnées ?'),
      text: this.translateService.instant('Cette action est irréversible !'),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6',
      confirmButtonText: this.translateService.instant('Oui, rejeter !'),
      cancelButtonText: this.translateService.instant('Annuler')
    }).then((result) => {
      if (result.isConfirmed) {
        this.transactionservice.rejectdonations(this.update);
      }
    });
  }
  isAllSelected() {
    return this.dataSource.data.every((item: any) => item.isSelected);
  }
  isAnySelected() {
    return this.dataSource.data.some((item: any) => item.isSelected);
  }
  selectAll(event: any) {
    this.dataSource.data = this.dataSource.data.map((item: any) => ({
      ...item,
      isSelected: event.checked,
    }));
  }
  handleEnum(n: number): String {
    if (n == 0) { return "Progreso"; }
    else if (n == 1) {
      return "Aprobado";

    } else if (n==2)
    { return "Rechazado";
    } else {return "Cancelado";}

  }
  openDialog(id: string) {
    let user = this.dataSource.data.find((u) => u.id == id);
    this.dialog.open(UserDetailsComponent, {
      data: user,
    });
    console.log(this.dataSource.data.filter((u) => u.id == id));
  }

  searchByReference() {
    if (this.searchReference.trim() !== '') {
      this.dataSource.data = this.donations.filter((donation) =>
        donation.reference && donation.reference.includes(this.searchReference)
      );
    } else {
      this.dataSource.data = this.donations;
    }
  }
  onSearchReferenceChange(searchValue: string): void {
    this.searchReference = searchValue;
    if (this.searchReference.trim() !== '') {
      this.dataSource.data = this.donations.filter((donation) =>
        donation.reference && donation.reference.includes(this.searchReference)
      );
    } else {
      this.dataSource.data = this.donations;
    }
  }
}



