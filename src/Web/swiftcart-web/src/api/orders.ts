import { postJsonAuth } from "./client";

export type OrderItemInput = {
    productId : string,
    sku : string,
    quantity : number,
    unitPrice : number
};

export type CreateOrderResponse = {
    id : string,
    status : string,
    totalAmount : number
};

export function createOrder(
    items : OrderItemInput[],
    idempotencyKey : string,
    token : string
){
    return postJsonAuth<CreateOrderResponse>(
        '/api/orders',
        {currency: 'INR',items},
        token,
        {'Idempotency-Key' : idempotencyKey}
    );
}