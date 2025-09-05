# Tinker Genie - AI-Powered Leadership Mentoring Platform

A comprehensive AI-powered leadership mentoring platform that provides dynamic daily prompts, burning fires detection, and Chris Cooper-style guidance to help leaders grow and succeed.

## 🚀 Features

- **Dynamic AI Responses**: No hardcoded responses - all AI interactions are generated dynamically using OpenAI GPT-4
- **Chris Cooper Leadership Style**: Professional mentoring tone with contextual guidance
- **Daily Prompt Flow**: Structured daily prompts with 2-question follow-up limit
- **Burning Fires Detection**: Separate conversation handling for urgent issues
- **JWT Authentication**: Secure API access with proper authentication
- **Multi-Database Support**: PostgreSQL, Redis, and Weaviate integration
- **Progressive Web App (PWA)**: Frontend with offline capabilities
- **Zero Warnings Build**: Clean, production-ready code

## 🏗️ Architecture

- **Backend**: .NET 8 ASP.NET Core API
- **Frontend**: Progressive Web App (PWA) with vanilla JavaScript
- **Database**: PostgreSQL for persistent storage
- **Cache**: Redis for session management and caching
- **Vector Search**: Weaviate for semantic search and knowledge base
- **AI**: OpenAI GPT-4 for dynamic responses
- **Authentication**: JWT-based authentication

## 📁 Project Structure

```
├── Controllers/           # API Controllers
│   ├── AuthController.cs  # Authentication endpoints
│   ├── ChatController.cs  # Main chat functionality
│   └── ...
├── Services/             # Business logic services
│   ├── WeaviateService.cs # Vector database integration
│   ├── OpenAIService.cs  # AI response generation
│   └── ...
├── Models/               # Data models
├── Data/                 # Database context
├── pwa/                  # Frontend PWA files
│   ├── index.html        # Main application
│   ├── app.js           # Application logic
│   └── ...
├── Program.cs            # Application entry point
├── appsettings.json     # Configuration (placeholder values)
└── README.md            # This file
```

## 🛠️ Setup Instructions

### Prerequisites

- .NET 8 SDK
- PostgreSQL 12+
- Redis 6+
- Weaviate instance
- OpenAI API key

### 1. Clone the Repository

```bash
git clone https://github.com/VelarIQ/tinker-genie-open.git
cd tinker-genie-open
```

### 2. Configure Environment

Update `appsettings.json` with your actual values:

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=your-db-host;Port=5432;Database=tinker_genie;Username=your-user;Password=your-password;",
    "Redis": "your-redis-host:6379"
  },
  "OpenAI": {
    "ApiKey": "your-actual-openai-api-key"
  },
  "Weaviate": {
    "ApiKey": "your-actual-weaviate-api-key",
    "Url": "https://your-weaviate-instance.weaviate.cloud"
  },
  "Jwt": {
    "Key": "your-actual-jwt-secret-key-very-long-and-secure",
    "Issuer": "TinkerGenie",
    "Audience": "TinkerGenieUsers"
  }
}
```

### 3. Install Dependencies

```bash
dotnet restore
```

### 4. Build the Application

```bash
dotnet build --configuration Release
```

### 5. Run the Application

```bash
dotnet run --urls="http://localhost:5000"
```

### 6. Access the Application

- API: http://localhost:5000
- PWA: Open `pwa/index.html` in your browser

## 🔧 API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/logout` - User logout

### Chat
- `POST /api/chat` - Send message to AI
- `GET /api/chat/history/{userId}` - Get chat history
- `GET /api/chat/user-context/{userId}` - Get user context

### Daily Prompts
- `GET /api/genie/current-day` - Get current day's prompt
- `POST /api/genie/track` - Track user progress

## 🎯 Key Features Explained

### Dynamic AI Responses
The system uses OpenAI GPT-4 to generate all responses dynamically, ensuring no hardcoded content and providing personalized guidance.

### Chris Cooper Leadership Style
All AI responses are crafted in a professional, mentoring tone that provides contextual leadership guidance without being overly formal.

### Daily Prompt Flow
1. User receives a daily prompt
2. System waits for user response
3. AI asks up to 2 follow-up questions
4. Session completes with guidance

### Burning Fires Detection
The system detects urgent issues in user messages and routes them to a separate conversation flow for immediate attention.

## 🔒 Security

- JWT-based authentication
- No hardcoded secrets in codebase
- Environment-based configuration
- Secure API endpoints

## 📝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🤝 Support

For support and questions, please open an issue on GitHub.

## 🚀 Deployment

The application can be deployed to any .NET 8 compatible hosting environment. Ensure all environment variables are properly configured for production use.

---

**Note**: This is a clean, public version of the Tinker Genie platform with all sensitive data removed. Replace placeholder values in configuration files with your actual credentials before deployment.
