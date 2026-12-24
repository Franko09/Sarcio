import Box from '@mui/material/Box';
import Drawer, { drawerClasses } from '@mui/material/Drawer';
import Stack from '@mui/material/Stack';
import AppLogo from './AppLogo';
import MenuContent from './MenuContent';
import { topBarHeight } from './Header';

interface SideMenuMobileProps {
  open: boolean;
  onClose: () => void;
}

/** Side navigation as a slide-in drawer on small screens. */
export default function SideMenuMobile({ open, onClose }: SideMenuMobileProps) {
  return (
    <Drawer
      anchor="left"
      open={open}
      onClose={onClose}
      sx={{
        zIndex: (theme) => theme.zIndex.drawer + 1,
        [`& .${drawerClasses.paper}`]: {
          backgroundImage: 'none',
          backgroundColor: 'background.paper',
        },
      }}
    >
      <Stack sx={{ width: 260, maxWidth: '80dvw', height: '100%' }}>
        <Box
          sx={{
            display: 'flex',
            alignItems: 'center',
            px: 2.5,
            height: topBarHeight,
            flexShrink: 0,
            borderBottom: '1px solid',
            borderColor: 'divider',
          }}
        >
          <AppLogo />
        </Box>
        <MenuContent onNavigate={onClose} />
      </Stack>
    </Drawer>
  );
}
