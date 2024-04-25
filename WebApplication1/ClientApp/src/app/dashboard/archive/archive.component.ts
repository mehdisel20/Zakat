import { Component, Inject, OnInit, ViewChild } from '@angular/core';
import { JwtService } from '../../services/jwt.service';
import { TransactionService } from '../../services/transaction-service';
import { MatTableDataSource } from '@angular/material/table';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { MatDialog, MatDialogConfig, MAT_DIALOG_DATA } from '@angular/material/dialog';
import Swal from 'sweetalert2';
import { UserService } from '../../services/user-service.service';
import { UpdateDonation } from '../../models/UpdateDonation';

export interface DialogData {
  name: string,
  country:string
}

const COLUMNS_SCHEMA = [
  {
    key: 'dateArchive',
    type: 'date',
    label: 'Fecha de archivo ',
  }, 
  {
    key: 'isSelected',
    type: 'isSelected',
    label: '',
  },
  {
    key: 'dateTransaction',
    type: 'date',
    label: 'Fecha ',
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
  {
    key: 'senderAccount',
    type: 'text',
    label: 'Cuenta bancaria',
  },
  {
    key: 'projectInfo',
    type: 'text',
    label: 'Proyecto',
  },
 
  {
    key: 'donation',
    type: 'objectamount',
    label: 'Cantidad',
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
  selector: 'app-archive',
  templateUrl: './archive.component.html',
  styleUrls: ['./archive.component.css']
})
export class ArchiveComponent implements OnInit {

 // @ViewChild(UserDetailsComponent) userDetailsComponent: UserDetailsComponent | undefined;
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
  arElement= [{
    dateArchive:"",
    amount:0,
    dateTransaction:"",
    senderAccount : "",
    name :"",
    idFiscalNiDi : "",
    projectInfo : ""
  }];

  //arElement : any[] =[{}];

 //update: UpdateDonation;

  constructor(private transactionservice: TransactionService, private jwt: JwtService, public dialog: MatDialog, userservice: UserService) { 
   // this.update = new UpdateDonation();
   // this.update.token = this.jwt.getTokencoop();
   // this.update.token = "";
    userservice.getCurrentUser().subscribe(
      (user: any) => {
        this.user = user;
        console.log("hereeeee");
        console.log(this.user);
        if (this.user.isAdmin) {
          this.loadData();
        } else { }
      });
  }


  loadData() {
    this.isLoading = true;
    this.transactionservice.GetAllArchivedDonations().subscribe(
      (data: any) => {
        this.arElement = data.response;
        this.donations = data.response;
        this.dataSource.data = data.response;
        //this.arElement[0].amount=data.response[0].donation.amount;
        this.arElement.forEach((element: any) => {
          element.amount = element.donation.amount;
          element.senderAccount = element.donation.senderAccount;
          element.dateTransaction = element.donation.dateTransaction;
          element.name = element.donation.user.name;
          element.idFiscalNiDi = element.donation.user.idFiscalNiDi;
          element.projectInfo = element.donation.projectInfo;

        });
        //console.log("arelem_____")
        console.log(data.response[0].donation.amount);
        console.log("idfiscal" , data.response[0].donation.user.idFiscalNiDi );
        console.log(this.arElement);


        setTimeout(() => {
          this.paginator.pageIndex = this.currentPage;
          this.paginator.length = data.pagination.totalRecords;
        });
        this.isLoading = false; 
      },
      (error) => {
        console.error('Erreur lors du chargement des donations archivées : ', error);
        this.isLoading = false; // Assurez-vous de gérer les erreurs
      }
    );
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


  /*deleteRow(id: number) {
    
    this.transactionservice.deletedonation(id).subscribe(
        (res: any) => {
           // this.loadData(); 
            Swal.fire({
                title: 'OK!!!',
                text: res.message,
                icon: 'success',
            });
        },
        (err) => {
            Swal.fire({
                title: 'Hay un problema!!!',
                text: err.error,
                icon: 'error',
            });
        }
    );
 }*/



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
  
}
