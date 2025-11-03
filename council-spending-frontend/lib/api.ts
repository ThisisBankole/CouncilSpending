import { Council, Transaction, Vendor, MonthlySpending } from '@/types';

const API_BASE = 'http://council-spending.uksouth.azurecontainer.io:8080/api';

export async function getCouncils(): Promise<Council[]> {
  const response = await fetch(`${API_BASE}/councils`);
  if (!response.ok) throw new Error('Failed to fetch councils');
  return response.json();
}

export async function getCouncilBySlug(slug: string): Promise<Council> {
  const response = await fetch(`${API_BASE}/councils/${slug}`);
  if (!response.ok) throw new Error('Failed to fetch council');
  return response.json();
}

export async function getCouncilTransactions(slug: string): Promise<Transaction[]> {
  const response = await fetch(`${API_BASE}/councils/${slug}/transactions`);
  if (!response.ok) throw new Error('Failed to fetch transactions');
  return response.json();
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