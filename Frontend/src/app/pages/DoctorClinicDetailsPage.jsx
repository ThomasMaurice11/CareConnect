import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ArrowLeft, MapPin, Phone, Mail, Clock, Edit, Plus, Trash2, Save, X } from 'lucide-react';
import { Header } from '../components/Header';
import { Footer } from '../components/Footer';
import { Card } from '../components/ui/card';
import { Badge } from '../components/ui/badge';
import { Button } from '../components/ui/button';
import { Input } from '../components/ui/input';
import { Label } from '../components/ui/label';
import { Textarea } from '../components/ui/textarea';
import { Dialog, DialogContent, DialogHeader, DialogTitle } from '../components/ui/dialog';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '../components/ui/select';
import { useAuth } from '../../contexts/AuthContext';
import * as doctorAPI from '../../lib/api/doctor';
import { toast } from 'sonner';


export default function DoctorClinicDetailsPage() {
  const { clinicId } = useParams();
  const navigate = useNavigate();
  const { user } = useAuth();
  const [clinic, setClinic] = useState(null);
  const [slots, setSlots] = useState([]);
  const [loading, setLoading] = useState(true);
  const [editingClinic, setEditingClinic] = useState(false);
  const [slotDialogOpen, setSlotDialogOpen] = useState(false);
  const [editingSlot, setEditingSlot] = useState(null);

  const [clinicForm, setClinicForm] = useState({
    name: '',
    address: '',
    city: '',
    country: '',
    phoneNumber: '',
    email: '',
    locationEmbedCode: '',
  });

  const [slotForm, setSlotForm] = useState({
    startTime: '',
    endTime: '',
  });

  useEffect(() => {
    if (clinicId && user) {
      loadClinicData();
    }
  }, [clinicId, user]);

  const loadClinicData = async () => {
    try {
      setLoading(true);
      const [clinicData, slotsData] = await Promise.all([
        doctorAPI.getClinic(parseInt(clinicId)),
        doctorAPI.getSlots(parseInt(clinicId))
      ]);
      setClinic(clinicData);
      setSlots(slotsData || []);
      setClinicForm({
        name: clinicData.name || '',
        address: clinicData.address || '',
        city: clinicData.city || '',
        country: clinicData.country || '',
        phoneNumber: clinicData.phoneNumber || '',
        email: clinicData.email || '',
        locationEmbedCode: clinicData.locationEmbedCode || '',
      });
    } catch (error) {
      console.error('Error loading clinic:', error);
      toast.error('Failed to load clinic information');
      navigate('/dashboard/doctor');
    } finally {
      setLoading(false);
    }
  };

  const handleSaveClinic = async () => {
    try {
      await doctorAPI.updateClinic(parseInt(clinicId), clinicForm);
      toast.success('Clinic updated successfully');
      setEditingClinic(false);
      loadClinicData();
    } catch (error) {
      console.error('Error updating clinic:', error);
      toast.error(error.response?.data?.message || 'Failed to update clinic');
    }
  };

  const handleOpenSlotDialog = (slot = null) => {
    if (slot) {
      setEditingSlot(slot);
      // Convert "HH:mm:ss" to "HH:mm" for time input
      const formatTimeForInput = (time) => {
        if (!time) return '';
        return time.length >= 5 ? time.substring(0, 5) : time;
      };
      setSlotForm({
        startTime: formatTimeForInput(slot.startTime),
        endTime: formatTimeForInput(slot.endTime),
      });
    } else {
      setEditingSlot(null);
      setSlotForm({
        startTime: '',
        endTime: '',
      });
    }
    setSlotDialogOpen(true);
  };

  const handleSaveSlot = async () => {
    try {
      if (!slotForm.startTime || !slotForm.endTime) {
        toast.error('Please provide both start and end time');
        return;
      }

      // Convert "HH:mm" to "HH:mm:ss" format for API
      const formatTimeForAPI = (time) => {
        return time.length === 5 ? `${time}:00` : time;
      };

      const slotData = {
        startTime: formatTimeForAPI(slotForm.startTime),
        endTime: formatTimeForAPI(slotForm.endTime),
      };

      if (editingSlot) {
        await doctorAPI.updateSlot(
          parseInt(clinicId),
          editingSlot.slotId,
          slotData
        );
        toast.success('Slot updated successfully');
      } else {
        await doctorAPI.addSlot(parseInt(clinicId), slotData);
        toast.success('Slot added successfully');
      }
      setSlotDialogOpen(false);
      loadClinicData();
    } catch (error) {
      console.error('Error saving slot:', error);
      toast.error(error.response?.data?.message || 'Failed to save slot');
    }
  };

  const handleDeleteSlot = async (slotId) => {
    if (!confirm('Are you sure you want to delete this slot? This cannot be undone if it has appointments.')) return;
    try {
      await doctorAPI.deleteSlot(parseInt(clinicId), slotId);
      toast.success('Slot deleted successfully');
      loadClinicData();
    } catch (error) {
      console.error('Error deleting slot:', error);
      toast.error(error.response?.data?.message || 'Failed to delete slot');
    }
  };

  const handleToggleSlot = async (slot) => {
    try {
      await doctorAPI.updateSlot(parseInt(clinicId), slot.slotId, {
        disabled: !slot.disabled,
      });
      toast.success(`Slot ${slot.disabled ? 'enabled' : 'disabled'} successfully`);
      loadClinicData();
    } catch (error) {
      console.error('Error toggling slot:', error);
      toast.error(error.response?.data?.message || 'Failed to update slot');
    }
  };

  if (loading) {
    return (
      <div className="min-h-screen bg-gray-50">
        <Header />
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="text-center py-12">
            <p className="text-gray-600">Loading clinic details...</p>
          </div>
        </div>
        <Footer />
      </div>
    );
  }

  if (!clinic) {
    return (
      <div className="min-h-screen bg-gray-50">
        <Header />
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <Card className="p-12 text-center">
            <p className="text-gray-600 mb-4">Clinic not found</p>
            <Button onClick={() => navigate('/dashboard/doctor')}>
              Back to Dashboard
            </Button>
          </Card>
        </div>
        <Footer />
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50">
      <Header />

      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Header */}
        <div className="mb-6">
          <Button
            variant="ghost"
            onClick={() => navigate('/dashboard/doctor')}
            className="mb-4"
          >
            <ArrowLeft className="w-4 h-4 mr-2" />
            Back to Dashboard
          </Button>
          <div className="flex items-center justify-between">
            <div>
              <h1 className="text-3xl text-gray-900 mb-2">{clinic.name}</h1>
              <div className="flex items-center gap-4">
                {clinic.isVerified && (
                  <Badge className="bg-green-500">Verified</Badge>
                )}
                <Badge variant="outline">{clinic.isVerified ? 'Active' : 'Pending Verification'}</Badge>
              </div>
            </div>
            {!editingClinic && (
              <Button 
                onClick={() => setEditingClinic(true)}
                className="gap-2"
                size="lg"
              >
                <Edit className="w-5 h-5" />
                Edit Clinic Information
              </Button>
            )}
          </div>
        </div>

        {/* Clinic Information */}
        <Card className="p-6 mb-6">
          <h2 className="text-xl text-gray-900 mb-4">Clinic Information</h2>
          
          {editingClinic ? (
            <div className="space-y-4">
              <div>
                <Label htmlFor="clinic-name">Clinic Name *</Label>
                <Input
                  id="clinic-name"
                  value={clinicForm.name}
                  onChange={(e) => setClinicForm({ ...clinicForm, name: e.target.value })}
                  required
                />
              </div>
              <div>
                <Label htmlFor="clinic-address">Address *</Label>
                <Input
                  id="clinic-address"
                  value={clinicForm.address}
                  onChange={(e) => setClinicForm({ ...clinicForm, address: e.target.value })}
                  required
                />
              </div>
              <div className="grid md:grid-cols-2 gap-4">
                <div>
                  <Label htmlFor="clinic-city">City *</Label>
                  <Input
                    id="clinic-city"
                    value={clinicForm.city}
                    onChange={(e) => setClinicForm({ ...clinicForm, city: e.target.value })}
                    required
                  />
                </div>
                <div>
                  <Label htmlFor="clinic-country">Country *</Label>
                  <Input
                    id="clinic-country"
                    value={clinicForm.country}
                    onChange={(e) => setClinicForm({ ...clinicForm, country: e.target.value })}
                    required
                  />
                </div>
              </div>
              <div className="grid md:grid-cols-2 gap-4">
                <div>
                  <Label htmlFor="clinic-phone">Phone Number</Label>
                  <Input
                    id="clinic-phone"
                    value={clinicForm.phoneNumber}
                    onChange={(e) => setClinicForm({ ...clinicForm, phoneNumber: e.target.value })}
                  />
                </div>
                <div>
                  <Label htmlFor="clinic-email">Email</Label>
                  <Input
                    id="clinic-email"
                    type="email"
                    value={clinicForm.email}
                    onChange={(e) => setClinicForm({ ...clinicForm, email: e.target.value })}
                  />
                </div>
              </div>
              <div>
                <Label htmlFor="clinic-location">Location Embed Code (Optional)</Label>
                <Textarea
                  id="clinic-location"
                  value={clinicForm.locationEmbedCode}
                  onChange={(e) => setClinicForm({ ...clinicForm, locationEmbedCode: e.target.value })}
                  rows={3}
                  placeholder="Paste Google Maps embed code here"
                />
              </div>
              <div className="flex gap-3 pt-4 border-t">
                <Button 
                  onClick={handleSaveClinic}
                  size="lg"
                  className="gap-2"
                >
                  <Save className="w-5 h-5" />
                  Save Changes
                </Button>
                <Button 
                  variant="outline" 
                  size="lg"
                  onClick={() => {
                    setEditingClinic(false);
                    // Reset form to original values
                    setClinicForm({
                      name: clinic.name || '',
                      address: clinic.address || '',
                      city: clinic.city || '',
                      country: clinic.country || '',
                      phoneNumber: clinic.phoneNumber || '',
                      email: clinic.email || '',
                      locationEmbedCode: clinic.locationEmbedCode || '',
                    });
                  }}
                  className="gap-2"
                >
                  <X className="w-5 h-5" />
                  Cancel
                </Button>
              </div>
            </div>
          ) : (
            <div className="space-y-4">
              <div className="grid md:grid-cols-2 gap-6">
                <div className="space-y-3">
                  <div className="flex items-center gap-3">
                    <MapPin className="w-5 h-5 text-gray-600" />
                    <div>
                      <p className="text-gray-900 font-medium">{clinic.address}</p>
                      <p className="text-gray-600">{clinic.city}, {clinic.country}</p>
                    </div>
                  </div>
                  {clinic.phoneNumber && (
                    <div className="flex items-center gap-3">
                      <Phone className="w-5 h-5 text-gray-600" />
                      <span className="text-gray-900">{clinic.phoneNumber}</span>
                    </div>
                  )}
                  {clinic.email && (
                    <div className="flex items-center gap-3">
                      <Mail className="w-5 h-5 text-gray-600" />
                      <span className="text-gray-900">{clinic.email}</span>
                    </div>
                  )}
                </div>
              </div>
              {clinic.locationEmbedCode && (
                <div className="mt-4">
                  <h3 className="text-lg text-gray-900 mb-2">Location Map</h3>
                  <div className="w-full rounded-lg overflow-hidden border">
                    <div
                      dangerouslySetInnerHTML={{ __html: clinic.locationEmbedCode }}
                      className="w-full [&>iframe]:w-full [&>iframe]:max-w-full [&>iframe]:h-64 [&>iframe]:border-0 [&>iframe]:block"
                      style={{ maxWidth: '100%' }}
                    />
                  </div>
                </div>
              )}
            </div>
          )}
        </Card>

        {/* Time Slots */}
        <Card className="p-6">
          <div className="flex items-center justify-between mb-4">
            <h2 className="text-xl text-gray-900">Time Slots</h2>
            <Button onClick={() => handleOpenSlotDialog()}>
              <Plus className="w-4 h-4 mr-2" />
              Add Slot
            </Button>
          </div>

          {slots.length > 0 ? (
            <div className="space-y-3">
              {slots.map((slot) => (
                <div
                  key={slot.slotId}
                  className={`flex items-center justify-between p-4 border rounded-lg hover:bg-gray-50 ${
                    slot.disabled ? 'opacity-50 bg-gray-100' : ''
                  }`}
                >
                  <div className="flex items-center gap-4">
                    <div className="flex items-center gap-2 text-gray-700">
                      <Clock className="w-4 h-4" />
                      <span className="font-medium">
                        {slot.startTime.substring(0, 5)} - {slot.endTime.substring(0, 5)}
                      </span>
                      {slot.disabled && (
                        <Badge variant="outline" className="ml-2 text-red-600">
                          Disabled
                        </Badge>
                      )}
                    </div>
                  </div>
                  <div className="flex gap-2">
                    <Button
                      variant="outline"
                      size="sm"
                      onClick={() => handleToggleSlot(slot)}
                    >
                      {slot.disabled ? 'Enable' : 'Disable'}
                    </Button>
                    <Button
                      variant="outline"
                      size="sm"
                      onClick={() => handleOpenSlotDialog(slot)}
                    >
                      <Edit className="w-4 h-4" />
                    </Button>
                    <Button
                      variant="outline"
                      size="sm"
                      onClick={() => handleDeleteSlot(slot.slotId)}
                      disabled={slot.disabled}
                    >
                      <Trash2 className="w-4 h-4 text-red-600" />
                    </Button>
                  </div>
                </div>
              ))}
            </div>
          ) : (
            <div className="text-center py-8 text-gray-600">
              <p>No time slots set. Add slots to allow patients to book appointments.</p>
              <Button
                variant="outline"
                className="mt-4"
                onClick={() => handleOpenSlotDialog()}
              >
                <Plus className="w-4 h-4 mr-2" />
                Add First Slot
              </Button>
            </div>
          )}
        </Card>
      </div>

      {/* Slot Dialog */}
      <Dialog open={slotDialogOpen} onOpenChange={setSlotDialogOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>
              {editingSlot ? 'Edit Time Slot' : 'Add Time Slot'}
            </DialogTitle>
          </DialogHeader>
          <div className="space-y-4">
            <p className="text-sm text-gray-600">
              Add a time slot that patients can book for any day. For example, "09:00 - 09:30" can be booked on any date.
            </p>
            <div className="grid md:grid-cols-2 gap-4">
              <div>
                <Label htmlFor="start-time">Start Time *</Label>
                <Input
                  id="start-time"
                  type="time"
                  value={slotForm.startTime}
                  onChange={(e) => setSlotForm({ ...slotForm, startTime: e.target.value })}
                  required
                />
              </div>
              <div>
                <Label htmlFor="end-time">End Time *</Label>
                <Input
                  id="end-time"
                  type="time"
                  value={slotForm.endTime}
                  onChange={(e) => setSlotForm({ ...slotForm, endTime: e.target.value })}
                  required
                />
              </div>
            </div>
            <div className="flex gap-2 justify-end">
              <Button variant="outline" onClick={() => setSlotDialogOpen(false)}>
                Cancel
              </Button>
              <Button onClick={handleSaveSlot}>
                <Save className="w-4 h-4 mr-2" />
                {editingSlot ? 'Update' : 'Add'} Slot
              </Button>
            </div>
          </div>
        </DialogContent>
      </Dialog>

      <Footer />
    </div>
  );
}

