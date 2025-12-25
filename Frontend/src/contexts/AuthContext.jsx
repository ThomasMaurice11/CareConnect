import { createContext, useContext, useState, useEffect } from 'react';
import { jwtDecode } from 'jwt-decode';
import * as authAPI from '../lib/api/auth.js';
import signalRService from '../lib/signalR.js';

const AuthContext = createContext(undefined);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [isAuthenticated, setIsAuthenticated] = useState(false);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // Check for existing token on mount
    const token = localStorage.getItem('token');
    const userData = localStorage.getItem('user');

    if (token && userData) {
      try {
        // Decode token to check if it's still valid
        const decoded = jwtDecode(token);
        const currentTime = Date.now() / 1000;

        if (decoded.exp > currentTime) {
          // Token is still valid
          const user = JSON.parse(userData);
          setUser(user);
          setIsAuthenticated(true);
          
          // Start SignalR connection if user is authenticated
          if (user.role === 'Patient' || user.role === 'Doctor') {
            signalRService.start().catch(console.error);
          }
        } else {
          // Token expired
          localStorage.removeItem('token');
          localStorage.removeItem('user');
        }
      } catch (error) {
        console.error('Error decoding token:', error);
        localStorage.removeItem('token');
        localStorage.removeItem('user');
      }
    }
    setLoading(false);
  }, []);

  const login = async (email, password) => {
    try {
      const response = await authAPI.login(email, password);
      const { token, userId, role, username, email: userEmail } = response;

      // Store token
      localStorage.setItem('token', token);

      // Decode token to get user info
      const decoded = jwtDecode(token);
      
      // Normalize role to ensure consistency
      const normalizedRole = role ? role.charAt(0).toUpperCase() + role.slice(1).toLowerCase() : role;
      
      // Create user object
      const userData = {
        id: userId,
        userId: userId,
        username: username,
        email: userEmail,
        role: normalizedRole,
        Role: normalizedRole, // Also store as Role for compatibility
        // Additional fields will be fetched from profile endpoints
        firstName: decoded.given_name || decoded.firstName || '',
        lastName: decoded.family_name || decoded.lastName || '',
      };

      // Store user data
      localStorage.setItem('user', JSON.stringify(userData));
      setUser(userData);
      setIsAuthenticated(true);

      // Start SignalR connection for patients and doctors
      if (role === 'Patient' || role === 'Doctor') {
        signalRService.start().catch(console.error);
      }

      return true;
    } catch (error) {
      console.error('Login error:', error);
      throw error;
    }
  };

  const register = async (userData, role) => {
    try {
      let response;
      
      if (role === 'Patient') {
        response = await authAPI.registerPatient(userData);
      } else if (role === 'Doctor') {
        response = await authAPI.registerDoctor(userData);
      } else if (role === 'Admin') {
        response = await authAPI.registerAdmin(userData);
      } else {
        throw new Error('Invalid role');
      }

      const { token, userId, role: userRole, username, email } = response;

      // Store token
      localStorage.setItem('token', token);

      // Decode token to get user info
      const decoded = jwtDecode(token);
      
      // Normalize role to ensure consistency
      const normalizedRole = userRole ? userRole.charAt(0).toUpperCase() + userRole.slice(1).toLowerCase() : userRole;
      
      // Create user object
      const newUser = {
        id: userId,
        userId: userId,
        username: username,
        email: email,
        role: normalizedRole,
        Role: normalizedRole, // Also store as Role for compatibility
        firstName: userData.firstName || '',
        lastName: userData.lastName || '',
      };

      // Store user data
      localStorage.setItem('user', JSON.stringify(newUser));
      setUser(newUser);
      setIsAuthenticated(true);

      // Start SignalR connection for patients and doctors
      if (userRole === 'Patient' || userRole === 'Doctor') {
        signalRService.start().catch(console.error);
      }

      return true;
    } catch (error) {
      console.error('Registration error:', error);
      throw error;
    }
  };

  const logout = async () => {
    // Stop SignalR connection
    await signalRService.stop();
    
    // Clear storage
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    
    // Reset state
    setUser(null);
    setIsAuthenticated(false);
  };

  const updateUser = (userData) => {
    const updatedUser = { ...user, ...userData };
    localStorage.setItem('user', JSON.stringify(updatedUser));
    setUser(updatedUser);
  };

  return (
    <AuthContext.Provider
      value={{
        user,
        login,
        register,
        logout,
        updateUser,
        isAuthenticated,
        loading,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within AuthProvider');
  }
  return context;
}

