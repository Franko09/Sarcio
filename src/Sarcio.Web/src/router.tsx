import { createBrowserRouter, Navigate } from 'react-router';
import AppLayout from './layout/AppLayout';
import AssetsPage from './pages/AssetsPage';
import NotFoundPage from './pages/NotFoundPage';
import UsersPage from './pages/UsersPage';
import WorkRequestsPage from './pages/WorkRequestsPage';

export const router = createBrowserRouter([
  {
    element: <AppLayout />,
    children: [
      { index: true, element: <Navigate to="/requests" replace /> },
      // The optional number opens that request's details drawer over the list.
      { path: 'requests/:number?', element: <WorkRequestsPage /> },
      // The optional asset tag opens that equipment's details drawer over the list.
      { path: 'equipment/:tag?', element: <AssetsPage /> },
      // The optional id opens that user's details drawer over the list.
      { path: 'users/:id?', element: <UsersPage /> },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
]);
