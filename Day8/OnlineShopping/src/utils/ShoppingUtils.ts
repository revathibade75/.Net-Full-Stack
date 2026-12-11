
export namespace ShoppingUtils {

    // Calculate discount
    export function calculateDiscount(
        amount: number,
        percentage: number
    ): number {
        return amount * percentage / 100;
    }

    // Calculate total amount
    export function calculateTotal(
        price: number,
        quantity: number
    ): number {
        return price * quantity;
    }

    // Generate unique order ID
    export function generateOrderId(): string {
        return "ORD" + Date.now().toString();
    }
}
