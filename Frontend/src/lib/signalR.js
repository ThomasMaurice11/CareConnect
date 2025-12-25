import * as signalR from '@microsoft/signalr';
import { jwtDecode } from 'jwt-decode';

const SIGNALR_URL = import.meta.env.VITE_SIGNALR_URL || 'http://localhost:5018/hubs/chat';

class SignalRService {
  constructor() {
    this.connection = null;
    this.isConnected = false;
    this.reconnectAttempts = 0;
    this.maxReconnectAttempts = 5;
  }

  /**
   * Start SignalR connection
   * @param {Function} onMessageReceived - Callback for receiving messages
   * @param {Function} onError - Callback for errors
   */
  async start(onMessageReceived, onError) {
    if (this.connection && this.isConnected) {
      return;
    }

    const token = localStorage.getItem('token');
    if (!token) {
      console.error('No token found for SignalR connection');
      return;
    }

    try {
      // Decode token to get user ID
      const decoded = jwtDecode(token);
      const userId = decoded.UserId || decoded.nameid;

      this.connection = new signalR.HubConnectionBuilder()
        .withUrl(SIGNALR_URL, {
          accessTokenFactory: () => token,
        })
        .withAutomaticReconnect({
          nextRetryDelayInMilliseconds: (retryContext) => {
            if (retryContext.previousRetryCount < this.maxReconnectAttempts) {
              return Math.min(1000 * Math.pow(2, retryContext.previousRetryCount), 30000);
            }
            return null;
          },
        })
        .build();

      // Handle connection events
      this.connection.onclose((error) => {
        this.isConnected = false;
        if (error) {
          console.error('SignalR connection closed with error:', error);
          if (onError) onError(error);
        }
      });

      this.connection.onreconnecting((error) => {
        this.isConnected = false;
        console.log('SignalR reconnecting...', error);
      });

      this.connection.onreconnected((connectionId) => {
        this.isConnected = true;
        this.reconnectAttempts = 0;
        console.log('SignalR reconnected:', connectionId);
      });

      // Handle incoming messages
      this.connection.on('ReceiveMessage', (senderId, message, timestamp) => {
        if (onMessageReceived) {
          onMessageReceived({
            senderId: parseInt(senderId),
            message,
            sentAt: timestamp,
            isRead: false,
          });
        }
      });

      this.connection.on('MessageSent', (receiverId, message, timestamp) => {
        // Message sent confirmation
        console.log('Message sent to', receiverId);
      });

      this.connection.on('Error', (error) => {
        console.error('SignalR error:', error);
        if (onError) onError(error);
      });

      // Start connection
      await this.connection.start();
      this.isConnected = true;
      this.reconnectAttempts = 0;

      // Join user's group
      await this.connection.invoke('JoinChat', userId.toString());

      console.log('SignalR connected successfully');
    } catch (error) {
      console.error('Error starting SignalR connection:', error);
      this.isConnected = false;
      if (onError) onError(error);
    }
  }

  /**
   * Send message via SignalR
   * @param {number} receiverId
   * @param {string} message
   */
  async sendMessage(receiverId, message) {
    if (!this.connection || !this.isConnected) {
      throw new Error('SignalR connection not established');
    }

    try {
      await this.connection.invoke('SendMessage', receiverId.toString(), message);
    } catch (error) {
      console.error('Error sending message via SignalR:', error);
      throw error;
    }
  }

  /**
   * Stop SignalR connection
   */
  async stop() {
    if (this.connection) {
      try {
        await this.connection.stop();
        this.isConnected = false;
        console.log('SignalR connection stopped');
      } catch (error) {
        console.error('Error stopping SignalR connection:', error);
      }
    }
  }

  /**
   * Check if connected
   */
  getConnectionState() {
    return this.isConnected && this.connection?.state === signalR.HubConnectionState.Connected;
  }
}

// Export singleton instance
export const signalRService = new SignalRService();
export default signalRService;

