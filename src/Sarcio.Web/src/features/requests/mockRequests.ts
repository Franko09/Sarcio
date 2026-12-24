import type { Priority, WorkRequest, WorkRequestStatus } from './types';

// Temporary data for the request list until the API serves it (#3).

/** Hours from reporting to due date, per priority. */
const hoursToDue: Record<Priority, number> = {
  Critical: 4,
  High: 24,
  Normal: 72,
  Low: 120,
};

const hour = 60 * 60 * 1000;

function request(
  n: number,
  title: string,
  machine: string,
  priority: Priority,
  status: WorkRequestStatus,
  reportedBy: string,
  assignedTo: string | null,
  reportedHoursAgo: number,
): WorkRequest {
  const reportedAt = Date.now() - reportedHoursAgo * hour;
  return {
    id: String(n),
    number: `WR-${n}`,
    title,
    machine,
    priority,
    status,
    reportedBy,
    assignedTo,
    reportedAt: new Date(reportedAt).toISOString(),
    dueAt: new Date(reportedAt + hoursToDue[priority] * hour).toISOString(),
  };
}

export const mockRequests: WorkRequest[] = [
  request(1001, 'Hydraulic leak under the ram', 'Press 3', 'Critical', 'InProgress', 'Marc Tremblay', 'Julie Gagnon', 2),
  request(1002, 'Conveyor belt slipping at the infeed', 'Conveyor A', 'High', 'Assigned', 'Sophie Roy', 'Kevin Bouchard', 5),
  request(1003, 'Spindle making grinding noise', 'CNC Lathe 2', 'High', 'Reported', 'Luc Pelletier', null, 1),
  request(1004, 'Emergency stop button stuck', 'Press 1', 'Critical', 'Done', 'Marc Tremblay', 'Julie Gagnon', 30),
  request(1005, 'Coolant pump not starting', 'CNC Mill 1', 'Normal', 'WaitingForParts', 'Nadia Côté', 'Kevin Bouchard', 50),
  request(1006, 'Air compressor pressure drops', 'Compressor 2', 'High', 'InProgress', 'Éric Lavoie', 'Simon Fortin', 20),
  request(1007, 'Label printer misaligned', 'Packaging Line', 'Low', 'Reported', 'Sophie Roy', null, 26),
  request(1008, 'Weld spatter on fixture clamps', 'Welding Cell 4', 'Normal', 'Assigned', 'Luc Pelletier', 'Simon Fortin', 40),
  request(1009, 'Overhead light flickering', 'Assembly Bay', 'Low', 'Closed', 'Nadia Côté', 'Kevin Bouchard', 200),
  request(1010, 'Robot arm stops mid-cycle', 'Robot Cell 1', 'Critical', 'Reported', 'Éric Lavoie', null, 6),
  request(1011, 'Oil level warning on gearbox', 'Conveyor B', 'Normal', 'InProgress', 'Sophie Roy', 'Julie Gagnon', 60),
  request(1012, 'Door interlock sensor faulty', 'CNC Mill 2', 'High', 'WaitingForParts', 'Marc Tremblay', 'Simon Fortin', 30),
  request(1013, 'Squeaking roller on line 2', 'Packaging Line', 'Low', 'Cancelled', 'Luc Pelletier', null, 150),
  request(1014, 'Temperature controller error E04', 'Oven 1', 'High', 'Done', 'Nadia Côté', 'Kevin Bouchard', 70),
  request(1015, 'Chuck jaws worn', 'CNC Lathe 1', 'Normal', 'Reported', 'Éric Lavoie', null, 10),
  request(1016, 'Forklift charger not charging', 'Shipping Dock', 'Normal', 'Closed', 'Sophie Roy', 'Simon Fortin', 300),
  request(1017, 'Vacuum gripper losing parts', 'Robot Cell 2', 'High', 'Assigned', 'Marc Tremblay', 'Julie Gagnon', 3),
  request(1018, 'Guard panel bolt missing', 'Press 2', 'Low', 'Done', 'Luc Pelletier', 'Kevin Bouchard', 90),
  request(1019, 'Exhaust fan vibration', 'Paint Booth', 'Normal', 'InProgress', 'Nadia Côté', 'Simon Fortin', 100),
  request(1020, 'Scale reading off by 2 kg', 'Shipping Dock', 'Low', 'Reported', 'Éric Lavoie', null, 130),
];
