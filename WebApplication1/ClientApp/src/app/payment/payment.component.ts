import { Component, ElementRef, Input, OnInit, ViewChild } from '@angular/core';
import { Router} from '@angular/router';
import { DonationPostModel } from '../models/DonationPost-model';
import { TransactionService } from '../services/transaction-service';
import { render } from 'creditcardpayments/creditCardPayments';
import Swal from 'sweetalert2';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-payment',
  templateUrl: './payment.component.html',
  styleUrls: ['./payment.component.css']
})
export class PaymentComponent implements OnInit {

  @Input() amount!: number;
  @Input() donation: any;
  bankTransferEnabled: boolean = false;
 


  @ViewChild('paymentRef', { static: true }) paymentRef!: ElementRef;

  constructor(private router: Router, private transactionService: TransactionService,private route: ActivatedRoute) {


   
  }
  
   ngOnInit(): void{
    this.amount=0;
    console.log(this.donation)
    console.log('Montant reçu: inpuuuuuuuuuuuuttt', this.donation.transaction.amount);
    window.paypal.Buttons({
      createOrder: (data: any, actions: any) => {
        return actions.order.create({
          purchase_units: [
            {
              amount: {
                id: "#myPaypalButtons",
                value: this.donation.transaction.amount.toString(),
                //value: '1000',
                currency_code: 'USD'
              }
            }
          ]
        });
      },
      onApprove: (data: any, actions: any) => {
        // Capturez les détails de la transaction ici
        console.log('Transaction approuvée:', data);
        console.log('Actions:', actions);

        // Enregistrez le don dans la base de données
       
        this.transactionService.postTransaction(this.donation).subscribe(
          (res) => {
            Swal.fire({
              title: '¡Operación exitosa!',
                text: "Exitoso",
                icon: 'success',
            });
          },
          (err) => {
            Swal.fire({
              title: 'Hay un problema!!!',
                text:"error" ,
                icon: 'error',
            });
          }
        );
      },
      onError: (error: any) => {
        console.log('Erreur lors du paiement:', error);
      }
    }).render(this.paymentRef.nativeElement);
  }

  toggleBankTransfer() {
    /*if (event.target instanceof HTMLInputElement) {
      this.bankTransferEnabled = event.target.checked;
    }*/
    this.bankTransferEnabled = !this.bankTransferEnabled;
  }

}
