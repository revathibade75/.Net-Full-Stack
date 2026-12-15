export interface OrderType{
    orderId:number,
    productName:string,
    quantity:number,
    readonly price:number,
    readonly totalPrice:number,
}