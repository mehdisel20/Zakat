import { Component, OnInit } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';

@Component({
  selector: 'app-projectadd-popup',
  templateUrl: './projectadd-popup.component.html',
  styleUrls: ['./projectadd-popup.component.css']
})
export class ProjectaddPopupComponent implements OnInit {

  name: string = '';
  description: string = '';
  balance: number=0 ;
  amount: number=0 ;

  constructor(public dialogRef: MatDialogRef<ProjectaddPopupComponent>) { }
    ngOnInit(): void {
        
    }

  saveForm(): void {
    // Handle form submission and close the popup
    const formData = {
      name: this.name,
      description: this.description,
      balance: this.balance,
      amount: this.amount
    };
    this.dialogRef.close(formData);
  }

  closePopup(): void {
    // Close the popup without saving
    this.dialogRef.close();
  }

}
