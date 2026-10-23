import "bootstrap/dist/css/bootstrap.min.css";
import "../../../../node_modules/bootstrap/dist/js/bootstrap.bundle.min.js";
import { getDefaultPageComponent, type KcPage } from '@keycloakify/angular/login';
import { UserProfileFormFieldsComponent } from './components/user-profile-form-fields/user-profile-form-fields.component';
import { TemplateComponent } from './template/template.component';
import type { ClassKey } from 'keycloakify/login';
import type { KcContext } from './KcContext';
import { RegisterComponent } from './pages/register/register.component';
import { LoginComponent } from "./pages/login/login.component.js";
import { LoginSms } from "./pages/login-sms/login-sms.js";


export const classes = {
  kcBodyClass: "p-0",
  kcLabelClass: "form-label",
  kcFormHeaderClass: "mt-0 mt-md-4",
  kcInputClass: "form-control p-1",
  kcFormGroupClass: "form-group mx-1 mx-sm-1 mb-3 mx-md-5 gap-2",
  kcFormButtonsClass: "m-2 m-sm-2 m-md-4",
  kcButtonClass: "btn btn-primary w-100 my-2 text-wrap",
  kcInputGroup: "input-group d-flex flex-grow-1 flex-nowrap",
  kcFormOptionsClass: "nav-link",
  kcAlertClass: "alert d-flex mx-1 mx-sm-1 mb-3 mx-md-5 gap-2",
  kcAlertTitleClass: "flex-grow-1",
  kcLocaleListClass: "dropdown-menu",
  kcFormCardClass: "card border-0 shadow-lg rounded-4 m-3 m-md-3 m-lg-0",
  kcCheckboxInputClass: "form-check-input",
  kcLocaleMainClass: "d-none d-md-block",
  kcLocaleDropDownClass: "dropdown-center",
  kcLocaleItemClass: "dropdown-item p-0 text-dark d-flex justify-content-center",
  kcSignUpClass: "row",
  kcLabelWrapperClass: "",
  kcInputWrapperClass: "mb-1",
  kcInfoAreaWrapperClass: "d-flex justify-content-center",
  kcInputErrorMessageClass: "text-danger",
  kcFormSocialAccountSectionClass: "text-center",
  kcFormSocialAccountListClass: "nav flex-column",
  kcFormSocialAccountListButtonClass: "btn w-100 d-flex shadow-sm m-1 justify-content-center gap-2",
  kcCommonLogoIdP: "align-self-center ",
  kcFormSocialAccountNameClass: "fw-bold",
  kcFormSettingClass: "d-flex justify-content-between mb-3 flex-wrap",
  kcFormPasswordVisibilityButtonClass: " border-light rounded-end bg-white",
  
} satisfies Partial<Record<ClassKey, string>>;
export const doUseDefaultCss = false;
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

    case 'login.ftl':
      return {
        PageComponent: LoginComponent,
        TemplateComponent,
        UserProfileFormFieldsComponent,
        doMakeUserConfirmPassword,
        doUseDefaultCss,
        classes
      };

    
    case 'login-sms.ftl':
      return {
        PageComponent: LoginSms,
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
