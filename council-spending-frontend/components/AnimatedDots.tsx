'use client';

export default function AnimatedDots() {
  const dots = [
    // Row 1
    { cx: 40, cy: 40, fill: '#292524', delay: 0 },
    { cx: 90, cy: 40, fill: '#ef4444', delay: 0.5 },
    { cx: 140, cy: 40, fill: '#A8A29E', delay: 1 },
    { cx: 190, cy: 40, fill: '#22c55e', delay: 0.3 },
    { cx: 240, cy: 40, fill: '#78716C', delay: 0.8 },
    { cx: 290, cy: 40, fill: '#3b82f6', delay: 0.2 },
    { cx: 340, cy: 40, fill: '#57534E', delay: 0.6 },
    
    // Row 2
    { cx: 40, cy: 90, fill: '#f59e0b', delay: 0.4 },
    { cx: 90, cy: 90, fill: '#292524', delay: 0.9 },
    { cx: 140, cy: 90, fill: '#57534E', delay: 0.1 },
    { cx: 190, cy: 90, fill: '#D6D3D1', delay: 0.7 },
    { cx: 240, cy: 90, fill: '#ec4899', delay: 0.2 },
    { cx: 290, cy: 90, fill: '#A8A29E', delay: 0.5 },
    { cx: 340, cy: 90, fill: '#292524', delay: 1.1 },
    
    // Row 3
    { cx: 40, cy: 140, fill: '#A8A29E', delay: 0.6 },
    { cx: 90, cy: 140, fill: '#8b5cf6', delay: 0.3 },
    { cx: 140, cy: 140, fill: '#292524', delay: 0.8 },
    { cx: 190, cy: 140, fill: '#78716C', delay: 0.1 },
    { cx: 240, cy: 140, fill: '#57534E', delay: 0.9 },
    { cx: 290, cy: 140, fill: '#10b981', delay: 0.4 },
    { cx: 340, cy: 140, fill: '#A8A29E', delay: 0.7 },
    
    // Row 4
    { cx: 40, cy: 190, fill: '#292524', delay: 0.2 },
    { cx: 90, cy: 190, fill: '#A8A29E', delay: 0.5 },
    { cx: 140, cy: 190, fill: '#f97316', delay: 1 },
    { cx: 190, cy: 190, fill: '#292524', delay: 0 },
    { cx: 240, cy: 190, fill: '#D6D3D1', delay: 0.6 },
    { cx: 290, cy: 190, fill: '#06b6d4', delay: 0.3 },
    { cx: 340, cy: 190, fill: '#78716C', delay: 0.8 },
    
    // Row 5
    { cx: 40, cy: 240, fill: '#57534E', delay: 0.7 },
    { cx: 90, cy: 240, fill: '#eab308', delay: 0.2 },
    { cx: 140, cy: 240, fill: '#D6D3D1', delay: 0.9 },
    { cx: 190, cy: 240, fill: '#A8A29E', delay: 0.4 },
    { cx: 240, cy: 240, fill: '#292524', delay: 1.1 },
    { cx: 290, cy: 240, fill: '#78716C', delay: 0.1 },
    { cx: 340, cy: 240, fill: '#e11d48', delay: 0.5 },
    
    // Row 6
    { cx: 40, cy: 290, fill: '#D6D3D1', delay: 0.3 },
    { cx: 90, cy: 290, fill: '#292524', delay: 0.8 },
    { cx: 140, cy: 290, fill: '#14b8a6', delay: 0.1 },
    { cx: 190, cy: 290, fill: '#57534E', delay: 0.6 },
    { cx: 240, cy: 290, fill: '#78716C', delay: 0.9 },
    { cx: 290, cy: 290, fill: '#292524', delay: 0.4 },
    { cx: 340, cy: 290, fill: '#a855f7', delay: 0.7 },
    
    // Row 7
    { cx: 40, cy: 340, fill: '#78716C', delay: 0.5 },
    { cx: 90, cy: 340, fill: '#57534E', delay: 1 },
    { cx: 140, cy: 340, fill: '#292524', delay: 0.2 },
    { cx: 190, cy: 340, fill: '#f43f5e', delay: 0.7 },
    { cx: 240, cy: 340, fill: '#A8A29E', delay: 0.3 },
    { cx: 290, cy: 340, fill: '#57534E', delay: 0.8 },
    { cx: 340, cy: 340, fill: '#292524', delay: 0.1 },
  ];

  return (
    <svg 
      width="400" 
      height="400" 
      viewBox="0 0 400 400" 
      className="w-full max-w-md"
    >
      <style>
        {`
          @keyframes float {
            0%, 100% { transform: translateY(0px); }
            50% { transform: translateY(-8px); }
          }
        `}
      </style>
      
      {dots.map((dot, i) => (
        <circle
          key={i}
          cx={dot.cx}
          cy={dot.cy}
          r={6}
          fill={dot.fill}
          style={{
            animation: `float 3s ease-in-out infinite`,
            animationDelay: `${dot.delay}s`,
            transformOrigin: `${dot.cx}px ${dot.cy}px`,
          }}
        />
      ))}
    </svg>
  );
}