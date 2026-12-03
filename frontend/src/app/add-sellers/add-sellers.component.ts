import { Component, OnInit } from '@angular/core';
import { Seller } from '../models/seller.model';
import { SellerService } from '../services/seller.service';
import { FormBuilder, FormGroup } from '@angular/forms';
import { MessageService } from '../services/message.service';

@Component({
  selector: 'app-add-sellers',
  templateUrl: './add-sellers.component.html',
  styleUrl: './add-sellers.component.css'
})
export class AddSellersComponent implements OnInit {

  sellerForm!: FormGroup;

  newSeller: Seller = { 
    id: 0,
    name: '',
    birthday: null
  };

  constructor(private sellerService:SellerService,
              public messageService:MessageService)
  {}

  ngOnInit(){

  }

  onSubmit(){
    this.addSeller();
  }

  addSeller(): void{
    this.sellerService.addSeller(this.newSeller).subscribe({
      next: (data) => {
        this.messageService.showSuccessMessage('Seller successfully added.')
      },
      error: (error) => {
        console.error('Error adding seller:', error);
        if (error.status === 0) {
          this.messageService.showErrorMessage('Could not connect to the server. Please check your Internet connection or try again later.');
        } else {
          this.messageService.showErrorMessage(error.status === 400 && error.error?.errors ? (Object.values(error.error.errors)[0] as string[])[0] : 'There was an error adding the seller. Please try again.');
        }
      }
    })
  }

  closeMessage(): void {
    this.messageService.showMessage = false;
  }
}
