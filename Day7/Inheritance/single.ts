
class Person {
    name: string;

    constructor(name: string) {
        this.name = name;
    }

    displayPerson(): void {
        console.log("Person Name:", this.name);
    }
}

class Student extends Person {
    rollNo: number;

    constructor(name: string, rollNo: number) {
        super(name);
        this.rollNo = rollNo;
    }

    displayStudent(): void {
        console.log("Roll Number:", this.rollNo);
    }
}

let s1 = new Student("Revathi", 101);

s1.displayPerson();
s1.displayStudent();
