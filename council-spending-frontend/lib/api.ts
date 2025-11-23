import { Council, Transaction, Vendor, MonthlySpending } from '@/types';

const API_BASE = process.env.NEXT_PUBLIC_API_BASE_LOCAL ?? process.env.NEXT_PUBLIC_API_BASE_PROD;
export async function getCouncils(): Promise<Council[]> {
  const response = await fetch(`${API_BASE}/councils`, {
    cache: 'no-store'
  });
  if (!response.ok) throw new Error('Failed to fetch councils');
  return response.json();
}

export async function getCouncilBySlug(slug: string): Promise<Council> {
  const response = await fetch(`${API_BASE}/councils/${slug}`);
  if (!response.ok) throw new Error('Failed to fetch council');
  return response.json();
}

export async function getCouncilTransactions(
  slug: string,
  filters: {
    page?: number;
    pageSize?: number;
    startDate?: string;
    endDate?: string;
    minAmount?: number;
    maxAmount?: number;
    vendorSearch?: string;
    category?: string;
    sortBy?: string;
    sortOrder?: string;
  }
): Promise<{
  transactions: Transaction[];
  totalCount: number;
  totalPages: number;
  currentPage: number;
  coverageStartDate?: string;
  coverageEndDate?: string;
}> {
  const params = new URLSearchParams({
    council: slug,
    page: (filters.page || 1).toString(),
    pageSize: (filters.pageSize || 50).toString(),
  });

  if (filters.startDate) params.append('startDate', filters.startDate);
  if (filters.endDate) params.append('endDate', filters.endDate);
  if (filters.minAmount) params.append('minAmount', filters.minAmount.toString());
  if (filters.maxAmount) params.append('maxAmount', filters.maxAmount.toString());
  if (filters.vendorSearch) params.append('vendorSearch', filters.vendorSearch);
  if (filters.category) params.append('category', filters.category);
  if (filters.sortBy) params.append('sortBy', filters.sortBy);
  if (filters.sortOrder) params.append('sortOrder', filters.sortOrder);

  const response = await fetch(`${API_BASE}/transactions?${params.toString()}`);
  if (!response.ok) throw new Error('Failed to fetch transactions');
  
  const data = await response.json();
  return {
    transactions: data.transactions,
    totalCount: data.totalCount,
    totalPages: data.totalPages,
    currentPage: data.page,
    coverageStartDate: data.coverageStartDate,
    coverageEndDate: data.coverageEndDate,
  };
}


export async function getCouncilTopVendors(slug: string): Promise<Vendor[]> {
  const response = await fetch(`${API_BASE}/councils/${slug}/vendors/top`);
  if (!response.ok) throw new Error('Failed to fetch vendors');
  return response.json();
}

export async function getCouncilMonthlySpending(slug: string): Promise<MonthlySpending[]> {
  const response = await fetch(`${API_BASE}/councils/${slug}/spending/monthly`);
  if (!response.ok) throw new Error('Failed to fetch monthly spending');
  return response.json();
}

export async function getTransactionDetails(id: number): Promise<{
  councilName: string;
  nativeData: Record<string, string>;
}> {
  const response = await fetch(`${API_BASE}/transactions/${id}`);
  if (!response.ok) throw new Error('Failed to fetch transaction details');
  return response.json();
}