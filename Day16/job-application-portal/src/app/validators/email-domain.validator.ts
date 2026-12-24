import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function emailDomainValidator(
  allowedDomains: string[]
): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const value = control.value;

    if (!value) {
      return null;
    }

    const email = value.trim().toLowerCase();

    const domain = email.split('@')[1];

    if (!domain || !allowedDomains.includes(domain)) {
      return { emailDomainInvalid: true };
    }

    return null;

  };

}