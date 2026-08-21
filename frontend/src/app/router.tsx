import { createBrowserRouter, RouterProvider } from "react-router-dom";
import { LoginPage } from "../features/auth/pages/LoginPage";
import { RegisterPage } from "../features/auth/pages/RegisterPage";
import { ForgotPasswordPage } from "../features/auth/pages/ForgotPasswordPage";
import { ResetPasswordPage } from "../features/auth/pages/ResetPasswordPage";
import { ProtectedRoute } from "../shared/components/ProtectedRoute";
import { TripsListPage } from "../features/trips/pages/TripsListPage";
import { TripDetailPage } from "../features/trips/pages/TripDetailPage";
import { AcceptInvitationPage } from "../features/trips/pages/AcceptInvitationPage";
import { ExpensesListPage } from "../features/expenses/pages/ExpensesListPage";
import { SettlementsPage } from "../features/expenses/pages/SettlementsPage";
import { DashboardPage } from "../features/expenses/pages/DashboardPage";
import { HistoryPage } from "../features/expenses/pages/HistoryPage";
import { ProfilePage } from "../features/users/pages/ProfilePage";
import { LandingPage } from "../features/landing/pages/LandingPage";

const router = createBrowserRouter([
  {
    path: "/",
    element: (
      <ProtectedRoute>
        <TripsListPage />
      </ProtectedRoute>
    ),
  },
  {
    path: "/trips/:tripId",
    element: (
      <ProtectedRoute>
        <TripDetailPage />
      </ProtectedRoute>
    ),
  },
  {
    path: "/trips/:tripId/expenses",
    element: (
      <ProtectedRoute>
        <ExpensesListPage />
      </ProtectedRoute>
    ),
  },
  {
    path: "/trips/:tripId/settlements",
    element: (
      <ProtectedRoute>
        <SettlementsPage />
      </ProtectedRoute>
    ),
  },
  {
    path: "/trips/:tripId/dashboard",
    element: (
      <ProtectedRoute>
        <DashboardPage />
      </ProtectedRoute>
    ),
  },
  {
    path: "/trips/:tripId/history",
    element: (
      <ProtectedRoute>
        <HistoryPage />
      </ProtectedRoute>
    ),
  },
  {
    path: "/profile",
    element: (
      <ProtectedRoute>
        <ProfilePage />
      </ProtectedRoute>
    ),
  },
  { path: "/invitations/accept", element: <AcceptInvitationPage /> },
  { path: "/home", element: <LandingPage /> },
  { path: "/login", element: <LoginPage /> },
  { path: "/register", element: <RegisterPage /> },
  { path: "/forgot-password", element: <ForgotPasswordPage /> },
  { path: "/reset-password", element: <ResetPasswordPage /> },
]);

export function AppRouter() {
  return <RouterProvider router={router} />;
}
