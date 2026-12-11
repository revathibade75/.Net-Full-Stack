"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Order = void 0;
class Order {
    constructor(orderId, customerId, productName, quantity, totalAmount) {
        this.orderId = orderId;
        this.customerId = customerId;
        this.productName = productName;
        this.quantity = quantity;
        this.totalAmount = totalAmount;
    }
    displayOrder() {
        console.log("Order ID:", this.orderId);
        console.log("Customer ID:", this.customerId);
        console.log("Product:", this.productName);
        console.log("Quantity:", this.quantity);
        console.log("Total Amount: Rs.", this.totalAmount);
    }
}
exports.Order = Order;
