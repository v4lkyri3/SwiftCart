import { useState } from "react";
import { UseAuth } from "../auth/AuthContext";
import { createOrder } from "../api/orders";
import type { CreateOrderResponse } from "../api/orders";


export default function OrdersPage()
{
    const {token} = UseAuth();
    const [sku, setSku] = useState('SKU-1');
    const [quantity, setQuantity] = useState(1);
    const [unitPrice, setUnitPrice] = useState(10);
    const [idempotencyKey, setIdempotencyKey] = useState(() => crypto.randomUUID());
    const [order, setOrder] = useState<CreateOrderResponse | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [submitting, setSubmitting] = useState(false);

    const handleSubmit : React.ComponentProps<'form'>['onSubmit'] = async (e) => {
        e.preventDefault();

        if(!token)
            return;
        setError(null);
        setSubmitting(true);
        try {
            const result = await createOrder(
                [{productId:crypto.randomUUID(),sku,quantity,unitPrice}],
                idempotencyKey,
                token
            );

            setOrder(result);
            setIdempotencyKey(crypto.randomUUID());
        }

        catch (err) {
            setError(err instanceof Error? err.message : 'Order Failed');
        }
        finally {
            setSubmitting(false);
        }
    };

    return (
        <form onSubmit={handleSubmit}>
            <h2>Place Order</h2>

            <div>
                <label htmlFor="sku">SKU</label>
                <input id="sku" value={sku} onChange={(e) => setSku(e.target.value)}/>
            </div>

            <div>
                <label htmlFor="quatitiy">Quantity</label>
                <input id="quantity" type="number" min={1} value={quantity} onChange={(e) => setQuantity(Number(e.target.value))}/>
            </div>

            <div>
                <label htmlFor="unitPrice">Unit Price</label>
                <input id="unitPrice" type="unitPrce" min={0.01} step="0.01" value={unitPrice} onChange={(e) => setUnitPrice(Number(e.target.value))}/>
            </div>  

            { error && <p style={{color:'red'}}>{error}</p>}
            { order && (
                <p>
                    Order {order.id} is {order.status}, total is {order.totalAmount}
                </p>
            )}

            <button type="submit" disabled={submitting}>
                {submitting ? 'Placing..' : 'Place Order'}
            </button>
        </form>
    )
}