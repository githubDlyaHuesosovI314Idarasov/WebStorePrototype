import { getDefaultPageComponent, type KcPage } from '@keycloakify/angular/login';
import { UserProfileFormFieldsComponent } from './components/user-profile-form-fields/user-profile-form-fields.component';
import { TemplateComponent } from './template/template.component';
import type { ClassKey } from 'keycloakify/login';
import type { KcContext } from './KcContext';
import { RegisterComponent } from './pages/register/register.component';


export const classes = {
  kcLabelClass: "form-label",
  kcInputClass: "form-control",
  kcFormGroupClass: "form-group mx-5",
  kcButtonClass: "btn btn-primary w-100 mb-3 text-wrap",
  kcInputGroup: "input-group flex-nowrap",
  kcFormOptionsClass: "nav-link",
  kcAlertClass: "alert d-flex gap-2",
  kcAlertTitleClass: "flex-grow-1",
  kcLocaleListClass: "dropdown-menu",
  kcFormCardClass: "card border-0 shadow-lg rounded-4",
  kcCheckboxInputClass: "form-check-input",
  kcLocaleDropDownClass: "dropdown-center",
  kcLocaleItemClass: "dropdown-item p-0 text-dark d-flex justify-content-center",
  kcSignUpClass: "row",
  kcLabelWrapperClass: "",
  kcInputWrapperClass: "",
  kcInfoAreaWrapperClass: "d-flex justify-content-center",
  kcInputErrorMessageClass: "text-danger",
  kcFormSocialAccountListButtonClass: "btn w-100 d-flex shadow-sm m-1 justify-content-center gap-2",
  kcCommonLogoIdP: "align-self-center ",
  kcFormSocialAccountNameClass: "fw-bold",
  kcFormPasswordVisibilityButtonClass: " border-light rounded-end bg-white ",
  
} satisfies Partial<Record<ClassKey, string>>;
export const doUseDefaultCss = true;
export const doMakeUserConfirmPassword = true;

export async function getKcPage(pageId: KcContext['pageId']): Promise<KcPage> {
  switch (pageId) {
    
    case 'register.ftl':
      return {
        PageComponent: RegisterComponent,
        TemplateComponent,
        UserProfileFormFieldsComponent,
        doMakeUserConfirmPassword,
        doUseDefaultCss,
        classes
      };


    default:
      return {
        PageComponent: await getDefaultPageComponent(pageId),
        TemplateComponent,
        UserProfileFormFieldsComponent,
        doMakeUserConfirmPassword,
        doUseDefaultCss,
        classes,
      };
  }
}
