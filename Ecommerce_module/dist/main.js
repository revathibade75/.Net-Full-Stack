// import{callUsers} from './model/Users.js';
// import{Product} from './model/Product.js';
// import{Order} from './model/Orders.js';
// let user=callUsers({name:"Revathi",phoneNo:8897894375,age:20,email:"revathibade75@gmail.com",address:"123 Main St"})
// console.log(user);
//  let order1=new Order({orderId:1,productName:"Mobile",quantity:2,price:20000,totalPrice:40000});
// console.log(order1.getOrderDetails());
// class Display extends Product{
//     static callProductProperties(){
//         let p1=new Product({name:"Mobile",brand:"Samsung",price:20000});
//         console.log(p1.getProductDetails());
//         p1.productDetails.name="Laptop";
//         p1.productDetails.brand="HP";
//         console.log("Updated Product Details:", p1.getProductDetails());
//     }
//     static callOrderProperties(){
//         let o1=new Order({orderId:2,productName:"Laptop",quantity:1,price:50000,totalPrice:50000});
//         console.log(o1.getOrderDetails());
//         o1.OrderDetails.productName="Tablet";
//         o1.OrderDetails.quantity=3;
//         console.log("Updated Order Details:", o1.getOrderDetails());
//     }
// }
import { college } from './decorator/University.js';
import { Subject } from './decorator/University.js';
new college("ABC College");
new Subject("Mathematics");
//# sourceMappingURL=main.js.map