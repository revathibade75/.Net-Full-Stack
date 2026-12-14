
import Employee from "./models/Employee";
import Department from "./models/Department";
import Manager from "./models/Manager";
import EmployeeService from "./services/EmployeeService";

// Create Employee Service
const employeeService = new EmployeeService();

// Create Department
const department = new Department(
    101,
    "Software Development"
);

// Create Employees
const emp1 = new Employee(
    1,
    "Revathi",
    "revathi@gmail.com",
    35000,
    ["TypeScript", "JavaScript", "HTML", "CSS"]
);

const emp2 = new Employee(
    2,
    "Sai",
    "sai@gmail.com",
    40000,
    ["Java", "Python", "SQL"]
);

const emp3 = new Employee(
    3,
    "Rani",
    "rani@gmail.com",
    45000,
    ["C#", "TypeScript", "Angular"]
);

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

const manager = new Manager(
    101,
    "Arun",
    "arun@gmail.com",
    75000,
    ["Leadership", "Project Management", "TypeScript"],
    10
);

manager.displayManagerDetails();

// Delete Employee
console.log("\n========== DELETE EMPLOYEE ==========");

employeeService.deleteEmployee(3);

// Final Employee List
employeeService.displayEmployees();

console.log("\nEmployee Management Application Completed!");
