import { LocalityType } from "../enums/locality-category";

export const LOCALITY_PREFIX: Record<LocalityType, string> = {
    [LocalityType.City]: 'м.',
    [LocalityType.Town]: 'м.',
    [LocalityType.Village]: 'c.',
    [LocalityType.Settlement]: 'смт.'
};