
// ==================================================
// 1. JAVASCRIPT INTRODUCTION AND TOKENS
// ==================================================

console.log("========== JAVASCRIPT TOKENS ==========");

// Identifiers: studentName, studentAge, studentMarks
// Keywords: let, const, var, function
// Literals: "Revathi", 21, true
// Operators: +, -, *, /, =, ===
// Separators: (), {}, [], ;, ,
// Comments: Single-line and multi-line comments

let studentName = "Revathi";
let studentAge = 21;
let studentMarks = 85;

console.log("Student Name:", studentName);
console.log("Student Age:", studentAge);
console.log("Student Marks:", studentMarks);

console.log("Total Marks:", studentMarks + 10);
console.log("Is Student Eligible:", studentMarks >= 40);


// ==================================================
// 2. VARIABLES: VAR, LET AND CONST
// ==================================================

console.log("\n========== VARIABLES ==========");

// VAR: Can be redeclared and reassigned
var collegeName = "SRGEC";
console.log("College:", collegeName);

var collegeName = "SRGEC Gudlavalleru";
console.log("Redeclared College:", collegeName);

collegeName = "Engineering College";
console.log("Reassigned College:", collegeName);


// LET: Can be reassigned but cannot be redeclared
let course = "B.Tech";
console.log("Course:", course);

course = "B.Tech CSE";
console.log("Reassigned Course:", course);


// CONST: Cannot be reassigned or redeclared
const studentId = "STU101";
console.log("Student ID:", studentId);

// A const object can have its properties modified.
const student = {
    name: "Revathi",
    department: "CSE"
};

student.department = "Computer Science";
console.log("Updated Department:", student.department);


// ==================================================
// 3. HOISTING
// ==================================================

console.log("\n========== HOISTING ==========");

// VAR HOISTING
console.log("Var before declaration:", hoistedStudent);

var hoistedStudent = "Revathi";

console.log("Var after declaration:", hoistedStudent);


// LET HOISTING
try {
    console.log(hoistedCourse);
    let hoistedCourse = "Computer Science";
} catch (error) {
    console.log("Let Hoisting Error:", error.name);
}


// CONST HOISTING
try {
    console.log(hoistedCollege);
    const hoistedCollege = "SRGEC";
} catch (error) {
    console.log("Const Hoisting Error:", error.name);
}


// ==================================================
// 4. JAVASCRIPT DATA TYPES
// ==================================================

console.log("\n========== DATA TYPES ==========");

let numberValue = 85;
let stringValue = "Revathi";
let booleanValue = true;
let undefinedValue;
let nullValue = null;
let bigIntValue = 12345678901234567890n;
let symbolValue = Symbol("Student ID");

let objectValue = {
    name: "Revathi",
    age: 21,
    course: "B.Tech CSE"
};

// Display values and their types

console.log("Number:", numberValue, typeof numberValue);

console.log("String:", stringValue, typeof stringValue);

console.log("Boolean:", booleanValue, typeof booleanValue);

console.log("Undefined:", undefinedValue, typeof undefinedValue);

console.log("Null:", nullValue, typeof nullValue);

console.log("BigInt:", bigIntValue, typeof bigIntValue);

console.log("Symbol:", symbolValue, typeof symbolValue);

console.log("Object:", objectValue, typeof objectValue);

// Note: typeof null returns "object" in JavaScript.


// ==================================================
// 5. ARRAYS AND BUILT-IN ARRAY FUNCTIONS
// ==================================================

console.log("\n========== ARRAY METHODS ==========");

// Creating an array containing 10 student names

let students = [
    "Revathi",
    "Sai",
    "Rani",
    "Kiran",
    "Priya",
    "Rahul",
    "Deepthi",
    "Arun",
    "Sneha",
    "Manoj"
];

console.log("Original Student Array:", students);


// 1. push(): Adds an element at the end

let pushArray = [...students];
pushArray.push("Kavya");

console.log("\n1. PUSH:", pushArray);


// 2. pop(): Removes the last element

let popArray = [...students];
popArray.pop();

console.log("\n2. POP:", popArray);


// 3. shift(): Removes the first element

let shiftArray = [...students];
shiftArray.shift();

console.log("\n3. SHIFT:", shiftArray);


// 4. unshift(): Adds an element at the beginning

let unshiftArray = [...students];
unshiftArray.unshift("Anjali");

console.log("\n4. UNSHIFT:", unshiftArray);


// 5. slice(): Extracts selected elements without modifying original array

let sliceArray = students.slice(1, 5);

console.log("\n5. SLICE:", sliceArray);
console.log("Original Array:", students);


// 6. splice(): Adds or removes elements from an array

let spliceArray = [...students];

spliceArray.splice(2, 1, "Varun");

console.log("\n6. SPLICE:", spliceArray);


// 7. indexOf(): Returns the index of an element

console.log("\n7. INDEXOF:");
console.log("Index of Rani:", students.indexOf("Rani"));


// 8. includes(): Checks whether an element exists

console.log("\n8. INCLUDES:");
console.log("Is Revathi available?", students.includes("Revathi"));


// 9. join(): Converts array elements into a string

console.log("\n9. JOIN:");
console.log(students.join(" | "));


// 10. concat(): Combines two arrays

let additionalStudents = ["Harsha", "Naveen"];

let combinedStudents = students.concat(additionalStudents);

console.log("\n10. CONCAT:", combinedStudents);


// 11. reverse(): Reverses array elements

let reverseArray = [...students];

reverseArray.reverse();

console.log("\n11. REVERSE:", reverseArray);


// 12. sort(): Sorts elements alphabetically

let sortArray = [...students];

sortArray.sort();

console.log("\n12. SORT:", sortArray);


// 13. forEach(): Executes a function for each element

console.log("\n13. FOREACH:");

students.forEach((name, index) => {
    console.log(index + 1, name);
});


// 14. map(): Creates a new array by transforming elements

let upperCaseStudents = students.map(name => name.toUpperCase());

console.log("\n14. MAP:", upperCaseStudents);


// 15. filter(): Returns elements matching a condition

let filteredStudents = students.filter(name => name.length > 5);

console.log("\n15. FILTER:", filteredStudents);


// 16. find(): Returns the first matching element

let foundStudent = students.find(name => name.startsWith("S"));

console.log("\n16. FIND:", foundStudent);


// ==================================================
// 6. STUDENT INFORMATION MANAGEMENT APPLICATION
// ==================================================

console.log("\n========== STUDENT MANAGEMENT ==========");

console.log("Student Name:", student.name);
console.log("Student Department:", student.department);
console.log("Student ID:", studentId);

console.log("\nAll Student Names:");

students.forEach((name, index) => {
    console.log(`${index + 1}. ${name}`);
});

console.log("\n========== PROGRAM COMPLETED ==========");


// ==================================================
// 7. DISPLAY STUDENTS IN HTML PAGE
// ==================================================

let studentList = [...students];

function displayStudents() {

    const studentContainer = document.getElementById("studentList");

    studentContainer.innerHTML = "";

    studentList.forEach(name => {

        const studentElement = document.createElement("div");

        studentElement.className = "student-item";

        studentElement.textContent = name;

        studentContainer.appendChild(studentElement);
    });
}


// Add a new student
function addStudent() {

    const newStudent = prompt("Enter student name:");

    if (newStudent && newStudent.trim() !== "") {

        studentList.push(newStudent.trim());

        displayStudents();

        logOutput("Added Student: " + newStudent.trim());
    }
}


// Remove the last student
function removeStudent() {

    if (studentList.length > 0) {

        const removedStudent = studentList.pop();

        displayStudents();

        logOutput("Removed Student: " + removedStudent);

    } else {

        alert("No students available!");
    }
}


// Sort student names
function sortStudents() {

    studentList.sort();

    displayStudents();

    logOutput("Students sorted alphabetically.");
}


// Reverse student names
function reverseStudents() {

    studentList.reverse();

    displayStudents();

    logOutput("Student order reversed.");
}


// Reset the student list
function resetStudents() {

    studentList = [...students];

    displayStudents();

    logOutput("Student list reset successfully.");
}


// Display interactive messages in the webpage and browser console
function logOutput(message) {

    console.log(message);

    const output = document.getElementById("output");

    output.textContent += "\n" + message;
}


// Clear webpage output
function clearOutput() {

    document.getElementById("output").textContent =
        "Output cleared. Open browser console to see program results.";
}


// Initial display
displayStudents();

document.getElementById("output").textContent =
    "Student Information Management Application is ready.\n" +
    "Open Browser Console (F12) to view all JavaScript demonstrations.";
