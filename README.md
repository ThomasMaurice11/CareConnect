# CareConnect - Healthcare Booking Platform

A full-stack healthcare booking platform built with React and .NET, featuring patient-doctor appointment management, real-time chat, and comprehensive clinic management.

## 🚀 Features

- **Patient Management**: Register, book appointments, view medical history
- **Doctor Dashboard**: Manage availability, appointments, and patient records
- **Admin Panel**: Comprehensive system administration
- **Real-time Chat**: SignalR-powered messaging between patients and doctors
- **Clinic Management**: Search and manage clinics with operating hours
- **Appointment Booking**: Easy slot-based appointment scheduling
- **Reviews & Ratings**: Patient feedback system

## 🛠️ Tech Stack

### Frontend
- React 18
- Vite
- Tailwind CSS
- Radix UI Components
- Axios for API calls
- SignalR for real-time communication

### Backend
- .NET 9.0
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- SignalR Hubs

## 📋 Prerequisites

- Docker Desktop (for Docker setup)
- OR
  - .NET 9.0 SDK
  - Node.js 20+
  - SQL Server

## 🐳 Quick Start with Docker

The easiest way to run the entire application:

```bash
docker compose up
```

This will start:
- **Frontend**: http://localhost:5173
- **Backend API**: http://localhost:5018
- **Swagger UI**: http://localhost:5018/swagger
- **SQL Server**: localhost:1433

See [DOCKER_README.md](./DOCKER_README.md) for detailed Docker instructions.

## 💻 Manual Setup

### Backend Setup

1. Navigate to the backend directory:
   ```bash
   cd Backend/CareConnect/CareConnect
   ```

2. Update `appsettings.json` with your database connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=CareConnectDB;..."
     }
   }
   ```

3. Run migrations:
   ```bash
   dotnet ef database update
   ```

4. Run the backend:
   ```bash
   dotnet run
   ```

The API will be available at `http://localhost:5018`

### Frontend Setup

1. Navigate to the frontend directory:
   ```bash
   cd Frontend
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Create a `.env` file:
   ```env
   VITE_API_BASE_URL=http://localhost:5018
   VITE_SIGNALR_URL=http://localhost:5018/hubs/chat
   ```

4. Run the development server:
   ```bash
   npm run dev
   ```

The frontend will be available at `http://localhost:5173`

## 📁 Project Structure

```
.
├── Backend/
│   └── CareConnect/
│       └── CareConnect/
│           ├── Controllers/     # API Controllers
│           ├── Data/            # DbContext
│           ├── DTOs/            # Data Transfer Objects
│           ├── Hubs/            # SignalR Hubs
│           ├── Models/          # Entity Models
│           └── Migrations/      # Database Migrations
├── Frontend/
│   └── src/
│       ├── app/
│       │   ├── components/      # React Components
│       │   └── pages/           # Page Components
│       ├── contexts/            # React Contexts
│       └── lib/                 # Utilities & API
└── docker-compose.yml           # Docker orchestration
```

## 🔐 Authentication

The application uses JWT-based authentication. Users can register as:
- **Patient**: Book appointments, view medical history
- **Doctor**: Manage availability, view appointments
- **Admin**: Full system access

## 📝 API Documentation

When running the backend, visit `http://localhost:5018/swagger` for interactive API documentation.

## 🧪 Testing

### Backend
```bash
cd Backend/CareConnect/CareConnect
dotnet test
```

### Frontend
```bash
cd Frontend
npm test
```

## 🚢 Deployment

### Docker Production Build

```bash
docker compose -f docker-compose.prod.yml up --build
```

### Manual Deployment

1. Build the frontend:
   ```bash
   cd Frontend
   npm run build
   ```

2. Publish the backend:
   ```bash
   cd Backend/CareConnect/CareConnect
   dotnet publish -c Release
   ```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License.

## 👥 Authors

- Your Name - Initial work

## 🙏 Acknowledgments

- Healthcare industry best practices
- Modern web development patterns

