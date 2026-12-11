
class Employee {
    name: string;

    constructor(name: string) {
        this.name = name;
    }

    displayName(): void {
        console.log("Employee Name:", this.name);
    }
}

class Developer extends Employee {
    writeCode(): void {
        console.log(this.name, "is developing software");
    }
}

class Tester extends Employee {
    testSoftware(): void {
        console.log(this.name, "is testing software");
    }
}

class Manager extends Employee {
    manageTeam(): void {
        console.log(this.name, "is managing the team");
    }
}

let d1 = new Developer("Ravi");
let t1 = new Tester("Priya");
let m1 = new Manager("Kiran");

d1.displayName();
d1.writeCode();

t1.displayName();
t1.testSoftware();

m1.displayName();
m1.manageTeam();
