import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider, useAuth } from './contexts/AuthContext';
import { Toaster } from './app/components/ui/sonner';

// Pages - will be created
import HomePage from './app/pages/HomePage';
import LoginPage from './app/pages/LoginPage';
import RegisterPage from './app/pages/RegisterPage';
import DoctorSearchPage from './app/pages/DoctorSearchPage';
import DoctorProfilePage from './app/pages/DoctorProfilePage';
import ClinicSearchPage from './app/pages/ClinicSearchPage';
import PatientDashboard from './app/pages/PatientDashboard';
import DoctorDashboard from './app/pages/DoctorDashboard';
import DoctorClinicDetailsPage from './app/pages/DoctorClinicDetailsPage';
import AdminDashboard from './app/pages/AdminDashboard';
import ClinicPage from './app/pages/ClinicPage';
import ChatPage from './app/pages/ChatPage';
import BookingFlow from './app/pages/BookingFlow';

function ProtectedRoute({ children, allowedRoles = [] }) {
  const { user, isAuthenticated, loading } = useAuth();

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600 mx-auto mb-4"></div>
          <p className="text-gray-600">Loading...</p>
        </div>
      </div>
    );
  }

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (allowedRoles.length > 0 && user) {
    const userRole = (user.role || user.Role || '').toLowerCase();
    const hasAccess = allowedRoles.some(role => role.toLowerCase() === userRole);
    
    if (!hasAccess) {
      // Redirect to appropriate dashboard based on role
      if (userRole === 'patient') {
        return <Navigate to="/" replace />;
      } else if (userRole === 'doctor') {
        return <Navigate to="/dashboard/doctor" replace />;
      } else if (userRole === 'admin') {
        return <Navigate to="/dashboard/admin" replace />;
      }
      return <Navigate to="/" replace />;
    }
  }

  return <>{children}</>;
}

function PublicRoute({ children, allowAuthenticated = false }) {
  const { user, isAuthenticated, loading } = useAuth();

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600 mx-auto mb-4"></div>
          <p className="text-gray-600">Loading...</p>
        </div>
      </div>
    );
  }

  // If allowAuthenticated is false and user is authenticated, redirect to their dashboard
  // This allows pages like login/register to redirect authenticated users
  if (!allowAuthenticated && isAuthenticated && user) {
    const role = (user.role || user.Role || '').toLowerCase();
    if (role === 'patient') {
      return <Navigate to="/" replace />;
    } else if (role === 'doctor') {
      return <Navigate to="/dashboard/doctor" replace />;
    } else if (role === 'admin') {
      return <Navigate to="/dashboard/admin" replace />;
    }
  }

  return <>{children}</>;
}

function AppRoutes() {
  return (
    <Routes>
      <Route path="/" element={<HomePage />} />
      <Route path="/login" element={<PublicRoute><LoginPage /></PublicRoute>} />
      <Route path="/register" element={<PublicRoute><RegisterPage /></PublicRoute>} />
      <Route path="/doctors" element={<DoctorSearchPage />} />
      <Route path="/doctors/:doctorId" element={<DoctorProfilePage />} />
      <Route path="/clinics" element={<ClinicSearchPage />} />
      <Route path="/clinics/:clinicId" element={<ClinicPage />} />
      <Route
        path="/booking/:doctorId"
        element={
          <ProtectedRoute allowedRoles={['Patient', 'patient']}>
            <BookingFlow />
          </ProtectedRoute>
        }
      />
      <Route
        path="/dashboard/patient"
        element={
          <ProtectedRoute allowedRoles={['Patient', 'patient']}>
            <PatientDashboard />
          </ProtectedRoute>
        }
      />
      <Route
        path="/dashboard/doctor"
        element={
          <ProtectedRoute allowedRoles={['Doctor', 'doctor']}>
            <DoctorDashboard />
          </ProtectedRoute>
        }
      />
      <Route
        path="/dashboard/doctor/clinics/:clinicId"
        element={
          <ProtectedRoute allowedRoles={['Doctor', 'doctor']}>
            <DoctorClinicDetailsPage />
          </ProtectedRoute>
        }
      />
      <Route
        path="/dashboard/admin"
        element={
          <ProtectedRoute allowedRoles={['Admin', 'admin']}>
            <AdminDashboard />
          </ProtectedRoute>
        }
      />
      <Route
        path="/chat"
        element={
          <ProtectedRoute allowedRoles={['Patient', 'patient', 'Doctor', 'doctor']}>
            <ChatPage />
          </ProtectedRoute>
        }
      />
    </Routes>
  );
}

export default function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <AppRoutes />
        <Toaster />
      </AuthProvider>
    </BrowserRouter>
  );
}
