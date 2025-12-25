# CareConnect Frontend

React frontend application for the CareConnect healthcare booking platform.

## Setup

1. Install dependencies:
```bash
npm install
```

2. Create `.env` file in the root directory:
```
VITE_API_BASE_URL=http://localhost:5018
VITE_SIGNALR_URL=http://localhost:5018/hubs/chat
```

3. Start development server:
```bash
npm run dev
```

## Project Structure

```
Frontend/
├── src/
│   ├── app/
│   │   ├── components/
│   │   │   └── ui/          # UI components (partially converted from TypeScript)
│   │   └── pages/           # Page components
│   ├── contexts/
│   │   └── AuthContext.jsx  # JWT-based authentication
│   ├── lib/
│   │   ├── api/             # API service layer
│   │   │   ├── auth.js
│   │   │   ├── patient.js
│   │   │   ├── doctor.js
│   │   │   ├── admin.js
│   │   │   └── chat.js
│   │   ├── signalR.js        # SignalR client for real-time chat
│   │   └── types.js          # Type definitions and constants
│   ├── styles/               # CSS files
│   ├── App.jsx               # Main app with routing
│   └── main.jsx              # Entry point
├── package.json
└── vite.config.js
```

## Implementation Status

### ✅ Completed
- Package.json with all dependencies
- Vite configuration with Tailwind CSS
- API service layer (auth, patient, doctor, admin, chat)
- SignalR client for real-time chat
- AuthContext with JWT authentication
- Basic routing structure
- Core UI components (button, input, card, label, sonner)
- Styles (Tailwind, theme, fonts)
- Basic page structure

### 🚧 In Progress
- Converting remaining UI components from TypeScript to JavaScript
- Updating pages to use real API calls instead of mock data

### 📋 Remaining Tasks
1. Copy and convert remaining UI components from `Healthcare Booking Website Design/src/app/components/ui/` (about 40+ components)
2. Copy and convert main components (Header, Footer, HeroSection, etc.)
3. Update all pages to integrate with backend APIs
4. Add error handling and loading states
5. Implement file upload functionality
6. Complete SignalR chat integration in ChatPage
7. Add form validation

## Backend Integration

The frontend is configured to connect to the backend API running on `http://localhost:5018`.

### Authentication Flow
1. User logs in via `/api/auth/login`
2. JWT token is stored in localStorage
3. Token is automatically included in all API requests via axios interceptors
4. SignalR connection is established for real-time features

### API Endpoints Used
- `/api/auth/*` - Authentication
- `/api/patient/*` - Patient operations
- `/api/doctor/*` - Doctor operations
- `/api/admin/*` - Admin operations
- `/api/chat/*` - Chat operations
- `/hubs/chat` - SignalR hub for real-time chat

## Notes

- All TypeScript files from Healthcare Booking Website Design need to be converted to JavaScript
- Many UI components still need to be copied and converted
- Pages are currently placeholders and need to be fully implemented with API integration
- The project uses React Router v7 for routing
- Tailwind CSS v4 is used for styling
- Radix UI components are used for accessible UI primitives
