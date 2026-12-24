import { NavLink, useLocation } from 'react-router';
import List from '@mui/material/List';
import ListItem from '@mui/material/ListItem';
import ListItemButton from '@mui/material/ListItemButton';
import ListItemIcon from '@mui/material/ListItemIcon';
import ListItemText from '@mui/material/ListItemText';
import ListSubheader from '@mui/material/ListSubheader';
import Stack from '@mui/material/Stack';
import { findNavItem, navItems } from './navigation';

interface MenuContentProps {
  /** Called after a link is clicked, e.g. to close the mobile drawer. */
  onNavigate?: () => void;
}

export default function MenuContent({ onNavigate }: MenuContentProps) {
  const active = findNavItem(useLocation().pathname);

  return (
    <Stack sx={{ flexGrow: 1, px: 1.5, py: 2 }}>
      <List
        dense
        component="nav"
        aria-labelledby="nav-maintenance"
        subheader={
          <ListSubheader
            id="nav-maintenance"
            disableSticky
            sx={{
              bgcolor: 'transparent',
              px: 1.5,
              pb: 0.5,
              lineHeight: 1.5,
              fontSize: '0.6875rem',
              fontWeight: 600,
              letterSpacing: '0.08em',
              textTransform: 'uppercase',
              color: 'text.secondary',
            }}
          >
            Maintenance
          </ListSubheader>
        }
      >
        {navItems.map((item) => (
          <ListItem key={item.path} disablePadding sx={{ display: 'block' }}>
            <ListItemButton
              component={NavLink}
              to={item.path}
              selected={item === active}
              onClick={onNavigate}
            >
              <ListItemIcon>{item.icon}</ListItemIcon>
              <ListItemText primary={item.label} />
            </ListItemButton>
          </ListItem>
        ))}
      </List>
    </Stack>
  );
}
