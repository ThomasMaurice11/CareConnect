import { useState, useEffect } from 'react';
import { Users, UserCheck, Calendar, Building2, AlertCircle, TrendingUp, Search, Filter, Download, Eye, Ban, CheckCircle2 } from 'lucide-react';
import { Header } from '../components/Header';
import { Footer } from '../components/Footer';
import { Card, CardContent, CardHeader, CardTitle } from '../components/ui/card';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '../components/ui/tabs';
import { Button } from '../components/ui/button';
import { Badge } from '../components/ui/badge';
import { Input } from '../components/ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '../components/ui/select';
import { useAuth } from '../../contexts/AuthContext';
import * as adminAPI from '../../lib/api/admin';
import { toast } from 'sonner';

export default function AdminDashboard() {
  const { user } = useAuth();
  const [analytics, setAnalytics] = useState(null);
  const [pendingDoctors, setPendingDoctors] = useState([]);
  const [pendingClinics, setPendingClinics] = useState([]);
  const [users, setUsers] = useState([]);
  const [allDoctors, setAllDoctors] = useState([]);
  const [allClinics, setAllClinics] = useState([]);
  const [loading, setLoading] = useState(true);
  const [userFilter, setUserFilter] = useState('all');
  const [userSearch, setUserSearch] = useState('');
  const [currentPage, setCurrentPage] = useState(1);
  const [totalUsers, setTotalUsers] = useState(0);


  const loadDashboardData = async () => {
    try {
      setLoading(true);
      const [analyticsData, doctorsData, clinicsData, usersData] = await Promise.all([
        adminAPI.getSystemAnalytics().catch(() => null),
        adminAPI.getPendingDoctors().catch(() => []),
        adminAPI.getPendingClinics().catch(() => []),
        adminAPI.getAllUsers(userFilter === 'all' ? null : userFilter, currentPage, 20).catch(() => ({ users: [], totalCount: 0 })),
      ]);

      setAnalytics(analyticsData);
      setPendingDoctors(doctorsData || []);
      setPendingClinics(clinicsData || []);
      setUsers(usersData.users || []);
      setTotalUsers(usersData.totalCount || 0);
    } catch (error) {
      console.error('Error loading dashboard:', error);
      toast.error('Failed to load dashboard data');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (user) {
      loadDashboardData();
    }
  }, [user, userFilter, currentPage]);

  const handleVerifyDoctor = async (doctorId) => {
    try {
      await adminAPI.verifyDoctor(doctorId);
      toast.success('Doctor verified successfully');
      loadDashboardData();
    } catch (error) {
      toast.error(error.response?.data || 'Failed to verify doctor');
    }
  };

  const handleVerifyClinic = async (clinicId) => {
    try {
      await adminAPI.verifyClinic(clinicId);
      toast.success('Clinic verified successfully');
      loadDashboardData();
    } catch (error) {
      toast.error(error.response?.data || 'Failed to verify clinic');
    }
  };

  const handleDeactivateUser = async (userId) => {
    if (!confirm('Are you sure you want to deactivate this user?')) return;
    try {
      await adminAPI.deleteUser(userId);
      toast.success('User deactivated successfully');
      loadDashboardData();
    } catch (error) {
      toast.error(error.response?.data || 'Failed to deactivate user');
    }
  };

  const handleActivateUser = async (userId) => {
    try {
      await adminAPI.activateUser(userId);
      toast.success('User activated successfully');
      loadDashboardData();
    } catch (error) {
      toast.error(error.response?.data || 'Failed to activate user');
    }
  };

  const filteredUsers = users.filter(u => {
    if (!userSearch) return true;
    const searchLower = userSearch.toLowerCase();
    return (
      (u.firstName || '').toLowerCase().includes(searchLower) ||
      (u.lastName || '').toLowerCase().includes(searchLower) ||
      (u.email || '').toLowerCase().includes(searchLower) ||
      (u.username || '').toLowerCase().includes(searchLower)
    );
  });

  if (loading) {
    return (
      <div className="min-h-screen bg-gray-50">
        <Header />
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="text-center py-12">
            <p className="text-gray-600">Loading...</p>
          </div>
        </div>
        <Footer />
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50">
      <Header />

      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div className="mb-8">
          <h1 className="text-3xl text-gray-900 mb-2">Admin Dashboard</h1>
          <p className="text-gray-600">Welcome back, {user?.firstName || 'Admin'}!</p>
        </div>

        {/* Stats */}
        <div className="grid md:grid-cols-4 gap-6 mb-8">
          <Card className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 mb-1">Total Users</p>
                <p className="text-3xl text-blue-600">{analytics?.totalUsers || 0}</p>
              </div>
              <Users className="w-12 h-12 text-blue-600" />
            </div>
          </Card>

          <Card className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 mb-1">Total Doctors</p>
                <p className="text-3xl text-green-600">{analytics?.totalDoctors || 0}</p>
              </div>
              <UserCheck className="w-12 h-12 text-green-600" />
            </div>
          </Card>

          <Card className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 mb-1">Total Appointments</p>
                <p className="text-3xl text-purple-600">{analytics?.totalAppointments || 0}</p>
              </div>
              <Calendar className="w-12 h-12 text-purple-600" />
            </div>
          </Card>

          <Card className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 mb-1">Active Clinics</p>
                <p className="text-3xl text-orange-600">{analytics?.activeClinics || 0}</p>
              </div>
              <Building2 className="w-12 h-12 text-orange-600" />
            </div>
          </Card>
        </div>

        {/* Tabs */}
        <Tabs defaultValue="overview">
          <TabsList className="grid w-full grid-cols-4">
            <TabsTrigger value="overview">Overview</TabsTrigger>
            <TabsTrigger value="pending">Pending Verifications</TabsTrigger>
            <TabsTrigger value="users">User Management</TabsTrigger>
            <TabsTrigger value="analytics">Analytics & Reports</TabsTrigger>
          </TabsList>

          <TabsContent value="overview" className="mt-6">
            <div className="grid md:grid-cols-2 gap-6">
              <Card>
                <CardHeader>
                  <CardTitle className="flex items-center gap-2">
                    <AlertCircle className="w-5 h-5 text-orange-600" />
                    Pending Actions
                  </CardTitle>
                </CardHeader>
                <CardContent>
                  <div className="space-y-4">
                    <div className="flex items-center justify-between p-3 bg-orange-50 rounded-lg">
                      <div>
                        <p className="font-medium">Pending Doctors</p>
                        <p className="text-sm text-gray-600">{pendingDoctors.length} doctors awaiting verification</p>
                      </div>
                      <Badge className="bg-orange-500">{pendingDoctors.length}</Badge>
                    </div>
                    <div className="flex items-center justify-between p-3 bg-orange-50 rounded-lg">
                      <div>
                        <p className="font-medium">Pending Clinics</p>
                        <p className="text-sm text-gray-600">{pendingClinics.length} clinics awaiting verification</p>
                      </div>
                      <Badge className="bg-orange-500">{pendingClinics.length}</Badge>
                    </div>
                  </div>
                </CardContent>
              </Card>

              <Card>
                <CardHeader>
                  <CardTitle className="flex items-center gap-2">
                    <TrendingUp className="w-5 h-5 text-blue-600" />
                    Quick Stats
                  </CardTitle>
                </CardHeader>
                <CardContent>
                  <div className="space-y-3">
                    <div className="flex justify-between items-center">
                      <span className="text-gray-600">Total Users</span>
                      <span className="text-2xl font-bold text-blue-600">{analytics?.totalUsers || 0}</span>
                    </div>
                    <div className="flex justify-between items-center">
                      <span className="text-gray-600">Active Doctors</span>
                      <span className="text-2xl font-bold text-green-600">{analytics?.totalDoctors || 0}</span>
                    </div>
                    <div className="flex justify-between items-center">
                      <span className="text-gray-600">Total Appointments</span>
                      <span className="text-2xl font-bold text-purple-600">{analytics?.totalAppointments || 0}</span>
                    </div>
                    <div className="flex justify-between items-center">
                      <span className="text-gray-600">Active Clinics</span>
                      <span className="text-2xl font-bold text-orange-600">{analytics?.activeClinics || 0}</span>
                    </div>
                  </div>
                </CardContent>
              </Card>
            </div>
          </TabsContent>

          <TabsContent value="pending" className="mt-6">
            <div className="space-y-6">
              <div>
                <h3 className="text-xl text-gray-900 mb-4">Pending Doctors ({pendingDoctors.length})</h3>
                {pendingDoctors.length > 0 ? (
                  <div className="space-y-4">
                    {pendingDoctors.map((doctor) => (
                      <Card key={doctor.id} className="p-6">
                        <div className="flex items-center justify-between">
                          <div>
                            <h4 className="text-lg text-gray-900 mb-2">
                              Dr. {doctor.firstName} {doctor.lastName}
                            </h4>
                            <p className="text-gray-600 mb-1">Specialty: {doctor.specialty}</p>
                            <p className="text-gray-600 mb-1">License: {doctor.licenseNumber}</p>
                            <p className="text-sm text-gray-500">Email: {doctor.email}</p>
                          </div>
                          <Button onClick={() => handleVerifyDoctor(doctor.id)}>
                            Verify Doctor
                          </Button>
                        </div>
                      </Card>
                    ))}
                  </div>
                ) : (
                  <Card className="p-12 text-center">
                    <p className="text-gray-600">No pending doctor verifications</p>
                  </Card>
                )}
              </div>

              <div>
                <h3 className="text-xl text-gray-900 mb-4">Pending Clinics ({pendingClinics.length})</h3>
                {pendingClinics.length > 0 ? (
                  <div className="space-y-4">
                    {pendingClinics.map((clinic) => (
                      <Card key={clinic.id} className="p-6">
                        <div className="flex items-center justify-between">
                          <div>
                            <h4 className="text-lg text-gray-900 mb-2">{clinic.name}</h4>
                            <p className="text-gray-600 mb-1">Doctor: {clinic.doctorName}</p>
                            <p className="text-gray-600 mb-1">{clinic.address}, {clinic.city}</p>
                          </div>
                          <Button onClick={() => handleVerifyClinic(clinic.id)}>
                            Verify Clinic
                          </Button>
                        </div>
                      </Card>
                    ))}
                  </div>
                ) : (
                  <Card className="p-12 text-center">
                    <p className="text-gray-600">No pending clinic verifications</p>
                  </Card>
                )}
              </div>
            </div>
          </TabsContent>

          <TabsContent value="users" className="mt-6">
            <div className="mb-6 space-y-4">
              <div className="flex flex-col md:flex-row gap-4">
                <div className="flex-1 relative">
                  <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 text-gray-400 w-4 h-4" />
                  <Input
                    placeholder="Search users by name, email, or username..."
                    value={userSearch}
                    onChange={(e) => setUserSearch(e.target.value)}
                    className="pl-10"
                  />
                </div>
                <Select value={userFilter} onValueChange={(value) => {
                  setUserFilter(value);
                  setCurrentPage(1);
                }}>
                  <SelectTrigger className="w-[180px]">
                    <Filter className="w-4 h-4 mr-2" />
                    <SelectValue placeholder="Filter by role" />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="all">All Roles</SelectItem>
                    <SelectItem value="Patient">Patients</SelectItem>
                    <SelectItem value="Doctor">Doctors</SelectItem>
                    <SelectItem value="Admin">Admins</SelectItem>
                  </SelectContent>
                </Select>
              </div>
              <div className="text-sm text-gray-600">
                Showing {filteredUsers.length} of {totalUsers} users
              </div>
            </div>

            <div className="space-y-4">
              {filteredUsers.length > 0 ? (
                filteredUsers.map((u) => (
                  <Card key={u.id} className="p-6">
                    <div className="flex items-center justify-between">
                      <div className="flex-1">
                        <div className="flex items-center gap-3 mb-2">
                          <h4 className="text-lg text-gray-900">
                            {u.firstName || ''} {u.lastName || ''} {u.firstName || u.lastName ? '' : u.username}
                          </h4>
                          <Badge variant="outline">{u.role}</Badge>
                        </div>
                        <div className="grid md:grid-cols-2 gap-2 text-sm">
                          <p className="text-gray-600">
                            <span className="font-medium">Email:</span> {u.email}
                          </p>
                          <p className="text-gray-600">
                            <span className="font-medium">Username:</span> {u.username}
                          </p>
                          <p className="text-gray-600">
                            <span className="font-medium">Created:</span> {new Date(u.createdAt).toLocaleDateString()}
                          </p>
                          <p className="text-gray-600">
                            <span className="font-medium">Status:</span>
                            <Badge className={`ml-2 ${u.isActive ? 'bg-green-500' : 'bg-red-500'}`}>
                              {u.isActive ? 'Active' : 'Inactive'}
                            </Badge>
                          </p>
                        </div>
                      </div>
                      <div className="flex flex-col gap-2 ml-4">
                        {u.isActive ? (
                          <Button 
                            size="sm" 
                            variant="outline" 
                            onClick={() => handleDeactivateUser(u.id)}
                            className="gap-2"
                          >
                            <Ban className="w-4 h-4" />
                            Deactivate
                          </Button>
                        ) : (
                          <Button 
                            size="sm" 
                            variant="outline" 
                            onClick={() => handleActivateUser(u.id)}
                            className="gap-2"
                          >
                            <CheckCircle2 className="w-4 h-4" />
                            Activate
                          </Button>
                        )}
                        <Button 
                          size="sm" 
                          variant="ghost"
                          onClick={() => {
                            adminAPI.getUser(u.id).then((userData) => {
                              // Could open a detail modal here
                              toast.info(`User ID: ${userData.id}, Role: ${userData.role}`);
                            });
                          }}
                          className="gap-2"
                        >
                          <Eye className="w-4 h-4" />
                          View Details
                        </Button>
                      </div>
                    </div>
                  </Card>
                ))
              ) : (
                <Card className="p-12 text-center">
                  <p className="text-gray-600">No users found</p>
                </Card>
              )}
            </div>

            {totalUsers > 20 && (
              <div className="flex justify-center gap-2 mt-6">
                <Button 
                  variant="outline" 
                  onClick={() => setCurrentPage(p => Math.max(1, p - 1))}
                  disabled={currentPage === 1}
                >
                  Previous
                </Button>
                <span className="flex items-center px-4 text-sm text-gray-600">
                  Page {currentPage} of {Math.ceil(totalUsers / 20)}
                </span>
                <Button 
                  variant="outline" 
                  onClick={() => setCurrentPage(p => p + 1)}
                  disabled={currentPage >= Math.ceil(totalUsers / 20)}
                >
                  Next
                </Button>
              </div>
            )}
          </TabsContent>

          <TabsContent value="analytics" className="mt-6">
            <div className="grid md:grid-cols-2 gap-6">
              <Card>
                <CardHeader>
                  <CardTitle>System Overview</CardTitle>
                </CardHeader>
                <CardContent>
                  <div className="space-y-4">
                    <div className="flex justify-between items-center p-3 bg-blue-50 rounded-lg">
                      <span className="text-gray-700">Total Users</span>
                      <span className="text-2xl font-bold text-blue-600">{analytics?.totalUsers || 0}</span>
                    </div>
                    <div className="flex justify-between items-center p-3 bg-green-50 rounded-lg">
                      <span className="text-gray-700">Total Patients</span>
                      <span className="text-2xl font-bold text-green-600">{analytics?.totalPatients || 0}</span>
                    </div>
                    <div className="flex justify-between items-center p-3 bg-purple-50 rounded-lg">
                      <span className="text-gray-700">Total Doctors</span>
                      <span className="text-2xl font-bold text-purple-600">{analytics?.totalDoctors || 0}</span>
                    </div>
                    <div className="flex justify-between items-center p-3 bg-orange-50 rounded-lg">
                      <span className="text-gray-700">Total Appointments</span>
                      <span className="text-2xl font-bold text-orange-600">{analytics?.totalAppointments || 0}</span>
                    </div>
                    <div className="flex justify-between items-center p-3 bg-teal-50 rounded-lg">
                      <span className="text-gray-700">Active Clinics</span>
                      <span className="text-2xl font-bold text-teal-600">{analytics?.activeClinics || 0}</span>
                    </div>
                  </div>
                </CardContent>
              </Card>

              <Card>
                <CardHeader>
                  <CardTitle>Popular Specialties</CardTitle>
                </CardHeader>
                <CardContent>
                  {analytics?.popularSpecialties && analytics.popularSpecialties.length > 0 ? (
                    <div className="space-y-3">
                      {analytics.popularSpecialties.map((spec, index) => (
                        <div key={index} className="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
                          <span className="text-gray-700 font-medium">{spec.specialty}</span>
                          <Badge className="bg-blue-500">{spec.count} doctors</Badge>
                        </div>
                      ))}
                    </div>
                  ) : (
                    <p className="text-gray-600 text-center py-8">No data available</p>
                  )}
                </CardContent>
              </Card>

              
            </div>
          </TabsContent>
        </Tabs>
      </div>

      <Footer />
    </div>
  );
}
