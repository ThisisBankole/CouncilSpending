// council-spending-frontend/components/DataTransformationVisual.tsx

export default function DataTransformationVisual() {
  // Scattered dots (raw data)
  const scatteredDots = [
    { cx: 30, cy: 25, fill: '#A8A29E' },
    { cx: 65, cy: 45, fill: '#ef4444' },
    { cx: 45, cy: 70, fill: '#292524' },
    { cx: 80, cy: 30, fill: '#22c55e' },
    { cx: 20, cy: 55, fill: '#78716C' },
    { cx: 70, cy: 80, fill: '#3b82f6' },
    { cx: 55, cy: 20, fill: '#D6D3D1' },
    { cx: 35, cy: 85, fill: '#f59e0b' },
    { cx: 75, cy: 55, fill: '#57534E' },
    { cx: 25, cy: 40, fill: '#ec4899' },
    { cx: 60, cy: 65, fill: '#A8A29E' },
    { cx: 40, cy: 35, fill: '#8b5cf6' },
    { cx: 85, cy: 70, fill: '#78716C' },
    { cx: 50, cy: 50, fill: '#292524' },
    { cx: 15, cy: 75, fill: '#10b981' },
  ];

  // Organized grid (transformed data)
  const gridDots = [
    // Row 1
    { cx: 120, cy: 20, fill: '#292524' },
    { cx: 140, cy: 20, fill: '#ef4444' },
    { cx: 160, cy: 20, fill: '#A8A29E' },
    { cx: 180, cy: 20, fill: '#22c55e' },
    // Row 2
    { cx: 120, cy: 40, fill: '#78716C' },
    { cx: 140, cy: 40, fill: '#3b82f6' },
    { cx: 160, cy: 40, fill: '#57534E' },
    { cx: 180, cy: 40, fill: '#D6D3D1' },
    // Row 3
    { cx: 120, cy: 60, fill: '#f59e0b' },
    { cx: 140, cy: 60, fill: '#ec4899' },
    { cx: 160, cy: 60, fill: '#A8A29E' },
    { cx: 180, cy: 60, fill: '#8b5cf6' },
    // Row 4
    { cx: 120, cy: 80, fill: '#78716C' },
    { cx: 140, cy: 80, fill: '#292524' },
    { cx: 160, cy: 80, fill: '#10b981' },
    { cx: 180, cy: 80, fill: '#57534E' },
  ];

  return (
    <svg 
      width="220" 
      height="100" 
      viewBox="0 0 220 100" 
      className="w-full max-w-md"
    >
      {/* Scattered dots (left side - raw data) */}
      {scatteredDots.map((dot, i) => (
        <circle
          key={`scattered-${i}`}
          cx={dot.cx}
          cy={dot.cy}
          r={4}
          fill={dot.fill}
        />
      ))}

      {/* Arrow */}
      <g>
        <line 
          x1="95" 
          y1="50" 
          x2="110" 
          y2="50" 
          stroke="#292524" 
          strokeWidth="2"
        />
        <polygon 
          points="110,45 115,50 110,55" 
          fill="#292524"
        />
      </g>

      {/* Organized grid (right side - transformed data) */}
      {gridDots.map((dot, i) => (
        <circle
          key={`grid-${i}`}
          cx={dot.cx}
          cy={dot.cy}
          r={4}
          fill={dot.fill}
        />
      ))}
    </svg>
  );
}