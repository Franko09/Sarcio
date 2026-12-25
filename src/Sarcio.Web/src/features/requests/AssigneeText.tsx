import Typography from '@mui/material/Typography';

export const unassignedLabel = 'Unassigned';

/** The technician's name, or a muted "Unassigned" when there is none. */
export default function AssigneeText({ name }: { name: string | null }) {
  if (name) return name;

  return (
    <Typography component="span" variant="inherit" sx={{ color: 'text.secondary', fontStyle: 'italic' }}>
      {unassignedLabel}
    </Typography>
  );
}
