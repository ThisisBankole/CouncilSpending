

export default function FlowingDotsPattern() {
  const dots = [
    // Top flowing curve
    { cx: 30, cy: 40, fill: '#1e3a8a' },
    { cx: 60, cy: 32, fill: '#7c3aed' },
    { cx: 90, cy: 28, fill: '#db2777' },
    { cx: 120, cy: 32, fill: '#dc2626' },
    { cx: 150, cy: 40, fill: '#ea580c' },
    { cx: 180, cy: 50, fill: '#d97706' },
    { cx: 210, cy: 58, fill: '#65a30d' },
    { cx: 240, cy: 62, fill: '#16a34a' },
    { cx: 270, cy: 58, fill: '#059669' },
    { cx: 300, cy: 50, fill: '#0891b2' },
    { cx: 330, cy: 40, fill: '#0284c7' },
    { cx: 360, cy: 32, fill: '#2563eb' },
    { cx: 390, cy: 28, fill: '#4f46e5' },
    
    // Second curve
    { cx: 45, cy: 70, fill: '#9333ea' },
    { cx: 75, cy: 65, fill: '#c026d3' },
    { cx: 105, cy: 62, fill: '#e11d48' },
    { cx: 135, cy: 65, fill: '#f43f5e' },
    { cx: 165, cy: 70, fill: '#f97316' },
    { cx: 195, cy: 77, fill: '#eab308' },
    { cx: 225, cy: 82, fill: '#84cc16' },
    { cx: 255, cy: 85, fill: '#22c55e' },
    { cx: 285, cy: 82, fill: '#10b981' },
    { cx: 315, cy: 77, fill: '#14b8a6' },
    { cx: 345, cy: 70, fill: '#06b6d4' },
    { cx: 375, cy: 65, fill: '#3b82f6' },
    
    // Third curve
    { cx: 35, cy: 100, fill: '#6366f1' },
    { cx: 65, cy: 98, fill: '#8b5cf6' },
    { cx: 95, cy: 96, fill: '#a855f7' },
    { cx: 125, cy: 98, fill: '#d946ef' },
    { cx: 155, cy: 100, fill: '#ec4899' },
    { cx: 185, cy: 104, fill: '#fb7185' },
    { cx: 215, cy: 107, fill: '#fbbf24' },
    { cx: 245, cy: 110, fill: '#facc15' },
    { cx: 275, cy: 107, fill: '#a3e635' },
    { cx: 305, cy: 104, fill: '#4ade80' },
    { cx: 335, cy: 100, fill: '#34d399' },
    { cx: 365, cy: 98, fill: '#2dd4bf' },
    { cx: 395, cy: 96, fill: '#22d3ee' },
    
    // Fourth curve
    { cx: 50, cy: 130, fill: '#0ea5e9' },
    { cx: 80, cy: 132, fill: '#3b82f6' },
    { cx: 110, cy: 135, fill: '#6366f1' },
    { cx: 140, cy: 132, fill: '#8b5cf6' },
    { cx: 170, cy: 130, fill: '#a855f7' },
    { cx: 200, cy: 127, fill: '#c026d3' },
    { cx: 230, cy: 125, fill: '#e11d48' },
    { cx: 260, cy: 127, fill: '#f59e0b' },
    { cx: 290, cy: 130, fill: '#eab308' },
    { cx: 320, cy: 132, fill: '#84cc16' },
    { cx: 350, cy: 135, fill: '#22c55e' },
    { cx: 380, cy: 132, fill: '#10b981' },
    
    // Bottom curve
    { cx: 40, cy: 160, fill: '#14b8a6' },
    { cx: 70, cy: 165, fill: '#06b6d4' },
    { cx: 100, cy: 168, fill: '#0891b2' },
    { cx: 130, cy: 165, fill: '#0284c7' },
    { cx: 160, cy: 160, fill: '#2563eb' },
    { cx: 190, cy: 157, fill: '#4f46e5' },
    { cx: 220, cy: 155, fill: '#7c3aed' },
    { cx: 250, cy: 157, fill: '#9333ea' },
    { cx: 280, cy: 160, fill: '#c026d3' },
    { cx: 310, cy: 165, fill: '#db2777' },
    { cx: 340, cy: 168, fill: '#e11d48' },
    { cx: 370, cy: 165, fill: '#f43f5e' },
    { cx: 400, cy: 160, fill: '#fb7185' },
  ];

  return (
    <svg 
      width="500" 
      height="300" 
      viewBox="0 0 420 200" 
      className="w-full max-w-3xl mx-auto"
    >
      {dots.map((dot, i) => (
        <circle
          key={i}
          cx={dot.cx}
          cy={dot.cy}
          r={5}
          fill={dot.fill}
        />
      ))}
    </svg>
  );
}