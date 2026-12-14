
import Employee, { EmployeeStatus } from "../models/Employee";
import { LogMethod } from "../decorators/LogMethod";

class EmployeeService {

    private employees: Employee[] = [];

    // Add Employee
    @LogMethod
    addEmployee(employee: Employee): void {

        if (!employee.validateEmployee()) {
            console.log("Invalid Employee Details!");
            return;
        }

        const exists = this.employees.some(
            emp => emp.id === employee.id
        );

        if (exists) {
            console.log("Employee ID already exists!");
            return;
        }

        this.employees.push(employee);

        console.log(
            `Employee ${employee.name} added successfully!`
        );
    }

    // Display Employees
    displayEmployees(): void {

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
    @LogMethod
    updateSalary(id: number, newSalary: number): void {

        const employee = this.employees.find(
            emp => emp.id === id
        );

        if (employee) {

            employee.salary = newSalary;

            console.log(
                `Salary updated successfully for ${employee.name}`
            );

        } else {
            console.log("Employee not found!");
        }
    }

    // Update Employee Status
    updateStatus(id: number, status: EmployeeStatus): void {

        const employee = this.employees.find(
            emp => emp.id === id
        );

        if (employee) {
            employee.status = status;
            console.log("Employee status updated!");
        } else {
            console.log("Employee not found!");
        }
    }

    // Delete Employee
    deleteEmployee(id: number): void {

        const index = this.employees.findIndex(
            emp => emp.id === id
        );

        if (index !== -1) {

            const removed = this.employees.splice(index, 1);

            console.log(
                `${removed[0].name} deleted successfully!`
            );

        } else {
            console.log("Employee not found!");
        }
    }

    // Find Employee
    findEmployee(id: number): Employee | undefined {

        return this.employees.find(
            emp => emp.id === id
        );
    }
}

// Default export
export default EmployeeService;
