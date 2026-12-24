import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { RouterProvider } from 'react-router'
import CssBaseline from '@mui/material/CssBaseline'
import AppTheme from './theme/AppTheme'
import { router } from './router'

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <AppTheme>
      <CssBaseline enableColorScheme />
      <RouterProvider router={router} />
    </AppTheme>
  </StrictMode>,
)
