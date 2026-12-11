
class Animal {

    sound(): void {
        console.log("Animal makes a sound");
    }
}

class Dog extends Animal {

    override sound(): void {
        console.log("Dog barks");
    }
}

class Cat extends Animal {

    override sound(): void {
        console.log("Cat meows");
    }
}

class Cow extends Animal {

    override sound(): void {
        console.log("Cow moos");
    }
}

// Parent class references
let a1: Animal;

a1 = new Dog();
a1.sound();

a1 = new Cat();
a1.sound();

a1 = new Cow();
a1.sound();
