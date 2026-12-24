import { Outlet } from 'react-router';
import Box from '@mui/material/Box';
import AppNavbar from './AppNavbar';
import Header, { topBarHeight } from './Header';
import SideMenu from './SideMenu';

/** Dashboard shell: side navigation, top bar, and the current page. */
export default function AppLayout() {
  return (
    <Box sx={{ display: 'flex' }}>
      <SideMenu />
      <AppNavbar />
      <Box
        component="main"
        sx={{
          flexGrow: 1,
          minWidth: 0,
          height: '100dvh',
          overflow: 'auto',
          display: 'flex',
          flexDirection: 'column',
          bgcolor: 'background.default',
          pt: { xs: `${topBarHeight}px`, md: 0 },
        }}
      >
        <Header />
        {/* Grows to fill the screen, so a page can let a table take the remaining height. */}
        <Box
          sx={{
            flex: '1 0 0',
            display: 'flex',
            flexDirection: 'column',
            width: '100%',
            maxWidth: 1700,
            px: { xs: 2, sm: 3, md: 4 },
            py: { xs: 3, md: 4 },
          }}
        >
          <Outlet />
        </Box>
      </Box>
    </Box>
  );
}
