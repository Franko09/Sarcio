import { createBrowserRouter, Navigate } from 'react-router';
import AppLayout from './layout/AppLayout';
import NotFoundPage from './pages/NotFoundPage';
import RequestsPage from './pages/RequestsPage';

export const router = createBrowserRouter([
  {
    element: <AppLayout />,
    children: [
      { index: true, element: <Navigate to="/requests" replace /> },
      { path: 'requests', element: <RequestsPage /> },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
]);
