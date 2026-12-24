import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function usernameValidator(): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const value = control.value;

    if (!value) {
      return null;
    }

    const valid = /^[A-Za-z][A-Za-z0-9_]*$/.test(value);

    return valid ? null : { usernameInvalid: true };

  };

}