"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
const Product_1 = require("./models/Product");
const Customer_1 = require("./models/Customer");
const Admin_1 = require("./models/Admin");
const Storage_1 = require("./generics/Storage");
// Create generic storage
const productStorage = new Storage_1.Storage();
const customerStorage = new Storage_1.Storage();
const orderStorage = new Storage_1.Storage();
console.log("=================================");
console.log("   ONLINE SHOPPING MANAGEMENT");
console.log("=================================");
// Create Admin
const admin = new Admin_1.Admin(101, "Revathi", "admin@gmail.com", productStorage);
// Admin login and role
console.log("\n--- ADMIN DETAILS ---");
admin.login();
admin.displayRole();
// Admin adds products
console.log("\n--- ADD PRODUCTS ---");
admin.addProduct(new Product_1.Product(1, "Laptop", 50000));
admin.addProduct(new Product_1.Product(2, "Mobile", 20000));
admin.addProduct(new Product_1.Product(3, "Headphones", 2000));
// Display products
console.log("\n--- PRODUCT LIST ---");
productStorage.getAllItems().forEach(product => {
    product.displayProduct();
});
// Update product
console.log("\n--- UPDATE PRODUCT ---");
admin.updateProduct(2, "Smartphone", 25000);
// Display updated products
console.log("\n--- UPDATED PRODUCTS ---");
productStorage.getAllItems().forEach(product => {
    product.displayProduct();
});
// Create Customer
const customer = new Customer_1.Customer(201, "Sai", "sai@gmail.com", productStorage, orderStorage);
// Store customer using generic storage
customerStorage.addItem(customer);
// Customer login and role
console.log("\n--- CUSTOMER DETAILS ---");
customer.login();
customer.displayRole();
// Customer views products
customer.viewProducts();
// Method overloading - Order format 1
console.log("\n--- ORDER 1 ---");
customer.placeOrder("Laptop");
// Method overloading - Order format 2
console.log("\n--- ORDER 2 ---");
customer.placeOrder("Smartphone", 2);
// Method overloading - Order format 3
console.log("\n--- ORDER 3 ---");
customer.placeOrder("Headphones", 3, "SAVE10");
// View customer orders
customer.viewOrders();
// Display generic storage information
console.log("\n--- GENERIC STORAGE ---");
console.log("Total Products:", productStorage.getAllItems().length);
console.log("Total Customers:", customerStorage.getAllItems().length);
console.log("Total Orders:", orderStorage.getAllItems().length);
// Delete product
console.log("\n--- DELETE PRODUCT ---");
admin.deleteProduct(3);
// Display final products
console.log("\n--- FINAL PRODUCT LIST ---");
productStorage.getAllItems().forEach(product => {
    product.displayProduct();
});
console.log("\n=================================");
console.log("   APPLICATION COMPLETED");
console.log("=================================");
