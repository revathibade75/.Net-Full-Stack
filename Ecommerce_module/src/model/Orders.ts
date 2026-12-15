import { OrderType } from "../types/OrderType.js";

export class Order{
    OrderDetails:OrderType;
    constructor(OrderDetails:OrderType){
        this.OrderDetails=OrderDetails;
    }
    getOrderDetails():OrderType{
        return this.OrderDetails;
    }   
}