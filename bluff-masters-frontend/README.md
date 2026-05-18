# Bluff Masters

A comprehensive Angular application for managing and playing bluff-based card games.

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Usage](#usage)
- [Project Structure](#project-structure)
- [Configuration](#configuration)
- [Development](#development)
- [Testing](#testing)
- [Deployment](#deployment)
- [Contributing](#contributing)
- [License](#license)

## Overview

Bluff Masters is an Angular-based web application designed for playing bluff card games with friends. The application provides an intuitive interface and real-time gameplay experience.

## Features

- 🎮 Interactive game interface
- 👥 Multi-player support
- 🎨 Modern and responsive UI
- ⚡ Real-time game updates
- 📊 Score tracking
- 🔐 User authentication

## Prerequisites

Before you begin, ensure you have the following installed:

- [Node.js](https://nodejs.org/) (v16.x or higher)
- [npm](https://www.npmjs.com/) (v8.x or higher)
- [Angular CLI](https://angular.io/cli) (v15.x or higher)

## Installation

1. Clone the repository:
```bash
git clone https://github.com/yourusername/bluff-masters.git
cd bluff-masters
```

2. Install dependencies:
```bash
npm install
```

3. Start the development server:
```bash
ng serve
```

4. Navigate to `http://localhost:4200/`

## Usage

### Running the Application

```bash
npm start
```

### Building for Production

```bash
npm run build
```

The build artifacts will be stored in the `dist/` directory.

## Project Structure

```
bluff-masters/
├── src/
│   ├── app/
│   │   ├── components/
│   │   ├── services/
│   │   ├── models/
│   │   └── app.module.ts
│   ├── assets/
│   ├── environments/
│   └── index.html
├── angular.json
├── package.json
└── README.md
```

## Configuration

Configuration files are located in `src/environments/`:

- `environment.ts` - Development environment
- `environment.prod.ts` - Production environment

## Development

### Code Scaffolding

Generate a new component:
```bash
ng generate component component-name
```

Generate a new service:
```bash
ng generate service service-name
```

## Testing

### Unit Tests

```bash
npm test
```

### End-to-End Tests

```bash
npm run e2e
```

## Deployment

Build the application for production and deploy the contents of the `dist/` directory to your hosting service.

```bash
npm run build --prod
```

## Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.