
export default function Logo({ className = "h-8 w-auto" }: { className?: string }) {
    return (
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 400 200" className={className}>
            <rect x="50" y="50" width="300" height="100" rx="50" ry="50"
                fill="none" stroke="currentColor" strokeWidth="4" />

            <path d="M 110 80 Q 95 80 95 95 Q 95 110 110 110 Q 115 110 115 105 Q 115 100 110 100 Q 107 100 107 95 Q 107 92 110 92 Q 120 92 120 100 Q 120 115 110 120 Q 90 120 90 95 Q 90 75 110 75 Q 125 75 125 90"
                fill="none" stroke="currentColor" strokeWidth="2.5" />

            <path d="M 135 85 Q 140 90 135 95" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" />
            <path d="M 145 80 Q 153 90 145 100" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" />
            <path d="M 155 75 Q 165 90 155 105" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" />

            <text x="180" y="95" fontFamily="Google Sans Flex, system-ui, sans-serif" fontSize="34" fontWeight="600" fill="currentColor">Public</text>
            <text x="180" y="125" fontFamily="Google Sans Flex, system-ui, sans-serif" fontSize="34" fontWeight="600" fill="currentColor">Listener</text>
        </svg>
    );
}