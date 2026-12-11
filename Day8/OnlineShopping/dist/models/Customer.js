"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Customer = void 0;
const User_1 = require("./User");
const Order_1 = require("./Order");
const ShoppingUtils_1 = require("../utils/ShoppingUtils");
class Customer extends User_1.User {
    constructor(userId, name, email, products, orders) {
        super(userId, name, email);
        this.products = products;
        this.orders = orders;
    }
    // Method overriding
    displayRole() {
        console.log("Role: Customer");
        console.log("Customer Name:", this.name);
        this.checkAccountStatus();
    }
    // View available products
    viewProducts() {
        console.log("\n--- Available Products ---");
        this.products.getAllItems().forEach(product => {
            product.displayProduct();
            console.log("-------------------");
        });
    }
    placeOrder(productName, quantity = 1, couponCode) {
        if (quantity <= 0 || !Number.isInteger(quantity)) {
            console.log("Invalid quantity.");
            return;
        }
        const product = this.products.getAllItems().find(p => p.getProductName().toLowerCase() ===
            productName.toLowerCase());
        if (!product) {
            console.log("Product not found!");
            return;
        }
        const subtotal = ShoppingUtils_1.ShoppingUtils.calculateTotal(product.getPrice(), quantity);
        let discount = 0;
        if (couponCode === "SAVE10") {
            discount = ShoppingUtils_1.ShoppingUtils.calculateDiscount(subtotal, 10);
        }
        else if (couponCode) {
            console.log("Invalid coupon code. No discount applied.");
        }
        const finalAmount = subtotal - discount;
        const order = new Order_1.Order(ShoppingUtils_1.ShoppingUtils.generateOrderId(), this.userId, productName, quantity, finalAmount);
        this.orders.addItem(order);
        console.log("\n--- Order Placed Successfully ---");
        console.log("Product:", productName);
        console.log("Quantity:", quantity);
        console.log("Subtotal: Rs.", subtotal);
        console.log("Discount: Rs.", discount);
        console.log("Final Amount: Rs.", finalAmount);
        console.log("Coupon:", couponCode || "Not Applied");
        console.log("Order ID:", order.orderId);
    }
    viewOrders() {
        console.log("\n--- Customer Orders ---");
        const customerOrders = this.orders.getAllItems().filter(order => order.customerId === this.userId);
        if (customerOrders.length === 0) {
            console.log("No orders found.");
            return;
        }
        customerOrders.forEach(order => order.displayOrder());
    }
}
exports.Customer = Customer;
