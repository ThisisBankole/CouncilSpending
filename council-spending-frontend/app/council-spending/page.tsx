'use client';

import Link from 'next/link';
import { useState, useEffect, useRef } from 'react';
import posthog from 'posthog-js';
import { Search, ChevronDown, X } from 'lucide-react';
import { getCouncilTransactions, getTransactionDetails, getCouncils, getFiscalYears, getExportUrl } from '@/lib/api';
import { Transaction } from '@/types';
import Navigation from '@/components/Navigation';
import SearchableDropdown from '@/components/SearchableDropdown';
import Footer from '@/components/Footer';
import Disclaimer from '@/components/Disclaimer';
import DateRangePicker from '@/components/DateRangePicker';

interface Council {
  id: number;
  slug: string;
  displayName: string;
  transactionCount: number;
}

interface FiscalYear {
  value: number;
  label: string;
}

export default function TransactionsPage() {
  const [councils, setCouncils] = useState<Council[]>([]);
  const [selectedCouncil, setSelectedCouncil] = useState<string>('');
  const [fiscalYears, setFiscalYears] = useState<FiscalYear[]>([]);
  const [selectedFiscalYear, setSelectedFiscalYear] = useState<number | undefined>(undefined);
  const [showAllCouncils, setShowAllCouncils] = useState(false);

  const [transactions, setTransactions] = useState<Transaction[]>([]);
  const [currentPage, setCurrentPage] = useState(1);
  const [totalPages, setTotalPages] = useState(0);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [startDate, setStartDate] = useState('');
  const [endDate, setEndDate] = useState('');

  const [searchTerm, setSearchTerm] = useState('');

  const [selectedTransaction, setSelectedTransaction] = useState<{
    councilName: string;
    nativeData: Record<string, string>;
  } | null>(null);
  const [loadingDetails, setLoadingDetails] = useState(false);

  const pageSize = 50;
  const isFirstRender = useRef(true);
  const hasActiveFilters = Boolean(selectedCouncil || selectedFiscalYear || searchTerm || startDate || endDate);
  const visibleCouncils = showAllCouncils ? councils : councils.slice(0, 8);

  // Fetch councils on mount
  useEffect(() => {
    const fetchCouncilsData = async () => {
      try {
        const data = await getCouncils();
        setCouncils(data);
      } catch (err) {
        console.error('Error fetching councils:', err);
      }
    };
    fetchCouncilsData();
  }, []);

  // Fetch fiscal years when council changes
  useEffect(() => {
    if (!selectedCouncil) {
      setFiscalYears([]);
      setSelectedFiscalYear(undefined);
      setTransactions([]);
      return;
    }

    const fetchFiscalYearsData = async () => {
      try {
        const data = await getFiscalYears(selectedCouncil);
        setFiscalYears(data.fiscalYears);
      } catch (err) {
        console.error('Error fetching fiscal years:', err);
      }
    };
    fetchFiscalYearsData();
    setCurrentPage(1);
  }, [selectedCouncil]);

  // Fetch transactions when filters change

  useEffect(() => {


    if (!selectedCouncil && !searchTerm && !startDate && !endDate) {
      return;
    }


    const fetchData = async () => {
      setLoading(true);
      setError(null);

      if (!isFirstRender.current) {
        posthog.capture('search_submitted', {
          council: selectedCouncil || null,
          fiscal_year: selectedFiscalYear || null,
          vendor_search: searchTerm || null,
          start_date: startDate || null,
          end_date: endDate || null,
        });
      }
      isFirstRender.current = false;

      try {


        const data = await getCouncilTransactions(selectedCouncil, {
          page: currentPage,
          pageSize,
          fiscalYear: selectedFiscalYear,
          vendorSearch: searchTerm,
          startDate: startDate || undefined,
          endDate: endDate || undefined,
        });

        

        setTransactions(data.transactions);
        setTotalPages(data.totalPages);
        setTotalCount(data.totalCount);
      } catch (err) {
        console.error('Error fetching transactions:', err);
        setError(err instanceof Error ? err.message : 'Failed to load transactions');
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, [selectedCouncil, selectedFiscalYear, currentPage, searchTerm, startDate, endDate]);

  const clearDateRange = () => {
    setStartDate('');
    setEndDate('');
    setCurrentPage(1);
  };


  const handleStartDateChange = (date: string) => {
    setStartDate(date);
    setCurrentPage(1);
  };

  const handleEndDateChange = (date: string) => {
    setEndDate(date);
    setCurrentPage(1);
  };

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    setCurrentPage(1);
  };

  const clearCouncil = () => {
    setSelectedCouncil('');
    setSelectedFiscalYear(undefined);
    setTransactions([]);
  };

  const clearFiscalYear = () => {
    setSelectedFiscalYear(undefined);
  };

  const clearSearch = () => {
    setSearchTerm('');
    setCurrentPage(1);
  };

  const handleRowClick = async (transactionId: number) => {
    posthog.capture('result_clicked', {
      transaction_id: transactionId,
      council: selectedCouncil || null,
      fiscal_year: selectedFiscalYear || null,
    });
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

  const selectedCouncilName = councils.find(c => c.slug === selectedCouncil)?.displayName || '';
  const selectedFiscalYearLabel = fiscalYears.find(fy => fy.value === selectedFiscalYear)?.label;

  return (
    <>
      <Navigation />
      <div className="min-h-screen bg-background py-8 px-4">
        <div className="max-w-7xl mx-auto">

          <div className="mb-8">
            <h1 className="text-3xl font-bold text-brand-charcoal mb-3">
              Council Spending Database
            </h1>
            <p className="text-brand-gray-600 text-base leading-relaxed max-w-6xl">
              Search how local councils in the UK spend public money. The data comes from spending records published by local authorities across England. Each council publishes transactions over £250 and £500, showing payments to suppliers, vendors, and service providers.
            </p>
          </div>

          {/* Search Bar */}
          <div className="mb-4 w-full">
            <form onSubmit={handleSearch}>
              <div className="relative">
                <Search className="absolute left-4 top-1/2 -translate-y-1/2 text-brand-gray-500 w-5 h-5" />
                <input
                  type="text"
                  placeholder="Search Council spending..."
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                  className="w-full pl-12 pr-4 py-4 bg-[#F5F1ED] border border-brand-gray-300 text-brand-charcoal rounded-md focus:ring-2 focus:ring-brand-black focus:border-transparent placeholder:text-brand-gray-500 text-base shadow-sm"
                />
              </div>
            </form>
          </div>

          {/* Filter Dropdowns */}
          <div className="mb-4 flex flex-col md:flex-row gap-3">
            {/* Council Dropdown */}
            <SearchableDropdown
              options={councils.map(c => ({
                value: c.slug,
                label: c.displayName,
                count: c.transactionCount
              }))}
              value={selectedCouncil}
              onChange={setSelectedCouncil}
              placeholder="Local Councils"

            />

            {/* Fiscal Year Dropdown */}
            <div className="relative w-full md:w-auto">
              <select
                aria-label='fiscal year'
                value={selectedFiscalYear || ''}
                onChange={(e) => {
                  const val = e.target.value ? parseInt(e.target.value) : undefined;
                  setSelectedFiscalYear(val);
                  if (val) posthog.capture('fiscal_year_changed', { fiscal_year: val, council: selectedCouncil || null });
                }}
                disabled={!selectedCouncil || fiscalYears.length === 0}
                className="appearance-none pl-4 pr-10 py-2.5 bg-[#F5F1ED] border border-brand-gray-300 text-stone-900 rounded-md focus:ring-2 focus:ring-brand-black focus:border-transparent text-sm w-full md:min-w-[200px] disabled:opacity-50 disabled:cursor-not-allowed shadow-sm"
              >
                <option value="">Fiscal Year</option>
                {fiscalYears.map((fy) => (
                  <option key={fy.value} value={fy.value}>
                    {fy.label}
                  </option>
                ))}
              </select>
              <ChevronDown className="absolute right-3 top-1/2 -translate-y-1/2 w-4 h-4 text-brand-gray-500 pointer-events-none" />
            </div>
            
            {/* Date Range Picker */}
            <DateRangePicker
              startDate={startDate}
              endDate={endDate}
              onStartDateChange={handleStartDateChange}
              onEndDateChange={handleEndDateChange}
            />
          </div>

          {/* Active Filter Tags */}
          {hasActiveFilters && (
            <div className="mb-6 flex flex-wrap gap-2">
              {selectedCouncil && (
                <div className="inline-flex items-center gap-2 px-3 py-1.5 bg-black/5 border border-black/10 rounded-md text-sm text-brand-black">
                  <span>{selectedCouncilName}</span>
                  <button
                    onClick={clearCouncil}
                    className="hover:text-brand-charcoal"
                    aria-label="Clear council filter"
                  >
                    <X className="w-4 h-4" />
                  </button>
                </div>
              )}
              {(startDate || endDate) && (
                <div className="inline-flex items-center gap-2 px-3 py-1.5 bg-black/5 border border-black/10 rounded-md text-sm text-brand-black">
                  <span>
                    {startDate && new Date(startDate).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' })}
                    {startDate && endDate && ' - '}
                    {endDate && new Date(endDate).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' })}
                  </span>
                  <button
                    onClick={clearDateRange}
                    className="hover:text-brand-charcoal"
                    aria-label="Clear date range"
                  >
                    <X className="w-4 h-4" />
                  </button>
                </div>
              )}

              {selectedFiscalYear && (
                <div className="inline-flex items-center gap-2 px-3 py-1.5 bg-black/5 border border-black/10 rounded-md text-sm text-brand-black">
                  <span>FY {selectedFiscalYearLabel}</span>
                  <button
                    onClick={clearFiscalYear}
                    className="hover:text-brand-charcoal"
                    aria-label="Clear fiscal year filter"
                  >
                    <X className="w-4 h-4" />
                  </button>
                </div>
              )}
              {searchTerm && (
                <div className="inline-flex items-center gap-2 px-3 py-1.5 bg-black/5 border border-black/10 rounded-md text-sm text-brand-black">
                  <span>&quot;{searchTerm}&quot;</span>
                  <button
                    onClick={clearSearch}
                    className="hover:text-brand-charcoal"
                    aria-label="Clear search"
                  >
                    <X className="w-4 h-4" />
                  </button>
                </div>
              )}
            </div>
          )}

          {/* Results Count and Download */}
          {(selectedCouncil || searchTerm || startDate || endDate) && transactions.length > 0 && (
            <div className="mb-4 flex items-center justify-between">
              <p className="text-brand-gray-600 text-sm">
                {totalCount.toLocaleString()} results
              </p>
              <a
                href={getExportUrl({
                  council: selectedCouncil,
                  fiscalYear: selectedFiscalYear,
                  search: searchTerm,
                })}
                download
                onClick={() => posthog.capture('export_downloaded', {
                  council: selectedCouncil || null,
                  fiscal_year: selectedFiscalYear || null,
                  vendor_search: searchTerm || null,
                  total_results: totalCount,
                })}
                className="inline-flex items-center gap-1 md:gap-2 px-3 md:px-4 py-2 bg-brand-black hover:bg-brand-charcoal text-white rounded-md transition-colors text-xs md:text-sm font-medium shadow-sm whitespace-nowrap"
              >
                <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 10v6m0 0l-3-3m3 3l3-3m2 8H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                </svg>
                <span className="hidden sm:inline">Download Results (CSV)</span>
                <span className="sm:hidden">Download</span>
              </a>
            </div>
          )}

          {/* Empty State */}
          {!hasActiveFilters && councils.length > 0 && (
            <section className="mt-6 mb-8">
              <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
                {visibleCouncils.map((council) => (
                  <Link
                    key={council.id}
                    href={`/council-spending/${council.slug}`}
                    className="rounded-md border border-brand-gray-300 bg-[#F5F1ED] px-4 py-3 text-sm md:text-base font-medium text-brand-charcoal shadow-sm transition hover:bg-[#EFE7DE] hover:border-brand-charcoal/20"
                  >
                    <div>{council.displayName.replace(/\s+Council$/i, '')}</div>
                  </Link>
                ))}
              </div>

              {councils.length > 8 && (
                <div className="mt-4 flex justify-center">
                  <button
                    type="button"
                    onClick={() => setShowAllCouncils((current) => !current)}
                    className="px-4 py-2 text-sm font-medium text-brand-charcoal border border-brand-gray-300 rounded-md bg-[#F5F1ED] hover:bg-[#EFE7DE] transition"
                  >
                    {showAllCouncils ? 'See less' : 'See more'}
                  </button>
                </div>
              )}
            </section>
          )}

          {!hasActiveFilters && (
            <div className="bg-[#F5F1ED] rounded-lg shadow-sm p-12 text-center border border-brand-gray-300 mt-8">
              <p className="text-brand-gray-600 text-lg">
                Not sure where to start? Try searching for{' '}
                <button
                  onClick={() => setSearchTerm('Care Homes')}
                  className="text-brand-black hover:text-brand-charcoal underline font-medium"
                >
                  &apos;Care Homes&apos;
                </button>
                {' '}or{' '}
                <button
                  onClick={() => setSearchTerm('Waste Management')}
                  className="text-brand-black hover:text-brand-charcoal underline font-medium"
                >
                  &apos;Waste Management&apos;
                </button>
              </p>
            </div>
          )}

          {/* Results Section */}
          {(selectedCouncil || searchTerm || startDate || endDate) && (
            <>
              {error && (
                <div className="bg-red-50 border border-red-300 text-red-800 px-4 py-3 rounded-lg mb-6">
                  {error}
                </div>
              )}

              {loading && (
                <div className="bg-[#D1C6BA] rounded-lg shadow-sm p-12 text-center border border-brand-gray-300">
                  <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-brand-black"></div>
                  <p className="mt-4 text-brand-gray-600 font-normal">Loading transactions...</p>
                </div>
              )}

              {!loading && !error && (
                <>
                  {/* Desktop Table */}
                  <div className="hidden md:block bg-[#F5F1ED] rounded-lg shadow-sm overflow-hidden border border-brand-gray-300">
                    <table className="min-w-full divide-y divide-brand-gray-300">
                      <thead className="bg-brand-gray-100">
                        <tr>
                          <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">
                            Date
                          </th>
                          <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">
                            Council
                          </th>
                          <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">
                            Vendor
                          </th>
                          <th className="px-6 py-3 text-right text-xs font-medium text-brand-gray-700 uppercase tracking-wider">
                            Amount
                          </th>
                          <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">
                            Category
                          </th>
                          <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">
                            Purpose
                          </th>
                        </tr>
                      </thead>
                      <tbody className="bg-[#F5F1ED] divide-y divide-brand-gray-300">
                        {transactions.length === 0 ? (
                          <tr>
                            <td colSpan={6} className="px-6 py-12 text-center text-brand-gray-600">
                              No transactions found.
                            </td>
                          </tr>
                        ) : (
                          transactions.map((transaction) => (
                            <tr
                              key={transaction.id}
                              onClick={() => handleRowClick(transaction.id)}
                              className="hover:bg-brand-gray-200 cursor-pointer transition-colors"
                            >
                              <td className="px-6 py-4 whitespace-nowrap text-sm text-brand-charcoal">
                                {formatDate(transaction.date)}
                              </td>
                              <td className="px-6 py-4 whitespace-nowrap text-sm text-brand-charcoal">
                                {transaction.councilName}
                              </td>
                              <td className="px-6 py-4 text-sm text-brand-charcoal">
                                {transaction.vendor}
                              </td>
                              <td className="px-6 py-4 whitespace-nowrap text-sm text-right font-semibold text-brand-black">
                                {formatCurrency(transaction.amount)}
                              </td>
                              <td className="px-6 py-4 text-sm text-brand-gray-600">
                                {transaction.category || '-'}
                              </td>
                              <td className="px-6 py-4 text-sm text-brand-gray-600">
                                {transaction.purpose || '-'}
                              </td>
                            </tr>
                          ))
                        )}
                      </tbody>
                    </table>
                  </div>

                  {/* Mobile Cards */}
                  <div className="md:hidden space-y-3">
                    {transactions.length === 0 ? (
                      <div className="bg-white rounded-lg p-6 text-center text-brand-gray-600 border border-brand-gray-300 shadow-sm">
                        No transactions found.
                      </div>
                    ) : (
                      transactions.map((transaction) => (
                        <div
                          key={transaction.id}
                          onClick={() => handleRowClick(transaction.id)}
                          className="bg-[#F5F1ED] rounded-lg p-4 space-y-2 cursor-pointer hover:bg-[#E5DCD3] transition-colors border border-brand-gray-300 shadow-sm"
                        >
                          <div className="flex justify-between items-start">
                            <div className="flex-1">

                              <div className="text-xs text-brand-charcoal font-normal">
                                {transaction.councilName}
                              </div>

                              <div className="text-sm text-brand-charcoal font-medium">
                                {transaction.vendor}
                              </div>
                              <div className="text-xs text-brand-gray-600 mt-1">
                                {formatDate(transaction.date)}
                              </div>
                            </div>
                            <div className="text-right">
                              <div className="text-sm font-semibold text-brand-black">
                                {formatCurrency(transaction.amount)}
                              </div>
                            </div>
                          </div>
                          {transaction.category && (
                            <div className="text-xs text-brand-gray-600">
                              <span className="text-brand-gray-500">Category:</span> {transaction.category}
                            </div>
                          )}
                        </div>
                      ))
                    )}
                  </div>

                  {/* Pagination */}
                  {totalPages > 1 && (
                    <div className="mt-6 flex items-center justify-center gap-2">
                      <button
                        onClick={() => setCurrentPage(p => Math.max(1, p - 1))}
                        disabled={currentPage === 1}
                        className="px-4 py-2 bg-white border border-brand-gray-300 text-brand-charcoal rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-brand-gray-200 transition-colors text-sm shadow-sm"
                      >
                        Previous
                      </button>
                      <span className="text-sm text-brand-gray-600">
                        Page {currentPage} of {totalPages}
                      </span>
                      <button
                        onClick={() => setCurrentPage(p => Math.min(totalPages, p + 1))}
                        disabled={currentPage === totalPages}
                        className="px-4 py-2 bg-white border border-brand-gray-300 text-brand-charcoal rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-brand-gray-200 transition-colors text-sm shadow-sm"
                      >
                        Next
                      </button>
                    </div>
                  )}


                </>

              )}
            </>
          )}
        </div>
        <Disclaimer />
      </div>

      {/* Transaction Details Modal */}
      {selectedTransaction && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center p-4 z-50">
          <div className="bg-white rounded-lg shadow-xl max-w-2xl w-full max-h-[80vh] overflow-hidden border border-brand-gray-300">
            <div className="flex items-center justify-between p-6 border-b border-brand-gray-300">
              <h3 className="text-xl font-semibold text-brand-charcoal">
                Transaction Details
              </h3>
              <button
                onClick={closeModal}
                className="text-brand-gray-600 hover:text-brand-black transition-colors"
                aria-label="Close modal"
              >
                <X className="w-6 h-6" />
              </button>
            </div>

            <div className="p-6 overflow-y-auto max-h-[calc(80vh-100px)]">
              <p className="text-sm text-brand-gray-600 mb-4">{selectedTransaction.councilName}</p>

              <div className="space-y-3">
                {Object.entries(selectedTransaction.nativeData).map(([key, value]) => (
                  <div key={key} className="border-b border-brand-gray-300 pb-2">
                    <dl>
                      <dt className="text-sm font-medium text-brand-gray-600">{key}</dt>
                      <dd className="mt-1 text-sm text-brand-charcoal break-all">{value || '-'}</dd>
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
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
          <div className="bg-white rounded-lg p-8 border border-brand-gray-300 shadow-xl">
            <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-brand-black"></div>
            <p className="mt-4 text-brand-gray-600">Loading details...</p>
          </div>
        </div>
      )}

      <Footer />
    </>
  );
}
