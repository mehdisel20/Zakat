import { Component, ElementRef, Input, OnInit, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { DonationPostModel } from '../models/DonationPost-model';
import { TransactionService } from '../services/transaction-service';
import { render } from 'creditcardpayments/creditCardPayments';
import Swal from 'sweetalert2';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';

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

  constructor(
    private router: Router,
    private transactionService: TransactionService,
    private route: ActivatedRoute,
    private translateService: TranslateService
  ) { }

  ngOnInit(): void {
    this.amount = 0;
    console.log('Montant reçu:', this.donation.transaction.amount);
    
    window.paypal.Buttons({
      createOrder: (data: any, actions: any) => {
        return actions.order.create({
          purchase_units: [{
            amount: {
              id: "#myPaypalButtons",
              value: this.donation.transaction.amount.toString(),
              currency_code: 'USD'
            }
          }]
        });
      },
      onApprove: (data: any, actions: any) => {
        actions.order.capture().then((details: any) => {
          console.log('Transaction approuvée:', data);
          console.log('Actions:', actions);

          this.transactionService.postTransaction(this.donation).subscribe(
            (res) => {
              console.log("Transaction enregistrée:", this.donation);
              this.confirmDonation();
              Swal.fire({
                title: this.translateService.instant('Successful operation!'),
                text: this.translateService.instant('Successful'),
                icon: 'success',
              });
            },
            (err) => {
              console.error("Erreur lors de l'enregistrement de la transaction:", err);
              Swal.fire({
                title: this.translateService.instant('There is a problem!!!'),
                text: "Error",
                icon: 'error',
              });
            }
          );
        });
      },
      onError: (error: any) => {
        console.error('Erreur lors du paiement:', error);
        Swal.fire({
          title: 'Erreur lors du paiement',
          text: 'Veuillez réessayer.',
          icon: 'error',
        });
      }
    }).render(this.paymentRef.nativeElement);
  }

  toggleBankTransfer() {
    this.bankTransferEnabled = !this.bankTransferEnabled;
  }

  initiateBankTransfer() {
    const reference = this.generateReference();
    const rib = 'XXXX XXXX XXXX XXXX';
    this.donation.transaction.reference = this.generateReference();
    const message = `
      ${this.translateService.instant('RIB')}: ${rib}<br>
      ${this.translateService.instant('Référence')}: ${reference}<br><br>
      <button id="copyButton" class="btn btn-secondary copy-button">${this.translateService.instant('Copier')}</button>
    `;

    Swal.fire({
      title: this.translateService.instant('Effectuez votre virement bancaire à notre compte bancaire avec les informations suivantes :'),
      html: message,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085D6',
      cancelButtonColor: '#d33',
      confirmButtonText: this.translateService.instant('Confirmer'),
      cancelButtonText: this.translateService.instant('Annuler'),
      showCloseButton: true,
      customClass: {
        closeButton: 'btn btn-secondary',
        confirmButton: 'btn btn-primary',
        cancelButton: 'btn btn-danger'
      }
    }).then((result) => {
      if (result.isConfirmed) {
        const donationData = {
          reference: reference,
          amount: this.amount
        };
        this.transactionService.postTransaction(this.donation).subscribe(
          (res) => {
            console.log('Virement enregistré:', res);
          },
          (err) => {
            console.error("Erreur lors de l'enregistrement du virement:", err);
          }
        );
      }
    });

    const copyButton = document.getElementById('copyButton');
    if (copyButton) {
      copyButton.addEventListener('click', () => {
        this.copyToClipboard(`${this.translateService.instant('RIB')}: ${rib}\n${this.translateService.instant('Référence')}: ${reference}`);
      });
    }
  }

  copyToClipboard(text: string) {
    navigator.clipboard.writeText(text)
      .catch((error) => {
        console.error('Erreur lors de la copie :', error);
        Swal.fire({
          title: this.translateService.instant('Erreur de copie'),
          text: this.translateService.instant('Veuillez réessayer.'),
          icon: 'error'
        });
      });
  }

  generateReference(): string {
    const currentDate = new Date();
    const timestamp = currentDate.getTime(); 
    return 'ZAK' + timestamp;
  }

  confirmDonation() {
    if (!this.donation || !this.donation.user) {
      console.error('Les données de donation ou d\'utilisateur sont manquantes');
      return;
    }

    const donationData = {
      user: {
        email: this.donation.user.email
      },
      reference: this.donation.transaction.reference,
      amount: this.donation.transaction.amount
    };

    this.transactionService.confirmDonation(donationData).subscribe(
      (response) => {
        console.log('E-mail de confirmation envoyé avec succès:', response);
      },
      (error) => {
        console.error('Erreur lors de l\'envoi de l\'e-mail de confirmation:', error);
      }
    );
  }
}
