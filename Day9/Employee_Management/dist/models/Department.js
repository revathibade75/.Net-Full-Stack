"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
// Department class
class Department {
    constructor(departmentId, departmentName) {
        this.departmentId = departmentId;
        this.departmentName = departmentName;
        this.employees = [];
    }
    addEmployee(employee) {
        this.employees.push(employee);
        console.log(`${employee.name} added to ${this.departmentName} department.`);
    }
    displayDepartment() {
        console.log("\nDepartment Details");
        console.log("Department ID:", this.departmentId);
        console.log("Department Name:", this.departmentName);
        console.log("Total Employees:", this.employees.length);
    }
}
// Default export
exports.default = Department;
