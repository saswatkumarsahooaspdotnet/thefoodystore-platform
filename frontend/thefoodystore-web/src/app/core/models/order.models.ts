export interface CartItem{
    menuItemId: number;
    name: string;
    unitPrice: number;
    quantity: number;
}
export interface PlaceOrderItemRequest{
    menuItemId: number;
    quantity: number;
}
export interface PlaceOrderRequest{
    restaurantId: number;
    addressId:number;
    idempotencyKey: string;
    items: PlaceOrderItemRequest[];
}
export interface OrderItem {
  menuItemId: number;
  itemName: string;
  unitPrice: number;
  quantity: number;
  lineTotal: number;
}

export interface Order {
  id: string;
  restaurantId: number;
  restaurantName: string;
  deliveryAddress: string;
  status: string;
  subtotalAmount: number;
  deliveryFee: number;
  taxAmount: number;
  totalAmount: number;
  createdAtUtc: string;
  items: OrderItem[];
}