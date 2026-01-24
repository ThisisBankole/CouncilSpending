export interface Council {
  id: number;
  slug: string;
  displayName: string;
  totalSpending: number;
  transactionCount: number;
  dateRange: {
    start: string;
    end: string;
  };
}

export interface Transaction {
  id: number;
  date: string;
  vendor: string;
  amount: number;
  category: string;
  purpose?: string;
  councilName: string;
}

export interface Vendor {
  name: string;
  totalAmount: number;
  paymentCount: number;
}

export interface MonthlySpending {
  month: string;
  amount: number;
}