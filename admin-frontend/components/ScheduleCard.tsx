"use client";

interface ScheduleCardProps {
  schedule: {
    enabled: boolean;
    time: string;
    frequency: string;
    timezone: string;
    nextRun: string;
  } | null;
}

export default function ScheduleCard({ schedule }: ScheduleCardProps) {
  if (!schedule) return null;

  const getTimeUntilNextRun = () => {
    const next = new Date(schedule.nextRun);
    const now = new Date();
    const diff = next.getTime() - now.getTime();
    
    const hours = Math.floor(diff / (1000 * 60 * 60));
    const minutes = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60));
    
    if (hours > 0) {
      return `${hours}h ${minutes}m`;
    }
    return `${minutes}m`;
  };

  return (
    <div className="bg-brand-gray-900 rounded-lg shadow-lg border border-brand-gray-800 p-6">
      <div className="flex items-center justify-between mb-4">
        <h2 className="text-xl font-semibold text-foreground">Schedule</h2>
        <span className={`px-3 py-1 rounded-full text-sm ${
          schedule.enabled 
            ? 'bg-green-500/20 text-green-400' 
            : 'bg-brand-gray-700 text-brand-gray-400'
        }`}>
          {schedule.enabled ? 'Enabled' : 'Disabled'}
        </span>
      </div>

      <div className="space-y-4">
        <div>
          <div className="text-brand-gray-400 text-sm mb-1">Frequency</div>
          <div className="text-foreground font-medium capitalize">{schedule.frequency}</div>
        </div>

        <div>
          <div className="text-brand-gray-400 text-sm mb-1">Time</div>
          <div className="text-foreground font-medium">{schedule.time} {schedule.timezone}</div>
        </div>

        <div>
          <div className="text-brand-gray-400 text-sm mb-1">Next Run</div>
          <div className="text-foreground font-medium">
            {new Date(schedule.nextRun).toLocaleString()}
          </div>
          <div className="text-brand-gray-500 text-sm mt-1">
            in {getTimeUntilNextRun()}
          </div>
        </div>
      </div>
    </div>
  );
}