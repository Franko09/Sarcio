import type { Theme, Components } from '@mui/material/styles';
import { alpha } from '@mui/material/styles';
import { brand, gray, green, orange, red } from '../themePrimitives';

// Sarcio: the template colored every alert orange; each severity now gets its own color.
const alertColors = { error: red, warning: orange, success: green, info: brand };

/* eslint-disable import/prefer-default-export */
export const feedbackCustomizations: Components<Theme> = {
  MuiAlert: {
    styleOverrides: {
      root: ({ theme, ownerState }) => {
        const color = alertColors[ownerState.color ?? ownerState.severity ?? 'success'];
        return {
          borderRadius: 16,
          backgroundColor: color[50],
          color: (theme.vars || theme).palette.text.primary,
          border: `1px solid ${alpha(color[300], 0.5)}`,
          '& .MuiAlert-icon': {
            color: color[500],
          },
          ...theme.applyStyles('dark', {
            backgroundColor: `${alpha(color[900], 0.5)}`,
            border: `1px solid ${alpha(color[800], 0.5)}`,
            '& .MuiAlert-icon': {
              color: color[300],
            },
          }),
        };
      },
    },
  },
  MuiDialog: {
    styleOverrides: {
      root: ({ theme }) => ({
        '& .MuiDialog-paper': {
          borderRadius: '16px',
          border: '1px solid',
          borderColor: (theme.vars || theme).palette.divider,
        },
      }),
    },
  },
  MuiLinearProgress: {
    styleOverrides: {
      root: ({ theme }) => ({
        height: 8,
        borderRadius: 8,
        backgroundColor: gray[200],
        ...theme.applyStyles('dark', {
          backgroundColor: gray[800],
        }),
      }),
    },
  },
};
