export interface Address{
    id: number;
    label: string;
    line1: string;
    city: string;
    postalCode: string;
    isDefault: boolean;
}
export interface CreateAddressRequest{
    label: string;
    line1: string;
    city: string;
    postalCode: string;
    isDefault: boolean;
}