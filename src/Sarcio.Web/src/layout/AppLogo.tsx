import Box from '@mui/material/Box';
import Stack from '@mui/material/Stack';
import Typography from '@mui/material/Typography';
import BuildRoundedIcon from '@mui/icons-material/BuildRounded';

/** App icon and name, shown at the top of the side menu and in the mobile top bar. */
export default function AppLogo() {
  return (
    <Stack direction="row" spacing={1.25} sx={{ alignItems: 'center' }}>
      <Box
        sx={{
          width: 28,
          height: 28,
          borderRadius: '999px',
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          backgroundImage:
            'linear-gradient(135deg, hsl(210, 98%, 60%) 0%, hsl(210, 100%, 35%) 100%)',
          color: 'hsla(210, 100%, 95%, 0.95)',
          boxShadow: 'inset 0 1px 2px rgba(255, 255, 255, 0.35)',
        }}
      >
        <BuildRoundedIcon color="inherit" sx={{ fontSize: '1rem' }} />
      </Box>
      <Typography
        component="span"
        sx={{ fontSize: '1.125rem', fontWeight: 700, letterSpacing: '-0.01em', color: 'text.primary' }}
      >
        Sarcio
      </Typography>
    </Stack>
  );
}
