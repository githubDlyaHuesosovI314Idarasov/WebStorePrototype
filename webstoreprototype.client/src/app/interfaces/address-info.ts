import { LocalityType } from "../shared/enums/locality-category";
import { CityInfo } from "./city-info";
import { StreetInfo } from "./street-info";

export interface AddressInfo {
    city: CityInfo;
    street: StreetInfo;
    houseNumber: number;
    localityType: LocalityType;
}
