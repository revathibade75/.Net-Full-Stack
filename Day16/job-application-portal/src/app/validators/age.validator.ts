import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function minimumAgeValidator(minimumAge: number): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const value = control.value;

    if (!value) {
      return null;
    }

    const dob = new Date(value + 'T00:00:00');
    const today = new Date();

    if (isNaN(dob.getTime()) || dob > today) {
      return { invalidDate: true };
    }

    let age = today.getFullYear() - dob.getFullYear();

    const monthDifference = today.getMonth() - dob.getMonth();

    if (
      monthDifference < 0 ||
      (monthDifference === 0 && today.getDate() < dob.getDate())
    ) {
      age--;
    }

    return age >= minimumAge
      ? null
      : { minimumAge: true };

  };

}