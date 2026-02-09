
'use client';

import { Calendar } from 'lucide-react';

interface DateRangePickerProps {
  startDate: string;
  endDate: string;
  onStartDateChange: (date: string) => void;
  onEndDateChange: (date: string) => void;
}

export default function DateRangePicker({
  startDate,
  endDate,
  onStartDateChange,
  onEndDateChange,
}: DateRangePickerProps) {
  return (
    <div className="flex flex-col md:flex-row gap-2 items-center w-full md:w-auto">
      <div className="relative w-full md:w-auto">
        <Calendar className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-brand-gray-500 pointer-events-none" />
        <input
          aria-label='start date'
          type="date"
          value={startDate}
          onChange={(e) => onStartDateChange(e.target.value)}
          className="appearance-none pl-10 pr-4 py-2.5 bg-[#F5F1ED] border border-brand-gray-300 text-stone-900 rounded-md focus:ring-2 focus:ring-brand-black focus:border-transparent text-sm w-full md:min-w-[160px] shadow-sm"
        />
      </div>
      
      <span className="text-brand-gray-500 text-sm hidden md:inline">to</span>
      
      <div className="relative w-full md:w-auto">
        <Calendar className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-brand-gray-500 pointer-events-none" />
        <input
          aria-label='end date'
          type="date"
          value={endDate}
          onChange={(e) => onEndDateChange(e.target.value)}
          className="appearance-none pl-10 pr-4 py-2.5 bg-[#F5F1ED] border border-brand-gray-300 text-stone-900 rounded-md focus:ring-2 focus:ring-brand-black focus:border-transparent text-sm w-full md:min-w-[160px] shadow-sm"
        />
      </div>
    </div>
  );
}