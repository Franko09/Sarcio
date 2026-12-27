import Box from '@mui/material/Box';
import Tooltip from '@mui/material/Tooltip';
import WarningAmberRounded from '@mui/icons-material/WarningAmberRounded';
import { formatFullDateTime, formatShortDateTime } from '../../lib/dates';

interface DateTimeCellProps {
  value: Date;
  /** Shows the date in red with a warning icon. */
  overdue?: boolean;
}

/** A short local date and time, with the full date and time on hover. */
export default function DateTimeCell({ value, overdue = false }: DateTimeCellProps) {
  const fullDate = formatFullDateTime(value);

  return (
    <Tooltip title={overdue ? `Overdue since ${fullDate}` : fullDate}>
      <Box
        component="span"
        sx={{
          display: 'inline-flex',
          alignItems: 'center',
          gap: 0.5,
          ...(overdue && { color: 'error.main', fontWeight: 600 }),
        }}
      >
        {overdue && <WarningAmberRounded fontSize="small" titleAccess="Overdue" />}
        {formatShortDateTime(value)}
      </Box>
    </Tooltip>
  );
}
