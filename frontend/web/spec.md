# ThirdNet Admin Panel - Project Specification

## 1. Project Overview

ThirdNet Admin Panel is a RuoYi-style management dashboard for the ThirdNet platform. It provides system administration capabilities including user management, role-based access control, menu configuration, department management, dictionary management, and operation logging.

## 2. Tech Stack

| Layer | Technology | Version |
|-------|-----------|---------|
| Framework | Vue | 3.5+ |
| Build Tool | Vite | 8+ |
| UI Library | Element Plus | 2+ |
| State Management | Pinia | 3+ |
| Language | TypeScript | 6+ |
| HTTP Client | Axios | 1+ |
| Router | Vue Router | 4+ |

### Development Dependencies

- `unplugin-auto-import` + `unplugin-vue-components` - Element Plus on-demand import
- `sass` - SCSS styling
- `vue-tsc` - TypeScript checking for Vue SFC

## 3. Feature Modules

### 3.1 Authentication
- Login / Logout with JWT Bearer token
- Token stored in localStorage with refresh token support
- 401 auto-redirect to login page

### 3.2 Dynamic Routing & Menu
- Routes generated dynamically from backend menu API
- Sidebar menu rendered from route configuration
- Support for directory / menu / button permission types

### 3.3 System Management
- **User Management** - CRUD for system users with role assignment
- **Role Management** - CRUD for roles with menu permission and data scope
- **Menu Management** - Tree-structured menu configuration
- **Department Management** - Tree-structured department organization
- **Dictionary Management** - Key-value pair configuration data
- **Operation Log** - Audit trail of user actions

### 3.4 Dashboard
- Overview statistics and quick access cards

## 4. API Architecture

### Strategy Factory Pattern

The API layer uses a strategy factory pattern to support both mock and real HTTP backends:

```
src/api/
  adapter.ts        - RequestAdapter interface
  adapter.web.ts    - Axios-based production adapter
  request.ts        - Unified request entry point
  types/
    common.ts       - Shared request/response types
    enums.ts        - Business enumeration types
  modules/
    auth.ts         - Authentication API
    user.ts         - User management API
    role.ts         - Role management API
    menu.ts         - Menu management API
    dept.ts         - Department management API
    dict.ts         - Dictionary management API
    operLog.ts      - Operation log API
```

### API Conventions

- **HTTP Methods**: Only `GET` and `POST`
- **Response Format**: Unwrapped (no `code`/`data` wrapper) - response body IS the data
- **Field Naming**: All `snake_case`
- **Authentication**: JWT Bearer token in `Authorization` header
- **Endpoints**: Under `/api/` prefix (e.g., `/api/auth/login`, `/api/system/user/list`)

### Error Handling

- `401` - Clear token, redirect to login
- `403` - Permission denied notification
- Other - Display error message from response

## 5. Directory Structure

```
src/
  api/              # API layer (strategy factory pattern)
    adapter.ts      # RequestAdapter interface
    adapter.web.ts  # Axios adapter implementation
    request.ts      # Unified request function
    types/          # API type definitions
      common.ts     # Common types (pagination, request config, error)
      enums.ts      # Business enumerations
    modules/        # API module per domain
  config/           # App configuration
  composables/      # Vue composables
  directives/       # Vue custom directives
  layouts/          # Layout components
  mock/             # Mock data handlers
  router/           # Vue Router configuration
  stores/           # Pinia stores
  styles/           # Global styles
  utils/            # Utility functions
  views/            # Page components
  components/       # Shared components
  assets/           # Static assets
public/
  changelog.md      # Version changelog
  viewer.html       # Markdown viewer
  marked.min.js     # Marked.js library
```

## 6. Environment Configuration

| Variable | Description | Default |
|----------|-------------|---------|
| `VITE_MOCK` | Enable mock API data | `true` (dev) / `false` (prod) |
| `VITE_API_BASE_URL` | API base URL override | empty (uses proxy) |

## 7. Development Server

- Port: `3000`
- API proxy: `/api` -> `http://localhost:5000`
- Element Plus auto-import via unplugin resolvers
