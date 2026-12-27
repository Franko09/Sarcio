import Skeleton from '@mui/material/Skeleton';
import Stack from '@mui/material/Stack';

interface DetailsSkeletonProps {
  /** What a screen reader hears while it loads, e.g. "Loading request". */
  label: string;
  /** How many label and value lines to show. */
  lines?: number;
}

/** Grey placeholders the shape of a details drawer: chips, a text block and lines. */
export default function DetailsSkeleton({ label, lines = 5 }: DetailsSkeletonProps) {
  return (
    <Stack sx={{ gap: 1.5 }} aria-busy="true" aria-label={label}>
      <Stack direction="row" sx={{ gap: 1 }}>
        <Skeleton variant="rounded" width={90} height={24} />
        <Skeleton variant="rounded" width={120} height={24} />
      </Stack>
      <Skeleton variant="text" width="40%" />
      <Skeleton variant="rounded" height={64} />
      {Array.from({ length: lines }, (_, i) => (
        <Skeleton key={i} variant="text" />
      ))}
    </Stack>
  );
}
