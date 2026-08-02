import { Order } from "./order";
import { Product } from "./product";
import { Review } from "./review";
import { Location } from "./location";
import { PaymentMethod } from "./payment-method";

export interface UserStore {
    name : string;
    thumbnailUrl: string;
    rating: number;
    orders: Order[];
    products: Product[];
    review: Review[];
    locations: Location[];
    paymentMethod: PaymentMethod[];
}
