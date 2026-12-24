import Box from '@mui/material/Box';
import ColorModeIconDropdown from '../theme/ColorModeIconDropdown';
import NavbarBreadcrumbs from './NavbarBreadcrumbs';

/** Height of the top bar, shared with the side menu header so their borders line up. */
export const topBarHeight = 64;

/** Top bar above the page content on medium screens and up. */
export default function Header() {
  return (
    <Box
      component="header"
      sx={{
        display: { xs: 'none', md: 'flex' },
        position: 'sticky',
        top: 0,
        zIndex: 'appBar',
        height: topBarHeight,
        flexShrink: 0,
        alignItems: 'center',
        justifyContent: 'space-between',
        gap: 2,
        px: 4,
        bgcolor: 'background.default',
        borderBottom: '1px solid',
        borderColor: 'divider',
      }}
    >
      <NavbarBreadcrumbs />
      <ColorModeIconDropdown />
    </Box>
  );
}
