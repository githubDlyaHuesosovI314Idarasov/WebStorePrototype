import { Entity } from "./entity";
import { FullAddress } from "./address-ifn";
import { Stock } from "./stock";

export interface Location extends Entity {
    address: FullAddress;
    stocks: Stock[];
}
