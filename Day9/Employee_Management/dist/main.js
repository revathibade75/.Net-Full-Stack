"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const Employee_1 = __importDefault(require("./models/Employee"));
const Department_1 = __importDefault(require("./models/Department"));
const Manager_1 = __importDefault(require("./models/Manager"));
const EmployeeService_1 = __importDefault(require("./services/EmployeeService"));
// Create Employee Service
const employeeService = new EmployeeService_1.default();
// Create Department
const department = new Department_1.default(101, "Software Development");
// Create Employees
const emp1 = new Employee_1.default(1, "Revathi", "revathi@gmail.com", 35000, ["TypeScript", "JavaScript", "HTML", "CSS"]);
const emp2 = new Employee_1.default(2, "Sai", "sai@gmail.com", 40000, ["Java", "Python", "SQL"]);
const emp3 = new Employee_1.default(3, "Rani", "rani@gmail.com", 45000, ["C#", "TypeScript", "Angular"]);
// Add Employees
console.log("\n========== ADD EMPLOYEES ==========");
employeeService.addEmployee(emp1);
employeeService.addEmployee(emp2);
employeeService.addEmployee(emp3);
// Add employees to department
department.addEmployee(emp1);
department.addEmployee(emp2);
department.addEmployee(emp3);
// Display Department
department.displayDepartment();
// Display Employees
employeeService.displayEmployees();
// Update Salary
console.log("\n========== UPDATE SALARY ==========");
employeeService.updateSalary(1, 50000);
// Update Employee Status
employeeService.updateStatus(2, "On Leave");
// Display Updated Employee
employeeService.displayEmployees();
// Find Employee
console.log("\n========== SEARCH EMPLOYEE ==========");
const searchedEmployee = employeeService.findEmployee(2);
if (searchedEmployee) {
    console.log(searchedEmployee.getDetails());
}
// Create Manager
console.log("\n========== MANAGER DETAILS ==========");
const manager = new Manager_1.default(101, "Arun", "arun@gmail.com", 75000, ["Leadership", "Project Management", "TypeScript"], 10);
manager.displayManagerDetails();
// Delete Employee
console.log("\n========== DELETE EMPLOYEE ==========");
employeeService.deleteEmployee(3);
// Final Employee List
employeeService.displayEmployees();
console.log("\nEmployee Management Application Completed!");
