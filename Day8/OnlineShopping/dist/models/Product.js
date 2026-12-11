"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Product = void 0;
class Product {
    constructor(productId, productName, price) {
        this.price = 0;
        this.productId = productId;
        this.productName = productName;
        this.setPrice(price);
    }
    // Getter methods
    getProductId() {
        return this.productId;
    }
    getProductName() {
        return this.productName;
    }
    getPrice() {
        return this.price;
    }
    // Setter methods
    setProductName(name) {
        this.productName = name;
    }
    setPrice(price) {
        if (price < 0) {
            throw new Error("Product price cannot be negative.");
        }
        this.price = price;
    }
    displayProduct() {
        console.log("Product ID:", this.productId);
        console.log("Product Name:", this.productName);
        console.log("Price: Rs.", this.price);
    }
}
exports.Product = Product;
