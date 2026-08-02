import { Component } from '@angular/core';
import { UserStoreProfileEditComponent } from "../user-store-profile-edit-component/user-store-profile-edit-component";
import { UserStoreProfileViewComponent } from '../user-store-profile-view-component/user-store-profile-view-component';

@Component({
  selector: 'app-user-store-profile-component',
  imports: [UserStoreProfileEditComponent, UserStoreProfileViewComponent],
  templateUrl: './user-store-profile-component.html',
  styleUrl: './user-store-profile-component.css',
})
export class UserStoreProfileComponent {

}
