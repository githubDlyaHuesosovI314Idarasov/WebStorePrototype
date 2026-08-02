import { Component } from '@angular/core';
import { RouterModule, RouterLink } from "@angular/router";
import { faShop, faComment, faTruck, faWallet, faStar, faRectangleList, faShoppingBag } from '@fortawesome/free-solid-svg-icons';
import { FaIconComponent } from "@fortawesome/angular-fontawesome";
@Component({
  selector: 'app-user-store-management-component',
  imports: [RouterModule, FaIconComponent],
  templateUrl: './user-store-management-component.html',
  styleUrl: './user-store-management-component.css',
})
export class UserStoreManagementComponent {
  faShop = faShop;
  faComment = faComment;
  faTruck = faTruck;
  faWallet = faWallet;
  faStar = faStar;
  faRectangleList = faRectangleList;
  faShoppingBag = faShoppingBag;
}
