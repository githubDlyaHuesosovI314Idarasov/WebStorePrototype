import { Component, computed, Input } from '@angular/core';
import { UserStore } from '../../../interfaces/user-store';
import { OrderStatus } from '../../../shared/enums/order-status';
import { Location } from '../../../interfaces/location';
import { LOCALITY_PREFIX } from '../../../shared/constants/locality-prefix.const';
@Component({
  selector: 'app-user-store-profile-view-component',
  imports: [],
  templateUrl: './user-store-profile-view-component.html',
  styleUrl: './user-store-profile-view-component.css',
})
export class UserStoreProfileViewComponent {
  @Input() userStore !: UserStore;

  visibleLocations = computed(() => this.userStore.locations.slice(0, 2));
  extraCount = computed(() => Math.max(0, this.userStore.locations.length - 2));

  getDeliveredOrdersCount(){
    return this.userStore.orders.filter(x => x.status == OrderStatus.Delivered);
  }

  getUkranianAddress(location: Location){

    let localityCategory = LOCALITY_PREFIX[location.address.localityCategory] ?? '';
    return `вул. ${location.address.street}, ${location.address.houseNumber}, ${localityCategory} ${location.address.city}, ${location.address.region} обл.`;
  }


}
