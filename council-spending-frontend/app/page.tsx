'use client';

import { useState, useEffect} from 'react';
import { Search, ChevronLeft, ChevronRight, X, SlidersHorizontal } from 'lucide-react';
import { getCouncilTransactions, getTransactionDetails } from '@/lib/api';
import { Transaction } from '@/types';
import Navigation from '@/components/Navigation';

const COUNCILS = [
  { id: 2, slug: 'bolton', displayName: 'Bolton' },
  { id: 3, slug: 'bury', displayName: 'Bury' },
  { id: 1, slug: 'manchester', displayName: 'Manchester' },
  { id: 12, slug: 'salford', displayName: 'Salford' },
  { id: 5, slug: 'trafford', displayName: 'Trafford' },
  { id: 4, slug: 'wigan', displayName: 'Wigan' },
  { id: 15, slug: 'oldham', displayName: 'Oldham' },
  { id: 16, slug: 'tameside', displayName: 'Tameside' },
  { id: 18, slug: 'rochdale', displayName: 'Rochdale' },
  { id: 20, slug: 'stockport', displayName: 'Stockport' },
];


function debounce<T extends (...args: string[] | number[] | unknown[]) => void>(
  func: T,
  wait: number
): (...args: Parameters<T>) => void {
  let timeout: NodeJS.Timeout;
  return (...args: Parameters<T>) => {
    clearTimeout(timeout);
    timeout = setTimeout(() => func(...args), wait);
  };
}

export default function TransactionsPage() {
  const [selectedCouncil, setSelectedCouncil] = useState<string>('manchester');
  const [transactions, setTransactions] = useState<Transaction[]>([]);
  const [currentPage, setCurrentPage] = useState(1);
  const [totalPages, setTotalPages] = useState(0);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [coverageStartDate, setCoverageStartDate] = useState<string>('');
  const [coverageEndDate, setCoverageEndDate] = useState<string>('');
  
  // Filter state
  const [appliedFilters, setAppliedFilters] = useState({
    vendorSearch: '',
    startDate: '',
    endDate: '',
    minAmount: undefined as number | undefined,
    maxAmount: undefined as number | undefined,
    category: '',
    sortBy: 'date',
    sortOrder: 'desc',
  });

  const [draftFilters, setDraftFilters] = useState({
    vendorSearch: '',
    startDate: '',
    endDate: '',
    minAmount: undefined as number | undefined,
    maxAmount: undefined as number | undefined,
    category: '',
    sortBy: 'date',
    sortOrder: 'desc',
  });

  // Show/hide filters panel
  const [showFilters, setShowFilters] = useState(false);
  
  
  const [selectedTransaction, setSelectedTransaction] = useState<{
    councilName: string;
    nativeData: Record<string, string>;
  } | null>(null);
  const [loadingDetails, setLoadingDetails] = useState(false);
  
  const pageSize = 50;

  // Fetch transactions function
  const fetchTransactions = async () => {
    if (!selectedCouncil) return;
    
    setLoading(true);
    setError(null);
    try {
      const data = await getCouncilTransactions(selectedCouncil, {
        page: currentPage,
        pageSize,
        ...appliedFilters,
      });
      
      setTransactions(data.transactions);
      setTotalPages(data.totalPages);
      setTotalCount(data.totalCount);

      if (data.coverageStartDate) setCoverageStartDate(data.coverageStartDate);
      if (data.coverageEndDate) setCoverageEndDate(data.coverageEndDate);
      
    } catch (err) {
      console.error('Error fetching transactions:', err);
      setError(err instanceof Error ? err.message : 'Failed to load transactions');
    } finally {
      setLoading(false);
    }
  };

  

  useEffect(() => {
    setCurrentPage(1);
    const defaultFilters = {
      vendorSearch: '',
      startDate: '',
      endDate: '',
      minAmount: undefined,
      maxAmount: undefined,
      category: '',
      sortBy: 'date',
      sortOrder: 'desc',
    };
    setAppliedFilters(defaultFilters);
    setDraftFilters(defaultFilters);
  }, [selectedCouncil]);

  // Fetch when page changes or filters change (non-debounced filters)
    useEffect(() => {
    fetchTransactions();
  }, [selectedCouncil, currentPage, appliedFilters]);

 const updateDraftFilter = (key: string, value: string | number | undefined) => {
    setDraftFilters(prev => ({ ...prev, [key]: value }));
  };



  const applyFilters = () => {
    setCurrentPage(1);
    setAppliedFilters({ ...draftFilters });
    setShowFilters(false); 
  };


  const clearFilters = () => {
    const defaultFilters = {
      vendorSearch: '',
      startDate: '',
      endDate: '',
      minAmount: undefined,
      maxAmount: undefined,
      category: '',
      sortBy: 'date',
      sortOrder: 'desc',
    };
    setDraftFilters(defaultFilters);
    setCurrentPage(1);
    setAppliedFilters(defaultFilters);
  };


  const handleRowClick = async (transactionId: number) => {
    setLoadingDetails(true);
    try {
      const details = await getTransactionDetails(transactionId);
      setSelectedTransaction(details);
    } catch (err) {
      console.error('Error fetching transaction details:', err);
    } finally {
      setLoadingDetails(false);
    }
  };

  const closeModal = () => {
    setSelectedTransaction(null);
  };

  const formatCurrency = (amount: number) => {
    return new Intl.NumberFormat('en-GB', {
      style: 'currency',
      currency: 'GBP',
    }).format(amount);
  };

  const formatDate = (dateString: string) => {
    if (!dateString) return '-';
    return new Date(dateString).toLocaleDateString('en-GB', {
      day: '2-digit',
      month: 'short',
      year: 'numeric',
    });
  };

  const selectedCouncilName = COUNCILS.find(c => c.slug === selectedCouncil)?.displayName || '';



  const hasFilterChanges = JSON.stringify(draftFilters) !== JSON.stringify(appliedFilters);

  return (
    <>
      <Navigation />
      <div className="min-h-screen bg-brand-gray-900 py-8 px-4">
        <div className="max-w-7xl mx-auto">
          <div className="mb-8 flex items-center justify-between">
            <p className="text-brand-gray-400 font-slab text-sm">
              View and search spending data across local authorities
            </p>
            <button
              onClick={() => setShowFilters(!showFilters)}
              className="flex items-center gap-2 px-4 py-2 bg-brand-gray-800 border border-brand-gray-700 text-gray-100 rounded-lg hover:bg-brand-gray-700 transition-colors"
            >
              <SlidersHorizontal className="w-5 h-5" />
              {showFilters ? 'Hide' : 'Show'} Filters
            </button>
          </div>

          <div className="bg-brand-gray-800 rounded-lg shadow-md p-6 mb-6">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label htmlFor="council" className="block text-sm font-medium text-brand-gray-300 mb-2">
                  Select Council
                </label>
                <select
                  id="council"
                  value={selectedCouncil}
                  onChange={(e) => setSelectedCouncil(e.target.value)}
                  className="w-full px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-brand-blue-500 placeholder:text-brand-gray-400 font-normal"
                >
                  {COUNCILS.map((council) => (
                    <option key={council.id} value={council.slug}>
                      {council.displayName}
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <label htmlFor="search" className="block text-sm font-medium text-brand-gray-300 mb-2">
                  Search Vendor
                </label>
                <div className="relative">
                  <Search className="absolute left-3 top-1/2 -translate-y-1/2 text-brand-gray-400 w-5 h-5" />
                  <input
                    id="search"
                    type="text"
                    placeholder="Search vendor name..."
                    value={appliedFilters.vendorSearch}
                    onChange={(e) =>{
                      const searchValue = e.target.value;
                      setDraftFilters(prev => ({ ...prev, vendorSearch: searchValue }));
                      setAppliedFilters(prev => ({ ...prev, vendorSearch: searchValue }));
                      setCurrentPage(1);

                    }}
                    className="w-full pl-10 pr-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-brand-blue-500 placeholder:text-brand-gray-400"
                  />
                </div>
              </div>
            </div>
          </div>

          {/* Advanced Filters Panel */}
          {showFilters && (
              <div className="bg-brand-gray-800 rounded-lg shadow-md p-4 md:p-6 mb-6 border border-brand-gray-700 space-y-4">
              <div className="flex items-center justify-between mb-4">
                 <h2 className="text-base md:text-lg font-semibold text-gray-100">Filters</h2>
                <button
                  onClick={clearFilters}
                  className="text-xs md:text-sm text-brand-blue-400 hover:text-brand-blue-300 transition-colors"
                >
                  Clear All
                </button>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-3 md:gap-4">
                {/* Start Date */}
                <div>
                  <label className="block text-xs md:text-sm font-medium text-brand-gray-300 mb-2">
                    Start Date
                  </label>
                  <input
                    aria-label='start date'
                    type="date"
                    value={draftFilters.startDate}
                    onChange={(e) => updateDraftFilter('startDate', e.target.value)}
                    className="w-full px-3 md:px-4 py-2.5 md:py-2 text-sm md:text-base bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-brand-blue-500"
                  />
                </div>

                {/* End Date */}
                <div>
                  <label className="block text-xs md:text-sm font-medium text-brand-gray-300 mb-2">
                    End Date
                  </label>
                  <input
                    aria-label='end date'
                    type="date"
                    value={draftFilters.endDate}
                    onChange={(e) => updateDraftFilter('endDate', e.target.value)}
                    className="w-full px-3 md:px-4 py-2.5 md:py-2 text-sm md:text-base bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-brand-blue-500"
                  />
                </div>

                {/* Min Amount */}
                <div>
                  <label className="block text-xs md:text-sm font-medium text-brand-gray-300 mb-2">
         
                    Min Amount (£)
                  </label>
                  <input
                    type="number"
                    value={draftFilters.minAmount || ''}
                    onChange={(e) => updateDraftFilter('minAmount', e.target.value ? parseFloat(e.target.value) : undefined)}
                    placeholder="0"
                    className="w-full px-3 md:px-4 py-2.5 md:py-2 text-sm md:text-base bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-brand-blue-500"
        />
                </div>

                {/* Max Amount */}
                <div>
                  <label className="block text-xs md:text-sm font-medium text-brand-gray-300 mb-2">
                    Max Amount (£)
                  </label>
                  <input
                    type="number"
                    value={draftFilters.maxAmount || ''}
                    onChange={(e) => updateDraftFilter('maxAmount', e.target.value ? parseFloat(e.target.value) : undefined)}
                    placeholder="No limit"
                    className="w-full px-3 md:px-4 py-2.5 md:py-2 text-sm md:text-base bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-brand-blue-500"
        />
                </div>

                {/* Sort By */}
                <div>
                  <label className="block text-xs md:text-sm font-medium text-brand-gray-300 mb-2">
                    Sort By
                  </label>
                  <select
                    aria-label="Sort By"
                    value={`${draftFilters.sortBy}-${draftFilters.sortOrder}`}
                    onChange={(e) => {
                      const [sortBy, sortOrder] = e.target.value.split('-');
                      setDraftFilters(prev => ({ ...prev, sortBy, sortOrder }));
                      setCurrentPage(1);
                    }}
                    className="w-full px-3 md:px-4 py-2.5 md:py-2 text-sm md:text-base bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg focus:ring-2 focus:ring-brand-blue-500"
                  >
                    <option value="date-desc">Date (Newest First)</option>
                    <option value="date-asc">Date (Oldest First)</option>
                    <option value="amount-desc">Amount (Highest First)</option>
                    <option value="amount-asc">Amount (Lowest First)</option>
                    <option value="vendor-asc">Vendor (A-Z)</option>
                    <option value="vendor-desc">Vendor (Z-A)</option>
                  </select>
                </div>
              </div>
                <div className="flex flex-col-reverse md:flex-row justify-end gap-2 md:gap-3 pt-4 border-t border-brand-gray-700">
                  <button
                    onClick={() => setShowFilters(false)}
                    className="w-full md:w-auto px-4 py-3 md:py-2 text-sm md:text-base bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg hover:bg-brand-gray-600 transition-colors"
                  >
                    Cancel
                  </button>
                  <button
                    onClick={applyFilters}
                    disabled={!hasFilterChanges}
                    className="w-full md:w-auto px-6 py-3 md:py-2 text-sm md:text-base bg-brand-blue-600 hover:bg-brand-blue-700 disabled:bg-brand-gray-700 disabled:cursor-not-allowed text-white rounded-lg transition-colors font-medium touch-manipulation"
                  >
                    Apply Filters
                  </button>
                </div>
              </div>
          )}

          <div className="mb-6">
            <h2 className="text-l font-bold text-gray-100 mb-1">
              {selectedCouncilName}
            </h2>
            <div className="flex flex-col gap-1 text-brand-gray-400 font-light text-xs">
              <span>
                Showing {transactions.length} of {totalCount.toLocaleString()} transactions
              </span>
            </div>
              <div className="flex flex-col gap-1 text-brand-gray-400 font-light text-xs">
                    {coverageStartDate && coverageEndDate && (
                  <span className="flex items-center gap-2">
                    <span className="text-brand-gray-500">Coverage:</span>
                    <span className="font-medium text-brand-gray-300">
                      {formatDate(coverageStartDate)} - {formatDate(coverageEndDate)}
                    </span>
                  </span>
              )}
            </div>
          </div>

          {error && (
            <div className="bg-red-900 border border-red-700 text-red-200 px-4 py-3 rounded-lg mb-6">
              {error}
            </div>
          )}

          {loading && (
            <div className="bg-brand-gray-800 rounded-lg shadow-md p-12 text-center">
              <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-brand-blue-500"></div>
              <p className="mt-4 text-brand-gray-400 font-normal">Loading transactions...</p>
            </div>
          )}

          {!loading && !error && (
            <>
              {/* Desktop Table */}
              <div className="hidden md:block bg-brand-gray-800 rounded-lg shadow-md overflow-hidden">
                <table className="min-w-full divide-y divide-brand-gray-700">
                  <thead className="bg-brand-gray-900">
                    <tr>
                      <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase">
                        Date
                      </th>
                      <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase">
                        Vendor
                      </th>
                      <th className="px-6 py-3 text-right text-xs font-medium text-brand-gray-400 uppercase">
                        Amount
                      </th>
                      <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase">
                        Category
                      </th>
                      <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-400 uppercase">
                        Purpose
                      </th>
                    </tr>
                  </thead>
                  <tbody className="bg-brand-gray-800 divide-y divide-brand-gray-700">
                    {transactions.length === 0 ? (
                      <tr>
                        <td colSpan={5} className="px-6 py-12 text-center text-brand-gray-400">
                          No transactions found. Try adjusting your filters.
                        </td>
                      </tr>
                    ) : (
                      transactions.map((transaction) => (
                        <tr 
                          key={transaction.id} 
                          onClick={() => handleRowClick(transaction.id)}
                          className="hover:bg-brand-gray-700 cursor-pointer transition-colors"
                        >
                          <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-100 font-mono">
                            {formatDate(transaction.date)}
                          </td>
                          <td className="px-6 py-4 text-sm text-gray-100 font-mono">
                            {transaction.vendor}
                          </td>
                          <td className="px-6 py-4 whitespace-nowrap text-sm font-mono text-gray-100 text-right">
                            {formatCurrency(transaction.amount)}
                          </td>
                          <td className="px-6 py-4 text-sm text-brand-gray-300 font-mono">
                            {transaction.category || '-'}
                          </td>
                          <td className="px-6 py-4 text-sm text-brand-gray-300 font-mono">
                            {transaction.purpose || '-'}
                          </td>
                        </tr>
                      ))
                    )}
                  </tbody>
                </table>
              </div>

              {/* Mobile Cards */}
              <div className="md:hidden space-y-4">
                {transactions.length === 0 ? (
                  <div className="bg-brand-gray-800 rounded-lg p-6 text-center text-brand-gray-400">
                    No transactions found. Try adjusting your filters.
                  </div>
                ) : (
                  transactions.map((transaction) => (
                    <div
                      key={transaction.id}
                      onClick={() => handleRowClick(transaction.id)}
                      className="bg-brand-gray-800 rounded-lg p-4 space-y-3 cursor-pointer hover:bg-brand-gray-700 transition-colors"
                    >
                      <div className="flex justify-between items-start">
                        <div className="flex-1">
                          <div className="text-sm font-mono text-gray-100 font-medium">
                            {transaction.vendor}
                          </div>
                          <div className="text-xs text-brand-gray-400 font-mono mt-1">
                            {formatDate(transaction.date)}
                          </div>
                        </div>
                        <div className="text-right">
                          <div className="text-sm font-mono font-bold text-gray-100">
                            {formatCurrency(transaction.amount)}
                          </div>
                        </div>
                      </div>
                      {transaction.category && (
                        <div className="text-xs text-brand-gray-400 font-mono">
                          <span className="text-brand-gray-500">Category:</span> {transaction.category}
                        </div>
                      )}
                      {transaction.purpose && (
                        <div className="text-xs text-brand-gray-400 font-mono">
                          <span className="text-brand-gray-500">Purpose:</span> {transaction.purpose}
                        </div>
                      )}
                    </div>
                  ))
                )}
              </div>

              {/* Pagination */}
              <div className="bg-brand-gray-800 rounded-lg shadow-md p-4 mt-4 flex items-center justify-between">
                <div className="text-sm text-brand-gray-400">
                  Page {currentPage} of {totalPages}
                </div>
                <div className="flex gap-2">
                  <button
                    onClick={() => setCurrentPage(p => Math.max(1, p - 1))}
                    disabled={currentPage === 1}
                    aria-label="Previous page"
                    className="px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg disabled:opacity-50 disabled:cursor-not-allowed hover:bg-brand-blue-600 transition-colors"
                  >
                    <ChevronLeft className="w-5 h-5" />
                  </button>
                  <button
                    onClick={() => setCurrentPage(p => Math.min(totalPages, p + 1))}
                    disabled={currentPage === totalPages}
                    aria-label="Next page"
                    className="px-4 py-2 bg-brand-gray-700 border border-brand-gray-600 text-gray-100 rounded-lg disabled:opacity-50 disabled:cursor-not-allowed hover:bg-brand-blue-600 transition-colors"
                  >
                    <ChevronRight className="w-5 h-5" />
                  </button>
                </div>
              </div>
            </>
          )}
        </div>
      </div>

      {/* Transaction Details Modal */}
      {selectedTransaction && (
        <div className="fixed inset-0 bg-black bg-opacity-75 flex items-center justify-center p-4 z-50">
          <div className="bg-brand-gray-800 rounded-lg shadow-xl max-w-2xl w-full max-h-[80vh] overflow-hidden border border-brand-gray-700">
            <div className="flex items-center justify-between p-6 border-b border-brand-gray-700">
              <h3 className="text-xl font-semibold text-gray-100">
                Transaction Details
              </h3>
              <button
                onClick={closeModal}
                className="text-brand-gray-400 hover:text-brand-blue-400 transition-colors"
                aria-label="Close modal"
              >
                <X className="w-6 h-6" />
              </button>
            </div>
            
            <div className="p-6 overflow-y-auto max-h-[calc(80vh-100px)]">
              <p className="text-sm text-brand-gray-400 mb-4">{selectedTransaction.councilName}</p>
              
              <div className="space-y-3">
                {Object.entries(selectedTransaction.nativeData).map(([key, value]) => (
                  <div key={key} className="border-b border-brand-gray-700 pb-2">
                    <dl>
                    <dt className="text-sm font-medium text-brand-gray-400">{key}</dt>
                    <dd className="mt-1 text-sm text-gray-100 font-mono break-all">{value || '-'}</dd>
                    </dl>
                  </div>
                ))}
              </div>
            </div>
          </div>
        </div>
      )}

      {/* Loading Details Modal */}
      {loadingDetails && (
        <div className="fixed inset-0 bg-black bg-opacity-75 flex items-center justify-center z-50">
          <div className="bg-brand-gray-800 rounded-lg p-8 border border-brand-gray-700">
            <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-brand-blue-500"></div>
            <p className="mt-4 text-brand-gray-400">Loading details...</p>
          </div>
        </div>
      )}
    </>
  );
}