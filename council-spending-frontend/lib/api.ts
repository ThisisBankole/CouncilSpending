import { Council, Transaction, Vendor, MonthlySpending } from '@/types';

const API_BASE = 'http://council-spending.uksouth.azurecontainer.io:8080/api';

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
  page: number = 1, 
  pageSize: number = 50
): Promise<{
  transactions: Transaction[];
  totalCount: number;
  totalPages: number;
  currentPage: number;
  startDate?: string;
  endDate?: string;
}> {
  const response = await fetch(
    `${API_BASE}/transactions?council=${slug}&page=${page}&pageSize=${pageSize}`
  );
  console.log('Fetching transactions from:', `${API_BASE}/transactions?council=${slug}&page=${page}&pageSize=${pageSize}`);
  console.log('Response status:', response.status);

  if (!response.ok) throw new Error('Failed to fetch transactions');
  const data = await response.json();
  return {
    transactions: data.transactions,
    totalCount: data.count,
    totalPages: data.totalPages,
    currentPage: data.page,
    startDate: data.startDate,
    endDate: data.endDate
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