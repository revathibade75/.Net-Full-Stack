"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Admin = void 0;
const User_1 = require("./User");
class Admin extends User_1.User {
    constructor(userId, name, email, products) {
        super(userId, name, email);
        this.products = products;
    }
    displayRole() {
        console.log("Role: Administrator");
        console.log("Admin Name:", this.name);
        this.checkAccountStatus();
    }
    // Add Product
    addProduct(product) {
        this.products.addItem(product);
        console.log("Product added successfully.");
    }
    // Update Product
    updateProduct(productId, newName, newPrice) {
        const product = this.products.getAllItems().find(p => p.getProductId() === productId);
        if (!product) {
            console.log("Product not found!");
            return;
        }
        try {
            product.setPrice(newPrice);
            product.setProductName(newName);
            console.log("Product updated successfully.");
        }
        catch (error) {
            console.log(error instanceof Error ? error.message : error);
        }
    }
    // Delete Product
    deleteProduct(productId) {
        const index = this.products.getAllItems().findIndex(p => p.getProductId() === productId);
        if (index === -1) {
            console.log("Product not found!");
            return;
        }
        this.products.removeItem(index);
        console.log("Product deleted successfully.");
    }
}
exports.Admin = Admin;
