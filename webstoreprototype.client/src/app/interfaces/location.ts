import { Entity } from "./entity";
import { AddressInfo } from "./address-info";
import { Stock } from "./stock";

export interface Location extends Entity {
    address: AddressInfo;
    stocks: Stock[];
}
