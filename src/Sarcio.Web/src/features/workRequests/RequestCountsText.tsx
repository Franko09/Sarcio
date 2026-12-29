import Link from '@mui/material/Link';
import { Link as RouterLink } from 'react-router';
import { describeRequestCounts } from './requestCounts';
import type { RequestCounts } from './types';

/** "2 open, 5 in total · View requests", the link going to the request list showing those requests. */
export default function RequestCountsText({ counts, listUrl }: { counts: RequestCounts; listUrl: string }) {
  return (
    <>
      {describeRequestCounts(counts)}
      {counts.total > 0 && (
        <>
          {' · '}
          <Link component={RouterLink} to={listUrl}>
            View requests
          </Link>
        </>
      )}
    </>
  );
}
