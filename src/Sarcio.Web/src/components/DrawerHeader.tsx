import type { ReactNode } from 'react';
import Box from '@mui/material/Box';
import IconButton from '@mui/material/IconButton';
import Stack from '@mui/material/Stack';
import Typography from '@mui/material/Typography';
import CloseRounded from '@mui/icons-material/CloseRounded';

interface DrawerHeaderProps {
  /** Small text above the title, e.g. the request number. */
  overline: ReactNode;
  title: ReactNode;
  /** Id for the title, so the drawer can name itself with aria-labelledby. */
  titleId: string;
  /** Buttons shown before the close button, such as "Edit". */
  actions?: ReactNode;
  onClose: () => void;
}

/** The top of a side drawer: an overline, a title and a close button. */
export default function DrawerHeader({ overline, title, titleId, actions, onClose }: DrawerHeaderProps) {
  return (
    <Stack direction="row" sx={{ alignItems: 'flex-start', gap: 1 }}>
      <Box sx={{ flexGrow: 1, minWidth: 0 }}>
        <Typography variant="overline" sx={{ color: 'text.secondary' }}>
          {overline}
        </Typography>
        <Typography id={titleId} variant="h5" component="h2">
          {title}
        </Typography>
      </Box>
      {actions}
      <IconButton aria-label="Close" onClick={onClose}>
        <CloseRounded />
      </IconButton>
    </Stack>
  );
}
