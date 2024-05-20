import { Component, ElementRef, Input, OnInit, ViewChild } from '@angular/core';
import { Router} from '@angular/router';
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

  constructor(private router: Router, private transactionService: TransactionService,private route: ActivatedRoute, private translateService: TranslateService) {


   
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
        actions.order.capture().then((details: any) => {
          console.log('Transaction approuvée:', data);
          console.log('Actions:', actions);

          // Enregistrez le don dans la base de données
            console.log("tryyyyy")
            this.transactionService.postTransaction(this.donation).subscribe(
              (res) => {
                console.log("ooooooooooo "+this.donation)
                this.confirmDonation();
                Swal.fire({
                  
                  title: '¡Operación exitosa!',
                    text: "Exitoso",
                    icon: 'success',
                });
              },
              (err) => {
                console.log("error json stringify "+JSON.stringify(err))
                Swal.fire({
                  title: 'Hay un problema!!!',
                    text:"error" ,
                    icon: 'error',
                });
              }
            );  
        });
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

  initiateBankTransfer() {
    const reference = this.generateReference();
    const rib = 'XXXX XXXX XXXX XXXX'; // Remplacez par votre RIB réel
    this.donation.transaction.reference = this.generateReference()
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
      showCloseButton: true, // Affiche le bouton de fermeture
      customClass: {
        closeButton: 'btn btn-secondary', // Classe CSS personnalisée pour le bouton de fermeture
        confirmButton: 'btn btn-primary', // Classe CSS personnalisée pour le bouton de confirmation
        cancelButton: 'btn btn-danger' // Classe CSS personnalisée pour le bouton d'annulation
      }
    }).then((result) => {
      if (result.isConfirmed) {
        const donationData = {
          reference: reference,
          amount: this.amount // Assurez-vous que this.amount contient le montant correct
        };
        // Enregistrer le don dans la base de données
        this.transactionService.postTransaction(this.donation).subscribe(
          (res) => {
            
          },
          (err) => {
            console.log("PostTransaction  "+JSON.stringify(err));
          }
        );
      }
    });
    
    // Ajouter l'événement de clic au bouton de copie après l'affichage de la boîte de dialogue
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
    const reference = 'ZAK' + timestamp; 
    return reference;
  }

  confirmDonation() {
    // Simulez des données de donation (à remplacer par vos propres données)
    const donationData = {
      user: {
        email: this.donation.user.email // Récupérer l'email du donateur dynamiquement
      },
      reference: this.donation.transaction.reference, // Récupérer la référence de la transaction dynamiquement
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
