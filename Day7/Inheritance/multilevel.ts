
export {};

// Parent class
class Animal {

    eat(): void {
        console.log("Animal is eating");
    }
}

// Child class
class Dog extends Animal {

    bark(): void {
        console.log("Dog is barking");
    }
}

// Grandchild class
class Puppy extends Dog {

    weep(): void {
        console.log("Puppy is weeping");
    }
}

// Object creation
let p1 = new Puppy();

// Calling methods
p1.eat();
p1.bark();
p1.weep();
