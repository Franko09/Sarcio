import { useState } from 'react';
import AppBar from '@mui/material/AppBar';
import Box from '@mui/material/Box';
import Toolbar from '@mui/material/Toolbar';
import MenuRoundedIcon from '@mui/icons-material/MenuRounded';
import ColorModeIconDropdown from '../theme/ColorModeIconDropdown';
import AppLogo from './AppLogo';
import MenuButton from './MenuButton';
import SideMenuMobile from './SideMenuMobile';
import { topBarHeight } from './Header';

/** Top bar on small screens, with the button that opens the navigation drawer. */
export default function AppNavbar() {
  const [open, setOpen] = useState(false);

  return (
    <AppBar
      position="fixed"
      sx={{
        display: { xs: 'flex', md: 'none' },
        boxShadow: 0,
        bgcolor: 'background.paper',
        backgroundImage: 'none',
        borderBottom: '1px solid',
        borderColor: 'divider',
      }}
    >
      <Toolbar disableGutters sx={{ gap: 1.5, px: 2, minHeight: { xs: topBarHeight } }}>
        <MenuButton aria-label="Open navigation" onClick={() => setOpen(true)}>
          <MenuRoundedIcon />
        </MenuButton>
        <AppLogo />
        <Box sx={{ flexGrow: 1 }} />
        <ColorModeIconDropdown />
        <SideMenuMobile open={open} onClose={() => setOpen(false)} />
      </Toolbar>
    </AppBar>
  );
}
