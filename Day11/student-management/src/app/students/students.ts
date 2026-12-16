
import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { StudentCard } from '../student-card/student-card';
import { Student } from '../student.model';
import { STUDENTS } from '../students.data';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [StudentCard, RouterLink],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class Students implements OnInit {

  private route = inject(ActivatedRoute);

  allStudents: Student[] = STUDENTS;
  filteredStudents: Student[] = STUDENTS;

  selectedDepartment = 'ALL';

  ngOnInit(): void {

    this.route.queryParamMap.subscribe(params => {

      const department = params.get('department');

      this.selectedDepartment = department || 'ALL';

      if (department) {

        this.filteredStudents = this.allStudents.filter(
          student =>
            student.department.toLowerCase() ===
            department.toLowerCase()
        );

      } else {

        this.filteredStudents = this.allStudents;

      }

    });

  }
}
