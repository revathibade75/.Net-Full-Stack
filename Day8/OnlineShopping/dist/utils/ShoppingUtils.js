"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.ShoppingUtils = void 0;
var ShoppingUtils;
(function (ShoppingUtils) {
    // Calculate discount
    function calculateDiscount(amount, percentage) {
        return amount * percentage / 100;
    }
    ShoppingUtils.calculateDiscount = calculateDiscount;
    // Calculate total amount
    function calculateTotal(price, quantity) {
        return price * quantity;
    }
    ShoppingUtils.calculateTotal = calculateTotal;
    // Generate unique order ID
    function generateOrderId() {
        return "ORD" + Date.now().toString();
    }
    ShoppingUtils.generateOrderId = generateOrderId;
})(ShoppingUtils || (exports.ShoppingUtils = ShoppingUtils = {}));
