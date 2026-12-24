
import { Component, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  AbstractControl,
  FormArray,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from '@angular/forms';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';

import { ApplicationService } from '../../services/application';
import { Application } from '../../models/application';

import { nameValidator } from '../../validators/name.validator';
import { emailDomainValidator } from '../../validators/email-domain.validator';
import { passwordStrengthValidator } from '../../validators/password-strength.validator';
import { passwordMatchValidator } from '../../validators/password-match.validator';
import { minimumAgeValidator } from '../../validators/age.validator';
import { usernameValidator } from '../../validators/username.validator';

// Prevent duplicate technical skill names.
function uniqueSkillNamesValidator(
  control: AbstractControl
): ValidationErrors | null {
  const skills = control as FormArray;

  const names = skills.controls
    .map(skill =>
      String(skill.get('skillName')?.value || '')
        .trim()
        .toLowerCase()
    )
    .filter(name => name !== '');

  return new Set(names).size !== names.length
    ? { duplicateSkill: true }
    : null;
}

@Component({
  selector: 'app-job-application',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './job-application.html',
  styleUrl: './job-application.css'
})
export class JobApplication implements OnDestroy {

  applicationForm: FormGroup;

  successMessage = '';
  errorMessage = '';

  maxSkills = 10;

  currentYear = new Date().getFullYear();

  private experienceSubscription?: Subscription;

  constructor(
    private fb: FormBuilder,
    private applicationService: ApplicationService,
    private router: Router
  ) {

    this.applicationForm = this.fb.group({

      // SECTION A: PERSONAL INFORMATION
      personalInformation: this.fb.group({

        fullName: ['', [
          Validators.required,
          Validators.minLength(3),
          nameValidator
        ]],

        email: ['', [
          Validators.required,
          Validators.email,
          emailDomainValidator(['gmail.com', 'outlook.com', 'yahoo.com'])
        ]],

        phoneNumber: ['', [
          Validators.required,
          Validators.pattern(/^[0-9]{10}$/)
        ]],

        dateOfBirth: ['', [
          Validators.required,
          minimumAgeValidator(18)
        ]],

        gender: ['', Validators.required],

        address: ['', [
          Validators.required,
          Validators.minLength(10)
        ]],

        city: ['', Validators.required],

        pinCode: ['', [
          Validators.required,
          Validators.pattern(/^[0-9]{6}$/)
        ]]

      }),

      // SECTION B: EDUCATIONAL INFORMATION
      educationalInformation: this.fb.group({

        qualification: ['', Validators.required],

        specialization: ['', Validators.required],

        collegeName: ['', Validators.required],

        graduationYear: ['', [
          Validators.required,
          Validators.min(1900),
          Validators.max(this.currentYear)
        ]],

        percentage: ['', [
          Validators.required,
          Validators.min(0),
          Validators.max(100)
        ]]

      }),

      // SECTION C: PROFESSIONAL INFORMATION
      professionalInformation: this.fb.group({

        jobRole: ['', Validators.required],

        experienceType: ['Fresher', Validators.required],

        yearsOfExperience: [''],

        previousCompany: [''],

        expectedSalary: ['', [
          Validators.required,
          Validators.min(15000)
        ]],

        preferredLocation: ['', Validators.required],

        noticePeriod: ['']

      }),

      // SECTION D: ACCOUNT INFORMATION
      accountInformation: this.fb.group({

        username: ['', [
          Validators.required,
          Validators.minLength(5),
          usernameValidator
        ]],

        password: ['', [
          Validators.required,
          Validators.minLength(6),
          passwordStrengthValidator
        ]],

        confirmPassword: ['', Validators.required],

        termsAccepted: [false, Validators.requiredTrue]

      }, {
        validators: passwordMatchValidator
      }),

      // SECTION E: TECHNICAL SKILLS
      skills: this.fb.array(
        [this.createSkill()],
        {
          validators: [
            Validators.minLength(1),
            uniqueSkillNamesValidator
          ]
        }
      ),

      // SECTION F: PROJECT DETAILS
      projects: this.fb.array([])

    });

    this.setupExperienceValidation();
  }

  // FORM GROUP GETTERS

  get personalInformation(): FormGroup {
    return this.applicationForm.get('personalInformation') as FormGroup;
  }

  get educationalInformation(): FormGroup {
    return this.applicationForm.get('educationalInformation') as FormGroup;
  }

  get professionalInformation(): FormGroup {
    return this.applicationForm.get('professionalInformation') as FormGroup;
  }

  get accountInformation(): FormGroup {
    return this.applicationForm.get('accountInformation') as FormGroup;
  }

  // FORM ARRAY GETTERS

  get skills(): FormArray {
    return this.applicationForm.get('skills') as FormArray;
  }

  get projects(): FormArray {
    return this.applicationForm.get('projects') as FormArray;
  }

  // CREATE SKILL FORM GROUP

  createSkill(): FormGroup {
    return this.fb.group({

      skillName: ['', Validators.required],

      proficiency: ['Beginner', Validators.required]

    });
  }

  // CREATE PROJECT FORM GROUP

  createProject(): FormGroup {
    return this.fb.group({

      projectTitle: ['', Validators.required],

      technologiesUsed: ['', Validators.required],

      projectDescription: ['', [
        Validators.required,
        Validators.minLength(20)
      ]],

      githubUrl: ['', [
        Validators.pattern(/^https?:\/\/(www\.)?github\.com\/.+$/i)
      ]]

    });
  }

  // ADD SKILL

  addSkill(): void {

    if (this.skills.length >= this.maxSkills) {
      return;
    }

    this.skills.push(this.createSkill());
    this.skills.markAsDirty();
    this.skills.updateValueAndValidity();
  }

  // REMOVE SKILL

  removeSkill(index: number): void {

    if (this.skills.length > 1) {

      this.skills.removeAt(index);
      this.skills.updateValueAndValidity();

    }
  }

  // ADD PROJECT

  addProject(): void {

    this.projects.push(this.createProject());
  }

  // REMOVE PROJECT

  removeProject(index: number): void {

    this.projects.removeAt(index);
  }

  // CONDITIONAL EXPERIENCE VALIDATION

  setupExperienceValidation(): void {

    const experienceType =
      this.professionalInformation.get('experienceType');

    this.experienceSubscription = experienceType?.valueChanges
      .subscribe(value => {

        this.updateExperienceValidators(value);

      });

    this.updateExperienceValidators(experienceType?.value);
  }

  updateExperienceValidators(type: string): void {

    const years = this.professionalInformation.get('yearsOfExperience');

    const company = this.professionalInformation.get('previousCompany');

    const notice = this.professionalInformation.get('noticePeriod');

    if (type === 'Experienced') {

      years?.setValidators([
        Validators.required,
        Validators.min(0.1)
      ]);

      company?.setValidators([
        Validators.required
      ]);

      notice?.setValidators([
        Validators.required
      ]);

    } else {

      years?.clearValidators();
      company?.clearValidators();
      notice?.clearValidators();

      years?.setValue('');
      company?.setValue('');
      notice?.setValue('');

    }

    years?.updateValueAndValidity();
    company?.updateValueAndValidity();
    notice?.updateValueAndValidity();
  }

  // SUBMIT APPLICATION

  onSubmit(): void {

    this.successMessage = '';
    this.errorMessage = '';

    if (this.applicationForm.invalid) {

      this.applicationForm.markAllAsTouched();

      this.errorMessage =
        'Please correct all validation errors before submitting.';

      console.log('Invalid form:', this.applicationForm);

      return;
    }

    // Retrieve all form values.
    const formData = this.applicationForm.getRawValue();

    // Do not store account information or passwords.
    const {
      accountInformation,
      ...applicationData
    } = formData;

    this.applicationService.addApplication(
      applicationData as Omit<Application, 'id'>
    );

    this.successMessage =
      'Your job application has been submitted successfully!';

    console.log('Application submitted:', applicationData);
  }

  // RESET FORM

  resetForm(): void {

    this.applicationForm.reset();

    this.skills.clear();
    this.skills.push(this.createSkill());

    this.projects.clear();

    this.applicationForm.patchValue({

      professionalInformation: {
        experienceType: 'Fresher'
      },

      accountInformation: {
        termsAccepted: false
      }

    });

    this.successMessage = '';
    this.errorMessage = '';

    this.applicationForm.markAsPristine();
    this.applicationForm.markAsUntouched();
  }

  // LOAD COMPLETE SAMPLE DATA USING setValue()

  loadSampleData(): void {

    this.skills.clear();
    this.skills.push(this.createSkill());
    this.skills.push(this.createSkill());

    this.projects.clear();
    this.projects.push(this.createProject());

    this.applicationForm.setValue({

      personalInformation: {

        fullName: 'Revathi Bade',
        email: 'revathi@gmail.com',
        phoneNumber: '9876543210',
        dateOfBirth: '2000-05-15',
        gender: 'Female',
        address: 'Gudlavalleru, Andhra Pradesh',
        city: 'Gudlavalleru',
        pinCode: '521356'

      },

      educationalInformation: {

        qualification: 'B.Tech',
        specialization: 'Computer Science',
        collegeName: 'SRGEC',
        graduationYear: 2026,
        percentage: 85

      },

      professionalInformation: {

        jobRole: 'Full Stack Developer',
        experienceType: 'Fresher',
        yearsOfExperience: '',
        previousCompany: '',
        expectedSalary: 25000,
        preferredLocation: 'Hyderabad',
        noticePeriod: ''

      },

      accountInformation: {

        username: 'revathi_01',
        password: 'Job@123',
        confirmPassword: 'Job@123',
        termsAccepted: true

      },

      skills: [

        {
          skillName: 'Angular',
          proficiency: 'Intermediate'
        },

        {
          skillName: 'Java',
          proficiency: 'Advanced'
        }

      ],

      projects: [

        {
          projectTitle: 'Online Job Portal',
          technologiesUsed: 'Angular, TypeScript, Bootstrap',
          projectDescription:
            'An online job application portal developed using Angular Reactive Forms and Bootstrap.',
          githubUrl: 'https://github.com/example/job-portal'
        }

      ]

    });

    this.successMessage = '';
    this.errorMessage = '';
  }

  // UPDATE SELECTED INFORMATION USING patchValue()

  updatePersonalInformation(): void {

    this.personalInformation.patchValue({

      city: 'Vijayawada',

      address: 'Vijayawada, Andhra Pradesh'

    });

  }

  // CHECK FIELD VALIDATION

  isInvalid(path: string): boolean {

    const control = this.applicationForm.get(path);

    return !!control &&
      control.invalid &&
      (control.touched || control.dirty);
  }

  // DESTROY SUBSCRIPTION

  ngOnDestroy(): void {

    this.experienceSubscription?.unsubscribe();

  }

}
