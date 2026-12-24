import type { Theme, Components } from '@mui/material/styles';
import { alpha } from '@mui/material/styles';
import { svgIconClasses } from '@mui/material/SvgIcon';
import { typographyClasses } from '@mui/material/Typography';
import { buttonBaseClasses } from '@mui/material/ButtonBase';
import { chipClasses } from '@mui/material/Chip';
import { iconButtonClasses } from '@mui/material/IconButton';
import { gray, toneScales } from '../themePrimitives';

/* eslint-disable import/prefer-default-export */
export const dataDisplayCustomizations: Components<Theme> = {
  MuiList: {
    styleOverrides: {
      root: {
        padding: '8px',
        display: 'flex',
        flexDirection: 'column',
        gap: 0,
      },
    },
  },
  MuiListItem: {
    styleOverrides: {
      root: ({ theme }) => ({
        [`& .${svgIconClasses.root}`]: {
          width: '1rem',
          height: '1rem',
          color: (theme.vars || theme).palette.text.secondary,
        },
        [`& .${typographyClasses.root}`]: {
          fontWeight: 500,
        },
        [`& .${buttonBaseClasses.root}`]: {
          display: 'flex',
          gap: 8,
          padding: '4px 12px',
          borderRadius: '999px', // Sarcio: fully round control
          opacity: 0.7,
          // Sarcio: selected items use a tint of the brand color instead of gray.
          '&.Mui-selected': {
            opacity: 1,
            color: (theme.vars || theme).palette.primary.main,
            backgroundColor: alpha(theme.palette.primary.main, 0.1),
            [`& .${svgIconClasses.root}`]: {
              color: (theme.vars || theme).palette.primary.main,
            },
            [`& .${typographyClasses.root}`]: {
              fontWeight: 600,
            },
            '&:focus-visible': {
              backgroundColor: alpha(theme.palette.primary.main, 0.1),
            },
            '&:hover': {
              backgroundColor: alpha(theme.palette.primary.main, 0.16),
            },
            ...theme.applyStyles('dark', {
              color: (theme.vars || theme).palette.primary.light,
              backgroundColor: alpha(theme.palette.primary.main, 0.2),
              [`& .${svgIconClasses.root}`]: {
                color: (theme.vars || theme).palette.primary.light,
              },
              '&:focus-visible': {
                backgroundColor: alpha(theme.palette.primary.main, 0.2),
              },
              '&:hover': {
                backgroundColor: alpha(theme.palette.primary.main, 0.28),
              },
            }),
          },
          '&:focus-visible': {
            backgroundColor: 'transparent',
          },
        },
      }),
    },
  },
  MuiListItemText: {
    styleOverrides: {
      primary: ({ theme }) => ({
        fontSize: theme.typography.body2.fontSize,
        fontWeight: 500,
        lineHeight: theme.typography.body2.lineHeight,
      }),
      secondary: ({ theme }) => ({
        fontSize: theme.typography.caption.fontSize,
        lineHeight: theme.typography.caption.lineHeight,
      }),
    },
  },
  MuiListSubheader: {
    styleOverrides: {
      root: ({ theme }) => ({
        backgroundColor: 'transparent',
        padding: '4px 8px',
        fontSize: theme.typography.caption.fontSize,
        fontWeight: 500,
        lineHeight: theme.typography.caption.lineHeight,
      }),
    },
  },
  MuiListItemIcon: {
    styleOverrides: {
      root: {
        minWidth: 0,
      },
    },
  },
  MuiChip: {
    defaultProps: {
      size: 'small',
    },
    styleOverrides: {
      root: ({ theme }) => ({
        border: '1px solid',
        borderRadius: '999px',
        [`& .${chipClasses.label}`]: {
          fontWeight: 600,
        },
        variants: [
          {
            props: {
              color: 'default',
            },
            style: {
              borderColor: gray[200],
              backgroundColor: gray[100],
              [`& .${chipClasses.label}`]: {
                color: gray[500],
              },
              [`& .${chipClasses.icon}`]: {
                color: gray[500],
              },
              ...theme.applyStyles('dark', {
                borderColor: gray[700],
                backgroundColor: gray[800],
                [`& .${chipClasses.label}`]: {
                  color: gray[300],
                },
                [`& .${chipClasses.icon}`]: {
                  color: gray[300],
                },
              }),
            },
          },
          // Sarcio: one variant per palette color, built from the shared scales.
          ...Object.entries(toneScales).map(([color, scale]) => ({
            props: { color: color as keyof typeof toneScales },
            style: {
              borderColor: scale[200],
              backgroundColor: scale[50],
              [`& .${chipClasses.label}, & .${chipClasses.icon}`]: {
                color: scale[500],
              },
              ...theme.applyStyles('dark', {
                borderColor: scale[800],
                backgroundColor: scale[900],
                [`& .${chipClasses.label}, & .${chipClasses.icon}`]: {
                  color: scale[300],
                },
              }),
            },
          })),
          {
            // Sarcio: an outlined gray chip reads as muted (e.g. Low priority).
            props: { color: 'default', variant: 'outlined' },
            style: {
              backgroundColor: 'transparent',
              ...theme.applyStyles('dark', { backgroundColor: 'transparent' }),
            },
          },
          {
            props: { size: 'small' },
            style: {
              maxHeight: 20,
              [`& .${chipClasses.label}`]: {
                fontSize: theme.typography.caption.fontSize,
              },
              [`& .${svgIconClasses.root}`]: {
                fontSize: theme.typography.caption.fontSize,
              },
            },
          },
          {
            props: { size: 'medium' },
            style: {
              [`& .${chipClasses.label}`]: {
                fontSize: theme.typography.caption.fontSize,
              },
            },
          },
        ],
      }),
    },
  },
  MuiTablePagination: {
    styleOverrides: {
      actions: {
        display: 'flex',
        gap: 8,
        marginRight: 6,
        [`& .${iconButtonClasses.root}`]: {
          minWidth: 0,
          width: 36,
          height: 36,
        },
      },
    },
  },
  MuiIcon: {
    defaultProps: {
      fontSize: 'small',
    },
    styleOverrides: {
      root: {
        variants: [
          {
            props: {
              fontSize: 'small',
            },
            style: {
              fontSize: '1rem',
            },
          },
        ],
      },
    },
  },
};
