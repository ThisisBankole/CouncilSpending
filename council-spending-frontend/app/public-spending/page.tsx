'use client';

import { useState, useEffect, useRef } from 'react';
import posthog from 'posthog-js';
import { Search, ChevronDown, X } from 'lucide-react';
import Navigation from '@/components/Navigation';
import SearchableDropdown from '@/components/SearchableDropdown';
import DateRangePicker from '@/components/DateRangePicker';
import Footer from '@/components/Footer';
import Disclaimer from '@/components/Disclaimer';

interface Contract {
    id: number;
    externalId: string;
    title: string;
    description: string;
    awardedSupplier: string;
    awardedValue: number;
    awardedDate: string;
    publishedDate: string;
    cpvDescription: string;
    organisation: string;
    awardedToSme: boolean;
    awardedToVcse: boolean;
}

interface Organisation {
    id: number;
    name: string;
    contractCount: number;
}

export default function PublicSpendingPage() {
    const [contracts, setContracts] = useState<Contract[]>([]);
    const [councils, setCouncils] = useState<Organisation[]>([]);
    const [otherOrgs, setOtherOrgs] = useState<Organisation[]>([]);
    const [loading, setLoading] = useState(false);

    const [search, setSearch] = useState('');
    const [selectedCouncil, setSelectedCouncil] = useState('');
    const [selectedOrg, setSelectedOrg] = useState('');
    const [fiscalYear, setFiscalYear] = useState('');
    const [startDate, setStartDate] = useState('');
    const [endDate, setEndDate] = useState('');
    const [page, setPage] = useState(1);
    const [totalPages, setTotalPages] = useState(1);
    const [totalCount, setTotalCount] = useState(0);

    const isFirstRender = useRef(true);

    const [selectedContract, setSelectedContract] = useState<{
        title: string;
        organisation: string;
        fullDetails: Contract;
    } | null>(null);

    const handleRowClick = (contract: Contract) => {
        posthog.capture('result_clicked', {
            contract_id: contract.id,
            organisation: contract.organisation || null,
            supplier: contract.awardedSupplier || null,
        });
        setSelectedContract({
            title: contract.title,
            organisation: contract.organisation,
            fullDetails: contract
        });
    };

    const closeModal = () => {
        setSelectedContract(null);
    };

    const API_BASE = process.env.NEXT_PUBLIC_API_BASE ??
        (process.env.NODE_ENV === 'development'
            ? process.env.NEXT_PUBLIC_API_BASE_LOCAL
            : process.env.NEXT_PUBLIC_API_BASE_PROD
        ) ?? 'https://api.councillistener.uk';

    const currentYear = new Date().getFullYear();
    const fiscalYears = Array.from({ length: 6 }, (_, i) => (currentYear - i).toString());

    useEffect(() => {
        fetchOrganisations();
    }, []);

    useEffect(() => {
        if (!selectedCouncil && !selectedOrg && !search && !fiscalYear && !startDate && !endDate) {
            setContracts([]);
            return;
        }
        fetchContracts();
    }, [page, search, selectedCouncil, selectedOrg, fiscalYear, startDate, endDate]);

    const fetchContracts = async () => {
        setLoading(true);

        if (!isFirstRender.current) {
            posthog.capture('search_submitted', {
                search_term: search || null,
                council: selectedCouncil || null,
                organisation: selectedOrg || null,
                fiscal_year: fiscalYear || null,
                start_date: startDate || null,
                end_date: endDate || null,
            });
        }
        isFirstRender.current = false;
        const params = new URLSearchParams({
            page: page.toString(),
            pageSize: '50'
        });

        if (search) params.append('search', search);

        const organisation = selectedCouncil || selectedOrg;
        if (organisation) params.append('organisation', organisation);

        if (fiscalYear) {
            const year = parseInt(fiscalYear);
            params.append('awardedFrom', `${year}-04-01`);
            params.append('awardedTo', `${year + 1}-03-31`);
        } else {
            if (startDate) params.append('awardedFrom', startDate);
            if (endDate) params.append('awardedTo', endDate);
        }

        try {
            const response = await fetch(`${API_BASE}/awardedcontracts?${params}`);
            const data = await response.json();

            setContracts(data.contracts);
            setTotalPages(data.totalPages);
            setTotalCount(data.total);
        } catch (error) {
            console.error('Error fetching contracts:', error);
        } finally {
            setLoading(false);
        }
    };

    const fetchOrganisations = async () => {
        try {
            const response = await fetch(`${API_BASE}/awardedcontracts/organisations`);
            const data = await response.json();

            const councilKeywords = ['Council', 'Borough', 'Combined Authority', 'Metropolitan', 'District', 'COUNCIL', 'BOROUGH', 'COMBINED AUTHORITY', 'METROPOLITAN', 'DISTRICT'];

            const councilsList = data.filter((org: Organisation) =>
                councilKeywords.some(keyword => org.name.includes(keyword))
            );

            const otherOrgsList = data.filter((org: Organisation) =>
                !councilKeywords.some(keyword => org.name.includes(keyword))
            );

            setCouncils(councilsList);
            setOtherOrgs(otherOrgsList);
        } catch (error) {
            console.error('Error fetching organisations:', error);
        }
    };

    const handleSearch = (e: React.FormEvent) => {
        e.preventDefault();
        setPage(1);
    };

    const formatCurrency = (value: number) => {
        return new Intl.NumberFormat('en-GB', {
            style: 'currency',
            currency: 'GBP'
        }).format(value);
    };

    const formatDate = (date: string) => {
        if (!date) return 'N/A';
        return new Date(date).toLocaleDateString('en-GB', {
            day: '2-digit',
            month: 'short',
            year: 'numeric',
        });
    };

    const clearFilter = (filter: string) => {
        switch (filter) {
            case 'search': setSearch(''); break;
            case 'council': setSelectedCouncil(''); break;
            case 'org': setSelectedOrg(''); break;
            case 'fiscalYear': setFiscalYear(''); break;
            case 'dateRange': 
                setStartDate(''); 
                setEndDate(''); 
                break;
        }
        setPage(1);
    };

    const selectedCouncilName = councils.find(c => c.name === selectedCouncil)?.name;
    const selectedOrgName = otherOrgs.find(o => o.name === selectedOrg)?.name;

    return (
        <>
            <Navigation />
            <div className="min-h-screen bg-background py-8 px-4">
                <div className="max-w-7xl mx-auto">

                    <div className="mb-8">
                        <h1 className="text-3xl font-bold text-brand-charcoal mb-3">
                            Public Spending Database
                        </h1>
                        <p className="text-brand-gray-600 text-base leading-relaxed max-w-6xl">
                            Search awarded contracts from UK public bodies. Data sourced from the government&apos;s services, showing contracts awarded by central government, local authorities, NHS trusts, and other public sector organisations.
                        </p>
                    </div>

                    {/* Search Bar */}
                    <div className="mb-4">
                        <form onSubmit={handleSearch}>
                            <div className="relative">
                                <Search className="absolute left-4 top-1/2 -translate-y-1/2 text-brand-gray-500 w-5 h-5" />
                                <input
                                    type="text"
                                    placeholder="Search contracts, suppliers, organisations..."
                                    value={search}
                                    onChange={(e) => setSearch(e.target.value)}
                                    className="w-full pl-12 pr-4 py-4 bg-[#F5F1ED] border border-brand-gray-300 text-brand-charcoal rounded-md focus:ring-2 focus:ring-brand-black focus:border-transparent placeholder:text-brand-gray-500 text-base shadow-sm"
                                />
                            </div>
                        </form>
                    </div>

                    {/* Filter Dropdowns */}
                    <div className="mb-4 flex flex-col md:flex-row gap-3">
                        {/* Organisations Dropdown */}
                        <SearchableDropdown
                            options={otherOrgs.map(org => ({
                                value: org.name,
                                label: org.name,
                                count: org.contractCount
                            }))}
                            value={selectedOrg}
                            onChange={(value) => {
                                setSelectedOrg(value);
                                setSelectedCouncil('');
                                setPage(1);
                            }}
                            placeholder="Organisations"
                        />

                        {/* Councils Dropdown */}
                        <SearchableDropdown
                            options={councils.map(council => ({
                                value: council.name,
                                label: council.name,
                                count: council.contractCount
                            }))}
                            value={selectedCouncil}
                            onChange={(value) => {
                                setSelectedCouncil(value);
                                setSelectedOrg('');
                                setPage(1);
                            }}
                            placeholder="Councils"
                        />

                        {/* Fiscal Year Dropdown */}
                        <div className="relative w-full md:w-auto">
                            <select
                                aria-label='fiscal year'
                                value={fiscalYear}
                                onChange={(e) => { setFiscalYear(e.target.value); setPage(1); }}
                                className="appearance-none pl-4 pr-10 py-2.5 bg-[#F5F1ED] border border-brand-gray-300 text-stone-900 rounded-md focus:ring-2 focus:ring-brand-black focus:border-transparent text-sm w-full md:min-w-[200px] shadow-sm"
                            >
                                <option value="">Fiscal Year</option>
                                {fiscalYears.map(year => (
                                    <option key={year} value={year}>
                                        {year}/{(parseInt(year) + 1).toString().slice(-2)}
                                    </option>
                                ))}
                            </select>
                            <ChevronDown className="absolute right-3 top-1/2 -translate-y-1/2 w-4 h-4 text-brand-gray-500 pointer-events-none" />
                        </div>

                        {/* Date Range Picker */}
                        <DateRangePicker
                            startDate={startDate}
                            endDate={endDate}
                            onStartDateChange={setStartDate}
                            onEndDateChange={setEndDate}
                        />
                    </div>

                    {/* Active Filter Tags */}
                    {(search || selectedCouncil || selectedOrg || fiscalYear || (startDate && endDate)) && (
                        <div className="mb-6 flex flex-wrap gap-2">
                            {search && (
                                <div className="inline-flex items-center gap-2 px-3 py-1.5 bg-black/5 border border-black/10 rounded-md text-sm text-brand-black">
                                    <span>&quot;{search}&quot;</span>
                                    <button onClick={() => clearFilter('search')} className="hover:text-brand-charcoal" title="Clear search filter" aria-label="Clear search filter">
                                        <X className="w-4 h-4" />
                                    </button>
                                </div>
                            )}
                            {selectedOrg && (
                                <div className="inline-flex items-center gap-2 px-3 py-1.5 bg-black/5 border border-black/10 rounded-md text-sm text-brand-black">
                                    <span>{selectedOrgName}</span>
                                    <button onClick={() => clearFilter('org')} className="hover:text-brand-charcoal" title="Clear organisation filter" aria-label="Clear organisation filter">
                                        <X className="w-4 h-4" />
                                    </button>
                                </div>
                            )}
                            {selectedCouncil && (
                                <div className="inline-flex items-center gap-2 px-3 py-1.5 bg-black/5 border border-black/10 rounded-md text-sm text-brand-black">
                                    <span>{selectedCouncilName}</span>
                                    <button onClick={() => clearFilter('council')} className="hover:text-brand-charcoal" title="Clear council filter" aria-label="Clear council filter">
                                        <X className="w-4 h-4" />
                                    </button>
                                </div>
                            )}
                            {fiscalYear && (
                                <div className="inline-flex items-center gap-2 px-3 py-1.5 bg-black/5 border border-black/10 rounded-md text-sm text-brand-black">
                                    <span>{fiscalYear}/{(parseInt(fiscalYear) + 1).toString().slice(-2)}</span>
                                    <button onClick={() => clearFilter('fiscalYear')} className="hover:text-brand-charcoal" title="Clear fiscal year filter" aria-label="Clear fiscal year filter">
                                        <X className="w-4 h-4" />
                                    </button>
                                </div>
                            )}
                            {startDate && endDate && (
                                <div className="inline-flex items-center gap-2 px-3 py-1.5 bg-black/5 border border-black/10 rounded-md text-sm text-brand-black">
                                    <span>{formatDate(startDate)} - {formatDate(endDate)}</span>
                                    <button onClick={() => clearFilter('dateRange')} className="hover:text-brand-charcoal" title="Clear date range filter" aria-label="Clear date range filter">
                                        <X className="w-4 h-4" />
                                    </button>
                                </div>
                            )}
                        </div>
                    )}

                    {/* Results Count */}
                    {contracts.length > 0 && (
                        <div className="mb-4">
                            <p className="text-brand-gray-600 text-sm">
                                {totalCount.toLocaleString()} results
                            </p>
                        </div>
                    )}

                    {/* Empty State */}
                    {!selectedCouncil && !selectedOrg && !search && !fiscalYear && !startDate && !endDate && (
                        <div className="bg-[#F5F1ED] rounded-lg shadow-sm p-12 text-center border border-brand-gray-300 mt-8">
                            <p className="text-brand-gray-600 text-lg">
                                Select an organisation or council to view contracts, or search for specific contracts.
                            </p>
                        </div>
                    )}

                    {/* Loading State */}
                    {loading && (
                        <div className="bg-[#D1C6BA] rounded-lg shadow-sm p-12 text-center border border-brand-gray-300">
                            <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-brand-black"></div>
                            <p className="mt-4 text-brand-gray-600 font-normal">Loading contracts...</p>
                        </div>
                    )}

                    {/* Desktop Table */}
                    {!loading && contracts.length > 0 && (
                        <div className="hidden md:block bg-[#F5F1ED] rounded-lg shadow-sm overflow-hidden border border-brand-gray-300">
                            <table className="min-w-full divide-y divide-brand-gray-300">
                                <thead className="bg-brand-gray-100">
                                    <tr>
                                        <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">Organisation</th>
                                        <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">Supplier</th>
                                        <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">Program</th>
                                        <th className="px-6 py-3 text-right text-xs font-medium text-brand-gray-700 uppercase tracking-wider">Amount</th>
                                        <th className="px-6 py-3 text-left text-xs font-medium text-brand-gray-700 uppercase tracking-wider">Date</th>
                                    </tr>
                                </thead>
                                <tbody className="bg-[#F5F1ED] divide-y divide-brand-gray-300">
                                    {contracts.map(contract => (
                                        <tr key={contract.id}
                                            className="hover:bg-brand-gray-200 cursor-pointer transition-colors"
                                            onClick={() => handleRowClick(contract)}
                                        >
                                            <td className="px-6 py-4 text-sm text-brand-charcoal">{contract.organisation}</td>
                                            <td className="px-6 py-4 text-sm text-brand-charcoal">{contract.awardedSupplier}</td>
                                            <td className="px-6 py-4">
                                                <div className="text-sm font-normal text-brand-charcoal">{contract.title}</div>
                                            </td>
                                            <td className="px-6 py-4 whitespace-nowrap text-sm text-right font-semibold text-brand-black">
                                                {formatCurrency(contract.awardedValue)}
                                            </td>
                                            <td className="px-6 py-4 whitespace-nowrap text-sm text-brand-charcoal">{formatDate(contract.awardedDate)}</td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        </div>
                    )}

                    {/* Mobile Cards */}
                    {!loading && contracts.length > 0 && (
                        <div className="md:hidden space-y-3">
                            {contracts.map(contract => (
                                <div
                                    key={contract.id}
                                    className="bg-[#F5F1ED] rounded-lg p-4 space-y-2 border border-brand-gray-300 shadow-sm cursor-pointer hover:bg-[#E5DCD3] transition-colors"
                                    onClick={() => handleRowClick(contract)}
                                >
                                    <div className="flex justify-between items-start">
                                        <div className="flex-1">
                                            <div className="text-sm font-medium text-brand-charcoal">{contract.title}</div>
                                            <div className="text-xs text-brand-gray-600 mt-1">{contract.organisation}</div>
                                            <div className="text-xs text-brand-charcoal">{contract.awardedSupplier}</div>
                                            <div className="text-xs text-brand-gray-600 mt-1">{formatDate(contract.awardedDate)}</div>
                                        </div>
                                        <div className="text-right">
                                            <div className="text-sm font-semibold text-brand-black">
                                                {formatCurrency(contract.awardedValue)}
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            ))}
                        </div>
                    )}

                    {/* Pagination */}
                    {totalPages > 1 && !loading && contracts.length > 0 && (
                        <div className="mt-6 flex items-center justify-center gap-2">
                            <button
                                onClick={() => setPage(p => Math.max(1, p - 1))}
                                disabled={page === 1}
                                className="px-4 py-2 bg-white border border-brand-gray-300 text-brand-charcoal rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-brand-gray-200 transition-colors text-sm shadow-sm"
                            >
                                Previous
                            </button>
                            <span className="text-sm text-brand-gray-600">
                                Page {page} of {totalPages}
                            </span>
                            <button
                                onClick={() => setPage(p => Math.min(totalPages, p + 1))}
                                disabled={page === totalPages}
                                className="px-4 py-2 bg-white border border-brand-gray-300 text-brand-charcoal rounded-md disabled:opacity-50 disabled:cursor-not-allowed hover:bg-brand-gray-200 transition-colors text-sm shadow-sm"
                            >
                                Next
                            </button>
                        </div>
                    )}

                </div>
                <Disclaimer />
            </div>

            {/* Contract Details Modal */}
            {selectedContract && (
                <div className="fixed inset-0 bg-black/50 flex items-center justify-center p-4 z-50">
                    <div className="bg-white rounded-lg shadow-xl max-w-2xl w-full max-h-[80vh] overflow-hidden border border-brand-gray-300">
                        <div className="flex items-center justify-between p-6 border-b border-brand-gray-300">
                            <h3 className="text-xl font-semibold text-brand-charcoal">
                                Contract Details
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
                            <p className="text-sm text-brand-gray-600 mb-4">{selectedContract.organisation}</p>

                            <dl className="space-y-3">
                                <div className="border-b border-brand-gray-300 pb-2">
                                    <dt className="text-sm font-medium text-brand-gray-600">Title</dt>
                                    <dd className="mt-1 text-sm text-brand-charcoal">{selectedContract.fullDetails.title}</dd>
                                </div>

                                <div className="border-b border-brand-gray-300 pb-2">
                                    <dt className="text-sm font-medium text-brand-gray-600">Description</dt>
                                    <dd className="mt-1 text-sm text-brand-charcoal">{selectedContract.fullDetails.description || '-'}</dd>
                                </div>

                                <div className="border-b border-brand-gray-300 pb-2">
                                    <dt className="text-sm font-medium text-brand-gray-600">Supplier</dt>
                                    <dd className="mt-1 text-sm text-brand-charcoal">{selectedContract.fullDetails.awardedSupplier}</dd>
                                </div>

                                <div className="border-b border-brand-gray-300 pb-2">
                                    <dt className="text-sm font-medium text-brand-gray-600">Value</dt>
                                    <dd className="mt-1 text-sm text-brand-charcoal font-semibold">{formatCurrency(selectedContract.fullDetails.awardedValue)}</dd>
                                </div>

                                <div className="border-b border-brand-gray-300 pb-2">
                                    <dt className="text-sm font-medium text-brand-gray-600">Awarded Date</dt>
                                    <dd className="mt-1 text-sm text-brand-charcoal">{formatDate(selectedContract.fullDetails.awardedDate)}</dd>
                                </div>

                                <div className="border-b border-brand-gray-300 pb-2">
                                    <dt className="text-sm font-medium text-brand-gray-600">Published Date</dt>
                                    <dd className="mt-1 text-sm text-brand-charcoal">{formatDate(selectedContract.fullDetails.publishedDate)}</dd>
                                </div>

                                <div className="border-b border-brand-gray-300 pb-2">
                                    <dt className="text-sm font-medium text-brand-gray-600">Category</dt>
                                    <dd className="mt-1 text-sm text-brand-charcoal">{selectedContract.fullDetails.cpvDescription || '-'}</dd>
                                </div>

                                {(selectedContract.fullDetails.awardedToSme || selectedContract.fullDetails.awardedToVcse) && (
                                    <div className="border-b border-brand-gray-300 pb-2">
                                        <dt className="text-sm font-medium text-brand-gray-600">Tags</dt>
                                        <dd className="mt-1 flex gap-1">
                                            {selectedContract.fullDetails.awardedToSme && (
                                                <span className="px-2 py-1 text-xs bg-black/10 text-brand-black rounded border border-black/20">SME</span>
                                            )}
                                            {selectedContract.fullDetails.awardedToVcse && (
                                                <span className="px-2 py-1 text-xs bg-black/10 text-brand-black rounded border border-black/20">VCSE</span>
                                            )}
                                        </dd>
                                    </div>
                                )}
                            </dl>
                        </div>
                    </div>
                </div>
            )}

            <Footer />
        </>
    );
}