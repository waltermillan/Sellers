import { Component, OnInit } from '@angular/core';
import { User } from '../models/user.model';
import { UserService } from '../services/user.service';
import { MessageService } from '../services/message.service';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-info-users',
  templateUrl: './info-users.component.html',
  styleUrl: './info-users.component.css'
})
export class InfoUsersComponent implements OnInit {

  newUser:User = {
    id: 0,
    userName: '',
    password: '',
    createdAt: new Date(),
    updatedAt: new Date()
  }
  users: User[] = [];

  get isAdmin(): boolean {
    return this.authService.isAdmin();
  }

  constructor(public messageService: MessageService,
              private userService:UserService,
              private authService: AuthService) {
    
  }

  ngOnInit(){
    this.getAll();
  }

  getAll(){
    this.userService.getAll().subscribe({
      next: (data: User[]) => {
        this.users = data;
      },
      error: (error) => {
        console.log('Error loading data users');
      }
    });
  }

  addUser(){
    this.userService.add(this.newUser).subscribe({
      next: (data) => {
        this.getAll();
        this.messageService.showMessage = true;
        this.messageService.message = 'User successfully added.';
      },
      error: (error) => {
        console.error('Error adding new user', error);
        this.messageService.showMessage = true;
        this.messageService.message = error.status === 409
          ? error.error?.title
          : error.status === 400
            ? 'Enter a user name and a password of at least 8 characters.'
            : 'The user could not be added.';
      }
    });
  }

  deleteUser(id:number){
    this.userService.delete(id).subscribe({
      next: (data) => {
        this.getAll();
        this.messageService.showMessage = true;
        this.messageService.message = 'User successfully deleted.';
      },
      error: (error) => {
        console.error('Error deleting user.', error);
      }
    });
  }

  cannotDeleteUserMessage(){
    this.messageService.showMessage = true;
    this.messageService.message = 'This user is a system administrator and cannot be deleted.';
  }

  closeMessage(){
    this.messageService.closeMessage();
  }

}
