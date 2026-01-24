'use client';

import { useState, useRef, useEffect } from 'react';
import { Search, ChevronDown, Check } from 'lucide-react';

interface Option {
  value: string;
  label: string;
  count?: number;
}

interface SearchableDropdownProps {
  options: Option[];
  value: string;
  onChange: (value: string) => void;
  placeholder: string;
  disabled?: boolean;
}

export default function SearchableDropdown({
  options,
  value,
  onChange,
  placeholder,
  disabled = false,
}: SearchableDropdownProps) {
  const [isOpen, setIsOpen] = useState(false);
  const [searchTerm, setSearchTerm] = useState('');
  const dropdownRef = useRef<HTMLDivElement>(null);

  const filteredOptions = options.filter(option =>
    option.label.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const selectedOption = options.find(opt => opt.value === value);

  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (dropdownRef.current && !dropdownRef.current.contains(event.target as Node)) {
        setIsOpen(false);
        setSearchTerm('');
      }
    };

    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  const handleSelect = (optionValue: string) => {
    onChange(optionValue);
    setIsOpen(false);
    setSearchTerm('');
  };

  return (
    <div ref={dropdownRef} className="relative min-w-[200px]">
      <button
        type="button"
        onClick={() => !disabled && setIsOpen(!isOpen)}
        disabled={disabled}
        className="w-full flex items-center justify-between pl-4 pr-3 py-2.5 bg-[#F5F1ED] border border-brand-gray-300 text-stone-900 rounded-md focus:ring-2 focus:ring-brand-black focus:border-transparent text-sm disabled:opacity-50 disabled:cursor-not-allowed hover:bg-[#E5DCD3] transition-colors"
      >
        <span className={!selectedOption ? 'text-brand-gray-400' : ''}>
          {selectedOption?.label || placeholder}
        </span>
        <ChevronDown className="w-4 h-4 text-brand-gray-400" />
      </button>

      {isOpen && (
        <div className="absolute z-50 w-full mt-1 bg-brand-gray-800 border border-brand-gray-700 rounded-md shadow-xl max-h-80 overflow-hidden">
          {/* Search Input */}
          <div className="p-2 border-b border-brand-gray-700">
            <div className="relative">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-brand-gray-400" />
              <input
                type="text"
                placeholder="Search..."
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                className="w-full pl-9 pr-3 py-2 bg-brand-gray-900 border border-brand-gray-700 text-gray-100 rounded-md focus:ring-2 focus:ring-teal-500 focus:border-transparent text-sm placeholder:text-brand-gray-400"
                autoFocus
              />
            </div>
          </div>

          {/* Options List */}
          <div className="overflow-y-auto max-h-64">
            {filteredOptions.length === 0 ? (
              <div className="px-4 py-3 text-sm text-brand-gray-400 text-center">
                No results found
              </div>
            ) : (
              filteredOptions.map((option) => (
                <button
                  key={option.value}
                  type="button"
                  onClick={() => handleSelect(option.value)}
                  className="w-full flex items-center justify-between px-4 py-2.5 text-sm text-left hover:bg-brand-gray-700 transition-colors group"
                >
                  <div className="flex items-center gap-2 flex-1">
                    {value === option.value && (
                      <Check className="w-4 h-4 text-teal-400 flex-shrink-0" />
                    )}
                    <span className={`${value === option.value ? 'text-teal-400 font-medium' : 'text-gray-100'}`}>
                      {option.label}
                    </span>
                  </div>
                  {option.count !== undefined && (
                    <span className="ml-2 px-2 py-0.5 bg-brand-gray-900 text-brand-gray-400 text-xs rounded group-hover:bg-brand-gray-950">
                      {option.count.toLocaleString()}
                    </span>
                  )}
                </button>
              ))
            )}
          </div>
        </div>
      )}
    </div>
  );
}