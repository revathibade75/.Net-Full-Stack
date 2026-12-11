
interface Father {
    fatherProperty(): void;
}

interface Mother {
    motherProperty(): void;
}

class Child implements Father, Mother {

    fatherProperty(): void {
        console.log("Inherited characteristics from Father");
    }

    motherProperty(): void {
        console.log("Inherited characteristics from Mother");
    }

    display(): void {
        console.log("Child has characteristics of both parents");
    }
}

let r1 = new Child();

r1.fatherProperty();
r1.motherProperty();
r1.display();
