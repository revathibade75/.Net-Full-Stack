"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
Object.defineProperty(exports, "__esModule", { value: true });
const LogMethod_1 = require("../decorators/LogMethod");
class EmployeeService {
    constructor() {
        this.employees = [];
    }
    // Add Employee
    addEmployee(employee) {
        if (!employee.validateEmployee()) {
            console.log("Invalid Employee Details!");
            return;
        }
        const exists = this.employees.some(emp => emp.id === employee.id);
        if (exists) {
            console.log("Employee ID already exists!");
            return;
        }
        this.employees.push(employee);
        console.log(`Employee ${employee.name} added successfully!`);
    }
    // Display Employees
    displayEmployees() {
        console.log("\n========== EMPLOYEE LIST ==========");
        if (this.employees.length === 0) {
            console.log("No employees available.");
            return;
        }
        this.employees.forEach(employee => {
            console.log(employee.getDetails());
        });
    }
    // Update Salary
    updateSalary(id, newSalary) {
        const employee = this.employees.find(emp => emp.id === id);
        if (employee) {
            employee.salary = newSalary;
            console.log(`Salary updated successfully for ${employee.name}`);
        }
        else {
            console.log("Employee not found!");
        }
    }
    // Update Employee Status
    updateStatus(id, status) {
        const employee = this.employees.find(emp => emp.id === id);
        if (employee) {
            employee.status = status;
            console.log("Employee status updated!");
        }
        else {
            console.log("Employee not found!");
        }
    }
    // Delete Employee
    deleteEmployee(id) {
        const index = this.employees.findIndex(emp => emp.id === id);
        if (index !== -1) {
            const removed = this.employees.splice(index, 1);
            console.log(`${removed[0].name} deleted successfully!`);
        }
        else {
            console.log("Employee not found!");
        }
    }
    // Find Employee
    findEmployee(id) {
        return this.employees.find(emp => emp.id === id);
    }
}
__decorate([
    LogMethod_1.LogMethod
], EmployeeService.prototype, "addEmployee", null);
__decorate([
    LogMethod_1.LogMethod
], EmployeeService.prototype, "updateSalary", null);
// Default export
exports.default = EmployeeService;
