import { Component } from '@angular/core';
import { UserStoreManagementComponent } from "../user-store-management-component/user-store-management-component";
import { UserStoreContentComponent } from "../user-store-content-component/user-store-content-component";

@Component({
  selector: 'app-user-store-page',
  imports: [UserStoreManagementComponent, UserStoreContentComponent],
  templateUrl: './user-store-page.html',
  styleUrl: './user-store-page.css',
})
export class UserStorePage {

}
