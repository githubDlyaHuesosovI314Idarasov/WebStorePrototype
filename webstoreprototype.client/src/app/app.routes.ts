import { Routes } from '@angular/router';
import { HomeComponent } from './components/home-component/home-component';
import { SelectedCategoryPageComponent } from './components/selected-category-page-component/selected-category-page-component';
import { SearchResultPageComponent } from './components/search-result-page-component/search-result-page-component';
import { OrderPageComponent } from './components/order-page-component/order-page-component';
import { ComparePageComponent } from './components/compare-page-component/compare-page-component';
import { ProductInfoPageComponent } from './components/Product/product-info-page-component/product-info-page-component';
import { ProfileComponent } from './components/Profile/profile-component/profile-component';
import { canActivateAuthRole } from './auth-role-guard';
import { FavoritePageComponent } from './components/favorite-page-component/favorite-page-component';
import { EditProfilePageComponent } from './components/edit-profile-page-component/edit-profile-page-component';
import { ProfileFavoritesPageComponent } from './components/Profile/profile-favorites-page-component/profile-favorites-page-component';
import { ProfileReviewsPageComponent } from './components/Profile/profile-reviews-page-component/profile-reviews-page-component';
import { ProfileOrdersPageLayoutComponent } from './components/Profile/profile-orders-page-layout-component/profile-orders-page-layout-component';
import { CheckoutPageComponent } from './components/Checkout/checkout-page-component/checkout-page-component';
import { UserStorePage } from './components/UserStore/user-store-page/user-store-page';
import { UserStoreOrdersComponent } from './components/UserStore/user-store-orders-component/user-store-orders-component';
import { UserStoreProfileComponent } from './components/UserStore/user-store-profile-component/user-store-profile-component';
import { UserStoreProductsComponent } from './components/UserStore/user-store-products-component/user-store-products-component';
import { UserStoreChatComponent } from './components/UserStore/user-store-chat-component/user-store-chat-component';
import { UserStoreReviewsComponent } from './components/UserStore/user-store-reviews-component/user-store-reviews-component';
import { UserStorePaymentMethodsComponent } from './components/UserStore/user-store-payment-methods-component/user-store-payment-methods-component';
import { UserStoreDeliveryServicesComponent } from './components/UserStore/user-store-delivery-services-component/user-store-delivery-services-component';

const routes: Routes = [
  {
    path: '',
    component: HomeComponent,
    data: {role: 'view-profile'},
    title: 'Home page',
  },
  {
    path: 'category/:name',
    component: SelectedCategoryPageComponent,
    title: 'Searched Category'
  },
  {
    path: 'checkout',
    component: CheckoutPageComponent,
    'title': 'Your cart'
  },
  {
    path: 'profile',
    component: ProfileComponent,
    canActivate: [canActivateAuthRole],
    title: 'Your profile',
    children: [
      {
        path: '',
        redirectTo: 'edit',
        canActivate: [canActivateAuthRole],
        pathMatch: 'full'
      },
      {
        path: 'edit',
        canActivate: [canActivateAuthRole],
        component: EditProfilePageComponent,
        title: 'Edit Profile',
      },
      {
        path: 'orders',
        canActivate: [canActivateAuthRole],
        component: ProfileOrdersPageLayoutComponent,
        title: 'My Orders',
      },
      {
        path: 'favorites',
        canActivate: [canActivateAuthRole],
        component: ProfileFavoritesPageComponent,
        title: 'My favorites',
      },
      {
        path: 'reviews',
        canActivate: [canActivateAuthRole],
        component: ProfileReviewsPageComponent,
        title: 'Reviews',
      },

    ]
  },
  {
    path: 'userStore',
    component: UserStorePage,
    title: 'Your store',
    children: [
      {
        path: '',
        redirectTo: 'orders',
        pathMatch: 'full'
      },
      {
        path: 'profile',
        component: UserStoreProfileComponent,
        title: 'Store profile'
      },
      {
        path: 'orders',
        component: UserStoreOrdersComponent,
        title: 'Client orders'
      },
      {
        path: 'products',
        component: UserStoreProductsComponent,
        title: 'Store products'
      },
      {
        path: 'chat',
        component: UserStoreChatComponent,
        title: 'Chat'
      },
      {
        path: 'reviews',
        component: UserStoreReviewsComponent,
        title: 'Reviews'
      },
      {
        path: 'paymentMethods',
        component: UserStorePaymentMethodsComponent,
        title: 'Payment methods'
      },
      {
        path: 'deliveryServices',
        component: UserStoreDeliveryServicesComponent,
        title: 'Delivery Services'
      }
    ]
  },
  {
    path: 'search/:text',
    component: SearchResultPageComponent,
    title: 'Search',
  },
  {
    path: 'order/:id',
    component: OrderPageComponent,
    title: 'Order'
  },
  {
    path: 'favorite',
    component: FavoritePageComponent,
    title: 'Your favorites'
  },
  {
    path: 'compare',
    component: ComparePageComponent,
    title: 'Compare'
  },
  {
    path: 'product/:id',
    component: ProductInfoPageComponent,
    title: 'Product'
  },
];

export default routes;
