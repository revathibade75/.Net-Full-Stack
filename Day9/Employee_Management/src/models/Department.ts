
import { Employee } from "./Employee";

// Interface
export interface DepartmentDetails {
    departmentId: number;
    departmentName: string;
}

// Department class
class Department implements DepartmentDetails {

    departmentId: number;
    departmentName: string;

    // Array of Employee objects
    employees: Employee[];

    constructor(
        departmentId: number,
        departmentName: string
    ) {
        this.departmentId = departmentId;
        this.departmentName = departmentName;
        this.employees = [];
    }

    addEmployee(employee: Employee): void {
        this.employees.push(employee);

        console.log(
            `${employee.name} added to ${this.departmentName} department.`
        );
    }

    displayDepartment(): void {
        console.log("\nDepartment Details");
        console.log("Department ID:", this.departmentId);
        console.log("Department Name:", this.departmentName);
        console.log("Total Employees:", this.employees.length);
    }
}

// Default export
export default Department;
