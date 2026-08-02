import { LocalityCategory } from "../enums/locality-category";

export const LOCALITY_PREFIX: Record<LocalityCategory, string> = {
    [LocalityCategory.City]: 'м.',
    [LocalityCategory.Town]: 'м.',
    [LocalityCategory.Village]: 'c.',
    [LocalityCategory.Settlement]: 'смт.'
};