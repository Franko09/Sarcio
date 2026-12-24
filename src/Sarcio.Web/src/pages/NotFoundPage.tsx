import { Link as RouterLink } from 'react-router';
import Button from '@mui/material/Button';
import PageHeader from '../components/PageHeader';

export default function NotFoundPage() {
  return (
    <>
      <PageHeader title="Page not found" description="There is nothing at this address." />
      <Button component={RouterLink} to="/requests" variant="outlined">
        Go to requests
      </Button>
    </>
  );
}
