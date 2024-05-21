import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { MatTableDataSource } from '@angular/material/table';
import Swal from 'sweetalert2';
import { Userpost } from '../../models/user-post';
import { JwtService } from '../../services/jwt.service';
import { UserService } from '../../services/user-service.service';
import { TranslateService } from '@ngx-translate/core';
const COLUMNS_SCHEMA = [
  {
    key: 'isSelected',
    type: 'isSelected',
    label: '',
  },
  {
    key: 'name',
    type: 'text',
    label: 'Nombre completo',
  },
  {
    key: 'dateCreated',
    type: 'date',
    label: 'Fecha',

  },
  {
    key: 'email',
    type: 'text',
    label: 'Email',
  },
  {
    key: 'idFiscalNiDi',
    type: 'number',
    label: 'Número de socio CoopHalal',
  },
  {
    key: 'status',
    type: 'enum',
    label: 'Estado',
  },
  {
    key: 'isEdit',
    type: 'isEdit',
    label: '',
  },
];
@Component({
  selector: 'app-user-list',
  templateUrl: './user-list.component.html',
  styleUrls: ['./user-list.component.css']
})
export class UserListComponent implements OnInit {

  displayedColumns: string[] = COLUMNS_SCHEMA.map((col) => col.key);

  columnsSchema: any = COLUMNS_SCHEMA;
  @ViewChild(MatPaginator)
  paginator!: MatPaginator;
  donations: any[] = [];
  isLoading = false;
  totalRows = 0;
  pageSize = 5;
  currentPage = 0;
  pageSizeOptions: number[] = [5, 10, 25, 100];
  dataSource: MatTableDataSource<any> = new MatTableDataSource();
  user: any;
  userpost: Userpost;
  isArabic : boolean = false;
  selectedLanguage: string | null = null; 

  constructor(private userservice: UserService, private jwt: JwtService, public dialog: MatDialog, private translateService: TranslateService) {
    this.userpost = new Userpost;
   // this.userpost.token = this.jwt.getTokencoop();

    userservice.getCurrentUser().subscribe(
      (user: any) => {
        this.user = user;
        if (this.user.isAdmin) {
          this.loadData();
        } else {  }
      });
      this.selectedLanguage = localStorage.getItem('lang');
      if( this.selectedLanguage == 'ar'){
        this.isArabic = true;
      }
      
  }

  loadData() {
    this.isLoading = true;


    this.userservice.getAllUsers(this.currentPage, this.pageSize).subscribe(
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
  deleteRow(id: string) {
    let arrayOfIDs: string[] = [];

    arrayOfIDs.push(id);
    this.userpost.users = arrayOfIDs;
    Swal.fire({
      title: this.translateService.instant('Êtes-vous sûr de vouloir supprimer cet utilisateur ?'),
      text: this.translateService.instant('Cette action est irréversible !'),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: this.translateService.instant('Oui, supprimer !'),
      cancelButtonText: this.translateService.instant('Annuler')
    }).then((result) => {
      if (result.isConfirmed) {
        this.userservice.deleteUsers(this.userpost).subscribe(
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
  }});

  }
  validateRow(id: string) {
        let arrayOfIDs: string[] = [];
        arrayOfIDs.push(id);
        this.userpost.users = arrayOfIDs;
        Swal.fire({
          title: this.translateService.instant('Êtes-vous sûr de vouloir valider cet utilisateur ?'),
          text: this.translateService.instant('Cette action est irréversible !'),
          icon: 'warning',
          showCancelButton: true,
          confirmButtonColor: '#3085d6',
          cancelButtonColor: '#d33',
          confirmButtonText: this.translateService.instant('Oui, valider !'),
          cancelButtonText: this.translateService.instant('Annuler')
        }).then((result) => {
          if (result.isConfirmed) {
            this.userservice.validateUsers(this.userpost).subscribe(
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

  rejectRow(id: string) {
    let arrayOfIDs: string[] = [];
    arrayOfIDs.push(id);
    this.userpost.users = arrayOfIDs;
    Swal.fire({
      title: this.translateService.instant('Êtes-vous sûr de vouloir rejeter cet utilisateur ?'),
      text: this.translateService.instant('Cette action est irréversible !'),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6',
      confirmButtonText: this.translateService.instant('Oui, rejeter !'),
      cancelButtonText: this.translateService.instant('Annuler')
    }).then((result) => {
      if (result.isConfirmed) {
        this.userservice.rejectUsers(this.userpost).subscribe(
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
  rejectAllRow(id: string) {
    let arrayOfIDs: string[] = [];
    this.dataSource.data.filter((u) => u.id !== id).forEach((object) => {
      arrayOfIDs.push(object.id);
    });
    this.userpost.users = arrayOfIDs;
    Swal.fire({
      title: this.translateService.instant('Êtes-vous sûr de vouloir rejeter tous les utilisateurs ?'),
      text: this.translateService.instant('Cette action est irréversible !'),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6',
      confirmButtonText: this.translateService.instant('Oui, rejeter !'),
      cancelButtonText: this.translateService.instant('Annuler')
    }).then((result) => {
      if (result.isConfirmed) {
        this.userservice.rejectUsers(this.userpost).subscribe(
          (res:any) => {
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


  validateSelectedRows() {
    let arrayOfIDs: string[] = [];
    this.dataSource.data.filter((u: any) => u.isSelected).forEach((object) => {
      arrayOfIDs.push(object.id);
    });
    this.userpost.users = arrayOfIDs;
    Swal.fire({
      title: this.translateService.instant('Êtes-vous sûr de vouloir valider les utilisateurs sélectionnés ?'),
      text: this.translateService.instant('Cette action est irréversible !'),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: this.translateService.instant('Oui, valider !'),
      cancelButtonText: this.translateService.instant('Annuler')
    }).then((result) => {
      if (result.isConfirmed) {
        this.userservice.validateUsers(this.userpost).subscribe(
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
  rejectSelectedRows() {
    let arrayOfIDs: string[] = [];
    this.dataSource.data.filter((u: any) => u.isSelected).forEach((object) => {
      arrayOfIDs.push(object.id);
    });
    this.userpost.users = arrayOfIDs;
    Swal.fire({
      title: this.translateService.instant('Êtes-vous sûr de vouloir rejeter les utilisateurs sélectionnés ?'),
      text: this.translateService.instant('Cette action est irréversible !'),
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: this.translateService.instant('Oui, valider !'),
      cancelButtonText: this.translateService.instant('Annuler')
    }).then((result) => {
      if (result.isConfirmed) {
        this.userservice.rejectUsers(this.userpost).subscribe(
          (res:any) => {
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
  isAllSelected() {
    return this.dataSource.data.every((item: any) => item.isSelected);
  }
  applyFilter(filterValue: string) {
    if (filterValue == "") { this.loadData(); } else {
      console.log(filterValue);
      this.isLoading = true;


      this.userservice.searchUser(filterValue).subscribe(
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
    if (n == 0) { return this.translateService.instant('Progreso');}
    else if (n == 1) {
      return  this.translateService.instant('Aprobado');
    } else if (n==2)
    { return this.translateService.instant('Rechazado');
    } else {return this.translateService.instant('Cancelado');}
  }

}
