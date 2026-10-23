import { AfterViewInit, ElementRef, EventEmitter, OnDestroy, Output, ViewChild, Component, ChangeDetectionStrategy, input, output, viewChild, signal} from '@angular/core';
import { FormAction, FormFieldError } from '@keycloakify/angular/login/services/user-profile-form';
import intlTelInput from 'intl-tel-input';
import '../../../../../../node_modules/intl-tel-input/dist/css/intlTelInput.css';
import { Attribute } from 'keycloakify/login';

@Component({
  imports: [],
  standalone: true,
  selector: 'kc-phone-input',
  styleUrl: './phone-input.sass',
  templateUrl: './phone-input.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PhoneInput implements AfterViewInit, OnDestroy {

  attribute = input<Attribute>();
  value = input<string | undefined>('');
  fullNumber = signal('');
  dispaylableErrors = input<FormFieldError[]>();
  dispatchFormAction = output<FormAction>();

  phoneInput = viewChild<ElementRef<HTMLInputElement>>('phoneInput');

  @Output()
  valueChange = new EventEmitter<string>();

  private iti?: ReturnType<typeof intlTelInput>;

  ngAfterViewInit(): void {
    const el = this.phoneInput()?.nativeElement;
    if(!el) return;

    this.iti = intlTelInput(el, {
      initialCountry: 'ua',
      separateDialCode: true,
      strictMode: true,
      formatAsYouType: true,
      containerClass: "w-100",
      allowedNumberTypes: ['MOBILE'],
      loadUtils : () => import('intl-tel-input/utils')
    });

    this.iti.promise.then(() => {
      const initialValue = this.value();
      if (initialValue) {
        this.iti!.setNumber(initialValue);
        this.fullNumber.set(this.iti!.getNumber() || initialValue);
      }
    });



    el.addEventListener('countrychange', () => this.emitValue());
    el.addEventListener('input', () => this.emitValue());
    el.addEventListener('blur', () => this.onBlur());

  }

  ngOnDestroy(): void {
    this.iti?.destroy();
  }

  private emitValue(): void {
    const el = this.phoneInput()?.nativeElement;
    if (!this.iti || !el) return;
 
    let value = this.iti.getNumber();
 
    // Запасной вариант, если utils ещё не загрузились или номер неполный
    if (!value) {
      const digits = el.value.replace(/\D/g, '');
      const dialCode = this.iti.getSelectedCountry()?.dialCode;
      value = digits && dialCode ? `+${dialCode}${digits}` : '';
    }
 
    this.fullNumber.set(value);
 
    this.dispatchFormAction.emit({
      action: 'update',
      name: this.attribute()!.name,
      valueOrValues: value,
    });
    
  }

  private onBlur() : void {
    this.dispatchFormAction.emit({
      action: 'focus lost',
      name: this.attribute()!.name,
      fieldIndex: undefined
    })

  }
}
